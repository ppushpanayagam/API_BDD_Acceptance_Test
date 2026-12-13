namespace API_BDD_Acceptance_Test.Core.Constants;

public static class AuthEndpoints
{
    public const string Login =  "/auth/login";
    public const string CurrentUser = "/auth/me";
}

public static class UserEndpoints
{
    public const string Users = "/users";
    public const string InvalidUsers = "/use";
    public const string AddUser = "/users/add";
    public const string InvalidAddUser = "/users/addUser";
    
    public static string GetUserById(int id)
    {
        return $"/users/{id}";
    }
}

public static class ProductEndpoints
{
    public const string Products = "/products";
    public const string SearchProducts = "/products/search";

    public static string UpdateProductTitle(int id)
    {
        return $"/products/{id}";
    }
}

public static class CartEndpoints
{
    public const string AddCart = "/carts/add";
    public const string DeleteCart = "/carts";
}