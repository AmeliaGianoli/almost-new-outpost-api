
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;


namespace AlmostNewOutpost.Api.Services;


    public class LookupProductService:ILookupProductService
    {
    private readonly ILookupProductRepository _products;
    public LookupProductService(ILookupProductRepository productId)
    {
        _products = productId;
    }
    public async Task<LookupProductDto?> LookupByIdAsync(int productId)
    {
        LookupProductDto? product = await _products.LookupByIdAsync(productId);
     

        return product;
    }


}

