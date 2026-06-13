using GreenCarWash.Models.DTOs.Request;
using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepo;
    private readonly ICarRepository _carRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly IReportRepository _reportRepo;

    public CustomerService(
        ICustomerRepository customerRepo,
        ICarRepository carRepo,
        IBookingRepository bookingRepo,
        IReportRepository reportRepo)
    {
        _customerRepo = customerRepo;
        _carRepo = carRepo;
        _bookingRepo = bookingRepo;
        _reportRepo = reportRepo;
    }

    public async Task<CustomerResponseDto> GetProfileAsync(string customerId)
    {
        var user = await _customerRepo.GetByIdAsync(customerId)
            ?? throw new NotFoundException($"Customer {customerId} not found.");
        return MapToDto(user);
    }

    public async Task<CustomerResponseDto> UpdateProfileAsync(string customerId, UpdateProfileDto dto)
    {
        var user = await _customerRepo.GetByIdAsync(customerId)
            ?? throw new NotFoundException($"Customer {customerId} not found.");

        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;
        if (dto.ProfileImageUrl != null) user.ProfileImageUrl = dto.ProfileImageUrl;

        await _customerRepo.UpdateAsync(user);
        return MapToDto(user);
    }

    public async Task<IEnumerable<CarResponseDto>> GetCarsAsync(string customerId)
    {
        var cars = await _carRepo.GetByCustomerIdAsync(customerId);
        return cars.Select(MapCarToDto);
    }

    public async Task<CarResponseDto> AddCarAsync(string customerId, CreateCarDto dto)
    {
        if (!string.IsNullOrEmpty(dto.LicensePlate))
        {
            var existing = await _carRepo.GetByLicensePlateAsync(dto.LicensePlate);
            if (existing != null)
                throw new DuplicateException("A car with this license plate already exists.");
        }

        var car = new Car
        {
            CustomerId = customerId,
            Make = dto.Make,
            Model = dto.Model,
            Year = dto.Year,
            LicensePlate = dto.LicensePlate,
            CarImageUrl = dto.CarImageUrl,
            IsActive = true
        };

        await _carRepo.AddAsync(car);
        return MapCarToDto(car);
    }

    public async Task<CarResponseDto> UpdateCarAsync(string customerId, int carId, CreateCarDto dto)
    {
        var car = await _carRepo.GetByIdAsync(carId)
            ?? throw new NotFoundException($"Car {carId} not found.");
        if (car.CustomerId != customerId)
            throw new UnauthorizedException("You do not own this car.");

        car.Make = dto.Make;
        car.Model = dto.Model;
        car.Year = dto.Year;
        car.LicensePlate = dto.LicensePlate;
        car.CarImageUrl = dto.CarImageUrl;

        await _carRepo.UpdateAsync(car);
        return MapCarToDto(car);
    }

    public async Task DeleteCarAsync(string customerId, int carId)
    {
        var car = await _carRepo.GetByIdAsync(carId)
            ?? throw new NotFoundException($"Car {carId} not found.");
        if (car.CustomerId != customerId)
            throw new UnauthorizedException("You do not own this car.");

        car.IsActive = false;
        await _carRepo.UpdateAsync(car);
    }

    public async Task<IEnumerable<BookingResponseDto>> GetOrdersAsync(string customerId)
    {
        var bookings = await _bookingRepo.GetByCustomerIdAsync(customerId);
        return bookings.Select(b => new BookingResponseDto
        {
            BookingId = b.BookingId,
            ServiceAddress = b.ServiceAddress,
            Status = b.Status.ToString(),
            BookingType = b.BookingType.ToString(),
            ScheduledAt = b.ScheduledAt,
            FinalAmount = b.FinalAmount,
            ServicePlanName = b.ServicePlan?.Name ?? "",
            AddOnNames = b.AddOns?.Select(a => a.Name).ToList() ?? new(),
            WasherName = b.Washer != null ? $"{b.Washer.FirstName} {b.Washer.LastName}" : null,
            CreatedAt = b.CreatedAt
        });
    }

    public async Task<BookingResponseDto> GetOrderByIdAsync(string customerId, int bookingId)
    {
        var b = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new NotFoundException($"Booking {bookingId} not found.");
        if (b.CustomerId != customerId)
            throw new UnauthorizedException("You do not own this booking.");

        return new BookingResponseDto
        {
            BookingId = b.BookingId,
            ServiceAddress = b.ServiceAddress,
            Status = b.Status.ToString(),
            BookingType = b.BookingType.ToString(),
            ScheduledAt = b.ScheduledAt,
            FinalAmount = b.FinalAmount,
            ServicePlanName = b.ServicePlan?.Name ?? "",
            AddOnNames = b.AddOns?.Select(a => a.Name).ToList() ?? new(),
            WasherName = b.Washer != null ? $"{b.Washer.FirstName} {b.Washer.LastName}" : null,
            CreatedAt = b.CreatedAt
        };
    }

    public async Task<IEnumerable<LeaderboardEntryDto>> GetLeaderboardAsync()
    {
        var data = await _reportRepo.GetLeaderboardAsync(10);
        return data.Select((d, i) => new LeaderboardEntryDto
        {
            Rank = i + 1,
            WasherId = d.WasherId,
            WasherName = d.WasherName,
            AverageRating = d.Rating,
            CompletedJobs = d.CompletedJobs
        });
    }

    private static CustomerResponseDto MapToDto(ApplicationUser u) => new()
    {
        CustomerId = u.Id,
        FullName = $"{u.FirstName} {u.LastName}",
        Email = u.Email ?? "",
        PhoneNumber = u.PhoneNumber,
        ProfileImageUrl = u.ProfileImageUrl,
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt
    };

    private static CarResponseDto MapCarToDto(Car c) => new()
    {
        CarId = c.CarId,
        Make = c.Make,
        Model = c.Model,
        Year = c.Year,
        LicensePlate = c.LicensePlate,
        CarImageUrl = c.CarImageUrl,
        IsActive = c.IsActive
    };
}
