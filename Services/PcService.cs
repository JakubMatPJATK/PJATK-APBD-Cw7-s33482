using Microsoft.EntityFrameworkCore;
using Zad7_EF_Core.DAL;
using Zad7_EF_Core.DTOs;
using Zad7_EF_Core.Models;

namespace Zad7_EF_Core.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcResponseDto>> GetAllPcsAsync()
    {
        return await _context.PCs
            .Select(pc => new PcResponseDto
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

    public async Task<IEnumerable<ComponentAmountDto>> GetPcComponentsAsync(int id)
    {
        var pcExists = await _context.PCs.AnyAsync(p => p.Id == id);
        if (!pcExists) return null; 

        return await _context.PCComponents
            .Include(pcc => pcc.Component)
            .Where(pcc => pcc.PCId == id)
            .Select(pcc => new ComponentAmountDto
            {
                ComponentCode = pcc.ComponentCode,
                ComponentName = pcc.Component.Name,
                Amount = pcc.Amount
            })
            .ToListAsync();
    }

    public async Task<PcResponseDto> AddPcAsync(PcRequestDto request)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PcResponseDto?> UpdatePcAsync(int id, PcRequestDto request)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return null;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();

        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync(); 
        return true;
    }
}