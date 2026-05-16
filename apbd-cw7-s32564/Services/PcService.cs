using apbd_cw7_s32564.Data;
using apbd_cw7_s32564.DTOs;
using apbd_cw7_s32564.Entities;
using apbd_cw7_s32564.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw7_s32564.Services;

public class PcService(AppDbContext context) : IPcService
{
    public async Task<List<PcDto>> GetAllAsync()
    {
        return await context.Pcs
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcDto> GetByIdAsync(int id)
    {
        var pcDro = await context.Pcs
            .Where(pc => pc.Id == id)
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            }).FirstOrDefaultAsync();

        if (pcDro is null)
            throw new NotFoundException($"Pc with id {id} not found");

        return pcDro;
    }

    public async Task<PcComponentsDto> GetComponentsAsync(int id)
    {
        var pc = await context.Pcs
            .Include(pc => pc.PcComponents)
                .ThenInclude(pcComponent => pcComponent.Component)
                .ThenInclude(component => component.ComponentManufacturers)
            .Include(pc => pc.PcComponents)
                .ThenInclude(pcComponent => pcComponent.Component)
                .ThenInclude(component => component.ComponentsType)
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found");

        return new PcComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(pcComponent => new PcComponentDto
            {
                Amount = pcComponent.Amount,
                Component = new ComponentDto
                {
                    Code = pcComponent.Component.Code,
                    Name = pcComponent.Component.Name,
                    Description = pcComponent.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcComponent.Component.ComponentManufacturers.Id,
                        Abbreviation = pcComponent.Component.ComponentManufacturers.Abbreviation,
                        FullName = pcComponent.Component.ComponentManufacturers.FullName,
                        FoundationDate = pcComponent.Component.ComponentManufacturers.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = pcComponent.Component.ComponentsType.Id,
                        Abbreviation = pcComponent.Component.ComponentsType.Abbreviation,
                        Name = pcComponent.Component.ComponentsType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcDto> CreateAsync(CreatePcDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        context.Pcs.Add(pc);
        await context.SaveChangesAsync();

        return MapPcToDto(pc);
    }

    public async Task<PcDto> UpdateAsync(int id, CreatePcDto dto)
    {
        var pc = await context.Pcs.FindAsync(id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found");

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await context.SaveChangesAsync();

        return MapPcToDto(pc);
    }

    public async Task DeleteAsync(int id)
    {
        var pc = await context.Pcs.FindAsync(id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found");

        context.Pcs.Remove(pc);
        await context.SaveChangesAsync();
    }

    private static PcDto MapPcToDto(Pc pc)
    {
        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}