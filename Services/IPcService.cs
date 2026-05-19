using Zad7_EF_Core.DTOs;

namespace Zad7_EF_Core.Services;

public interface IPcService
{
    Task<IEnumerable<PcResponseDto>> GetAllPcsAsync();
    Task<IEnumerable<ComponentAmountDto>> GetPcComponentsAsync(int id);
    Task<PcResponseDto> AddPcAsync(PcRequestDto request);
    Task<PcResponseDto?> UpdatePcAsync(int id, PcRequestDto request);
    Task<bool> DeletePcAsync(int id);
}