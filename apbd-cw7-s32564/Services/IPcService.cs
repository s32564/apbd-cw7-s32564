using apbd_cw7_s32564.DTOs;

namespace apbd_cw7_s32564.Services;

public interface IPcService
{
    Task<List<PcDto>> GetAllAsync();
    Task<PcDto> GetByIdAsync(int id);
    Task<PcComponentsDto> GetComponentsAsync(int id);
    Task<PcDto> CreateAsync(CreatePcDto dto);
    Task<PcDto> UpdateAsync(int id, CreatePcDto dto);
    Task DeleteAsync(int id);
}