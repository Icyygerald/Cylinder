using Geometry.Domain.Shapes;

namespace Geometry.Domain.Interfaces
{
    /// <summary>
    /// Repository abstraction for Cylinder storage.
    /// </summary>
    public interface ICylinderRepository
    {
        Task<Cylinder?> GetAsync(Guid id);
        Task AddAsync(Cylinder cylinder);
        Task UpdateAsync(Cylinder cylinder);
        Task DeleteAsync(Guid id);
    }
}
