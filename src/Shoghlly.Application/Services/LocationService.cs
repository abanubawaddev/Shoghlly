using AutoMapper;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Exceptions;
using System.Linq.Expressions;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class LocationService(
    IRepository<Governorate> governorates,
    IRepository<City> cities,
    IUnitOfWork unitOfWork,
    IMapper mapper) : ILocationService
{
    public async Task<IReadOnlyList<GovernorateDto>> GetGovernoratesAsync(bool activeOnly, CancellationToken ct = default)
    {
        Expression<Func<Governorate, bool>>? filter = null;
        if (activeOnly)
            filter = g => g.IsActive;

        var items = await governorates.ListAsync(filter, ct);

        return mapper.Map<List<GovernorateDto>>(items.OrderBy(g => g.NameAr).ToList());
    }

    public async Task<IReadOnlyList<CityDto>> GetCitiesAsync(int governorateId, CancellationToken ct = default)
    {
        if (!await governorates.AnyAsync(g => g.Id == governorateId, ct))
            throw new NotFoundException(nameof(Governorate), governorateId);

        var items = await cities.ListAsync(c => c.GovernorateId == governorateId, ct);

        return mapper.Map<List<CityDto>>(items.OrderBy(c => c.NameAr).ToList());
    }

    public async Task<GovernorateDto> CreateGovernorateAsync(SaveGovernorateDto dto, CancellationToken ct = default)
    {
        EnsureNames(dto.NameAr, dto.NameEn);
        await EnsureGovernorateNamesAreUniqueAsync(dto, null, ct);

        var governorate = new Governorate
        {
            NameAr = dto.NameAr.Trim(),
            NameEn = dto.NameEn.Trim(),
            IsActive = dto.IsActive
        };

        await governorates.AddAsync(governorate, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<GovernorateDto>(governorate);
    }

    public async Task<GovernorateDto> UpdateGovernorateAsync(int id, SaveGovernorateDto dto, CancellationToken ct = default)
    {
        EnsureNames(dto.NameAr, dto.NameEn);

        var governorate = await governorates.GetByIdAsync(id, ct)
                          ?? throw new NotFoundException(nameof(Governorate), id);

        await EnsureGovernorateNamesAreUniqueAsync(dto, id, ct);

        governorate.NameAr = dto.NameAr.Trim();
        governorate.NameEn = dto.NameEn.Trim();
        governorate.IsActive = dto.IsActive;

        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<GovernorateDto>(governorate);
    }

    public async Task<CityDto> CreateCityAsync(SaveCityDto dto, CancellationToken ct = default)
    {
        EnsureNames(dto.NameAr, dto.NameEn);
        await EnsureGovernorateExistsAsync(dto.GovernorateId, ct);
        await EnsureCityNamesAreUniqueAsync(dto, null, ct);

        var city = new City
        {
            GovernorateId = dto.GovernorateId,
            NameAr = dto.NameAr.Trim(),
            NameEn = dto.NameEn.Trim()
        };

        await cities.AddAsync(city, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<CityDto>(city);
    }

    public async Task<CityDto> UpdateCityAsync(int id, SaveCityDto dto, CancellationToken ct = default)
    {
        EnsureNames(dto.NameAr, dto.NameEn);

        var city = await cities.GetByIdAsync(id, ct)
                   ?? throw new NotFoundException(nameof(City), id);

        await EnsureGovernorateExistsAsync(dto.GovernorateId, ct);
        await EnsureCityNamesAreUniqueAsync(dto, id, ct);

        city.GovernorateId = dto.GovernorateId;
        city.NameAr = dto.NameAr.Trim();
        city.NameEn = dto.NameEn.Trim();

        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<CityDto>(city);
    }

    private async Task EnsureGovernorateExistsAsync(int governorateId, CancellationToken ct)
    {
        if (!await governorates.AnyAsync(g => g.Id == governorateId, ct))
            throw new NotFoundException(nameof(Governorate), governorateId);
    }

    private async Task EnsureGovernorateNamesAreUniqueAsync(SaveGovernorateDto dto, int? excludeId, CancellationToken ct)
    {
        var nameAr = dto.NameAr.Trim();
        var nameEn = dto.NameEn.Trim();
        var skipId = excludeId ?? 0;

        if (await governorates.AnyAsync(g => g.Id != skipId && (g.NameAr == nameAr || g.NameEn == nameEn), ct))
            throw new DomainException("A governorate with the same name already exists.");
    }

    private async Task EnsureCityNamesAreUniqueAsync(SaveCityDto dto, int? excludeId, CancellationToken ct)
    {
        var nameAr = dto.NameAr.Trim();
        var nameEn = dto.NameEn.Trim();
        var governorateId = dto.GovernorateId;
        var skipId = excludeId ?? 0;

        if (await cities.AnyAsync(
                c => c.Id != skipId && c.GovernorateId == governorateId && (c.NameAr == nameAr || c.NameEn == nameEn), ct))
            throw new DomainException("A city with the same name already exists in this governorate.");
    }

    private static void EnsureNames(string? nameAr, string? nameEn)
    {
        if (string.IsNullOrWhiteSpace(nameAr) || string.IsNullOrWhiteSpace(nameEn))
            throw new DomainException("Both the Arabic and the English names are required.");

        if (nameAr.Trim().Length > 100 || nameEn.Trim().Length > 100)
            throw new DomainException("Names can't be longer than 100 characters.");
    }
}