using TaxiBookingWeb.Application.Common;
using TaxiBookingWeb.Application.DTOs;
using TaxiBookingWeb.Application.Interfaces;
using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    public UserService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<UserDto>> GetAllAsync()
    {
        var roles = (await _uow.Roles.GetAllAsync()).ToDictionary(r => r.Id, r => r.Name);
        return _uow.Users.Query()
            .Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                MobileNumber = u.MobileNumber,
                Role = roles.ContainsKey(u.RoleId) ? roles[u.RoleId] : string.Empty,
                IsActive = u.IsActive
            })
            .ToList();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(id) ?? throw new NotFoundException("User not found.");

        var duplicate = await _uow.Users.ExistsAsync(u => u.MobileNumber == dto.MobileNumber && u.Id != id);
        if (duplicate) throw new ConflictException("Mobile number already in use by another user.");

        user.FullName = dto.FullName;
        user.MobileNumber = dto.MobileNumber;
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        var role = await _uow.Roles.GetByIdAsync(dto.RoleId);
        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            MobileNumber = user.MobileNumber,
            Role = role?.Name ?? string.Empty,
            IsActive = user.IsActive
        };
    }

    public async Task DeactivateAsync(int id)
    {
        var user = await _uow.Users.GetByIdAsync(id) ?? throw new NotFoundException("User not found.");
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();
    }
}

public class TravelTypeService : ITravelTypeService
{
    private readonly IUnitOfWork _uow;
    public TravelTypeService(IUnitOfWork uow) => _uow = uow;

    public Task<List<TravelTypeDto>> GetAllAsync(bool includeInactive = false)
    {
        var query = _uow.TravelTypes.Query();
        if (!includeInactive) query = query.Where(t => t.IsActive);

        return Task.FromResult(query
            .OrderBy(t => t.Name)
            .Select(t => new TravelTypeDto { Id = t.Id, Name = t.Name, IsActive = t.IsActive })
            .ToList());
    }

    public async Task<TravelTypeDto> CreateAsync(TravelTypeCreateDto dto, int createdBy)
    {
        var duplicate = await _uow.TravelTypes.ExistsAsync(t => t.Name == dto.Name);
        if (duplicate) throw new ConflictException("A travel type with this name already exists.");

        var entity = new TravelType { Name = dto.Name, CreatedBy = createdBy, IsActive = true };
        await _uow.TravelTypes.AddAsync(entity);
        await _uow.SaveChangesAsync();

        return new TravelTypeDto { Id = entity.Id, Name = entity.Name, IsActive = entity.IsActive };
    }

    public async Task<TravelTypeDto> UpdateAsync(int id, TravelTypeCreateDto dto)
    {
        var entity = await _uow.TravelTypes.GetByIdAsync(id) ?? throw new NotFoundException("Travel type not found.");

        var duplicate = await _uow.TravelTypes.ExistsAsync(t => t.Name == dto.Name && t.Id != id);
        if (duplicate) throw new ConflictException("A travel type with this name already exists.");

        entity.Name = dto.Name;
        entity.UpdatedAt = DateTime.UtcNow;
        _uow.TravelTypes.Update(entity);
        await _uow.SaveChangesAsync();

        return new TravelTypeDto { Id = entity.Id, Name = entity.Name, IsActive = entity.IsActive };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _uow.TravelTypes.GetByIdAsync(id) ?? throw new NotFoundException("Travel type not found.");
        var inUse = await _uow.Bookings.ExistsAsync(b => b.TravelTypeId == id);
        if (inUse) throw new ConflictException("This travel type is referenced by existing bookings and cannot be deleted. Deactivate it instead.");

        _uow.TravelTypes.Remove(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task SetActiveAsync(int id, bool isActive)
    {
        var entity = await _uow.TravelTypes.GetByIdAsync(id) ?? throw new NotFoundException("Travel type not found.");
        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        _uow.TravelTypes.Update(entity);
        await _uow.SaveChangesAsync();
    }
}
