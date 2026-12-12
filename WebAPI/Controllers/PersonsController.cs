using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/persons")]
    [ApiController]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonRepo _repository;

        public PersonsController(IPersonRepo repository)
        {
            _repository = repository;
        }

        // GET api/persons
        [HttpGet]
        public ActionResult<IEnumerable<Person>> GetAllPersons()
        {
            return Ok(_repository.GetAllPersons());
        }

        // GET api/persons/5
        [HttpGet("{id:int}")]
        public ActionResult<Person> GetPersonById(int id)
        {
            var person = _repository.GetPersonById(id);
            if (person == null)
            {
                return NotFound();
            }
            return person;
        }
    }
}
