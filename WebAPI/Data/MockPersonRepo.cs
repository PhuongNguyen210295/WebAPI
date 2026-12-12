using WebAPI.Models;

namespace WebAPI.Data
{
    /// <summary>In-memory data for trying the API without a database.</summary>
    public class MockPersonRepo : IPersonRepo
    {
        private static readonly List<Person> Persons = new()
        {
            new Person { Id = 1, Firstname = "Phuong", Lastname = "Nguyen" },
            new Person { Id = 2, Firstname = "Lam", Lastname = "Nguyen" },
            new Person { Id = 3, Firstname = "Hieu", Lastname = "Nguyen" }
        };

        public IEnumerable<Person> GetAllPersons() => Persons;

        public Person GetPersonById(int id) => Persons.FirstOrDefault(p => p.Id == id);
    }
}
