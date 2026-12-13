using Bogus;

namespace API_BDD_Acceptance_Test.Models.Users;

public static class UseTestDataFactory
{
    public static AddUserRequest CreateUser()
    {
        var faker = new Faker();

        return new AddUserRequest
        {
            
            FirstName = faker.Person.FirstName,
            LastName = faker.Person.LastName,
            Gender = faker.PickRandom("male", "female"),
            Age = faker.Random.Number(18, 65),
            
            Address = new Address
            {
                Street = faker.Address.StreetAddress(),
                City = faker.Address.City(),
                State = faker.Address.State(),
                Country = faker.Address.Country(),
                PostalCode = faker.Address.ZipCode(),
                
                Coordinates = new Coordinates
                {
                    Latitude = faker.Address.Latitude(),
                    Longitude = faker.Address.Longitude()
                }
            }
        };
    }
}