using Enes_eTicaret.Entities.Models;

namespace Enes_eTicaret.Business.Abstract;

public interface IUrunMarkaService
{
    Task<IReadOnlyList<UrunMarka>> GetAllAsync();
    Task<IReadOnlyList<UrunMarka>> GetActiveAsync();
    Task<UrunMarka?> GetByIdAsync(int id);
    Task CreateAsync(UrunMarka marka);
    Task<bool> UpdateAsync(UrunMarka marka);
    Task<bool> DeleteAsync(int id);
}
