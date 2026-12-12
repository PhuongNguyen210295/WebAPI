using WebAPI.Models;

namespace WebAPI.Data
{
    public interface IPersonRepo
    {
        IEnumerable<Person> GetAllPersons();
        Person GetPersonById(int id);
    }
}
