using WebAPI.Models;

namespace WebAPI.Data
{
    public class SqlPersonRepo : IPersonRepo
    {
        private readonly PersonContext _context;

        public SqlPersonRepo(PersonContext context)
        {
            _context = context;
        }

        public IEnumerable<Person> GetAllPersons() => _context.People.ToList();

        public Person GetPersonById(int id) => _context.People.FirstOrDefault(p => p.Id == id);
    }
}
