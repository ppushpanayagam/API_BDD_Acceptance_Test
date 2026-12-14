public class AddCartRequest
{
    public int UserId { get; set; }
    public List<CartItems>? Products { get; set; }
}

public class CartItems
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}