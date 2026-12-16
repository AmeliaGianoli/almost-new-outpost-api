using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface ILookupProductRepository
    {
        Task<LookupProductDto?> LookupByIdAsync(int productId);
    }
}
