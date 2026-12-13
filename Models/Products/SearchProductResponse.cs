using Io.Cucumber.Messages.Types;

namespace API_BDD_Acceptance_Test.Models.Products;

public class SearchProductResponse
{
    public List<Product>? Products { get; set; }
    public int Total { get; set; }
    public int Skip { get; set; }
    public int Limit { get; set; }
}
public class Product
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public decimal Price { get; set; }
}