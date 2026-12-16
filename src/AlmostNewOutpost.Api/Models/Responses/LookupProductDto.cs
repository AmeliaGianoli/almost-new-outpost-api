using AlmostNewOutpost.Api.Models.Rows;

namespace AlmostNewOutpost.Api.Models.Responses;

/// <summary>
/// A product as the shop shows it to the signed-in user: base price, price for today's
/// weather, and whether this user's role may buy it (canPurchase is for display only;
/// the purchase endpoint checks again).
/// </summary>
public class LookupProductDto
{
    public int productId { get; set; }
    public string name { get; set; } = string.Empty;
    public string categoryName { get; set; } = string.Empty;
    public int priceCredits { get; set; }

    

    public static LookupProductDto FromRow(ProductRow row)
    {
        return new LookupProductDto
        {
            productId = row.ProductId,
            name = row.Name,
            categoryName = row.CategoryName,
            priceCredits = row.PriceCredits,
        };
    }
}
