using RoyalVilla.DTO;

namespace RoyalVillaWeb.Services.IServices
{
    public interface IVillaService
    {

        Task<T?> GetAllAsync<T>();
        Task<T?> GetAsync<T>(int id);
        Task<T?> CreateAsync<T>(VillaCreateDTO villaDto);
        Task<T?> UpdateAsync<T>(VillaUpdateDTO villaDto);
        Task<T?> DeleteAsync<T>(int id);
    }
}
