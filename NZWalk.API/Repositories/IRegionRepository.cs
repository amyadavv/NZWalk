using NZWalk.API.Models.Domain;

namespace NZWalk.API.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> GetByIdAsync(Guid id);

        // region can be null or it can have a value based on whether we were able to find the ID or not.
        // So I will annotate this by a nullable region ("?") so that the response type is in nullable region. 
        Task <Region> CreateAsync(Region region);
        Task<Region?> UpdateAsync(Guid id, Region region);

        Task<Region?> DeleteAsync(Guid id);

    }
}
