namespace API_BDD_Acceptance_Test.Models.Carts;

public class CartResponse
{
    public int? Id { get; set; }
    public List<CartProduct>? Products { get; set; }
    public decimal? Total { get; set; }
    public decimal? DiscountedTotal { get; set; }
    public int? UserId { get; set; }
    public int TotalProducts { get; set; }
    public int TotalQuantity { get; set; }
}

public class CartProduct
{
    public int Id { get; set; }
    public string? Title { get; set; }
}