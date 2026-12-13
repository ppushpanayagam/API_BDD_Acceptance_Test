using API_BDD_Acceptance_Test.Models.Users;

namespace API_BDD_Acceptance_Test.Utils;

public static class UserHelper
{
    public static int GetUserCountByHairColor(GetUsersResponse response,  string hairColor)
    {
        return response.Users?.Count(
            user => String.Equals(user.Hair?.Color,
            hairColor,
            StringComparison.OrdinalIgnoreCase)) ?? 0;
    }
}