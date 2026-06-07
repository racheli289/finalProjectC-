
using AutoMapper;
using BL_Interfaces;
using DAL_interfaces;

using DTO;
using Microsoft.AspNetCore.Mvc;
using Yedidim_2BL;
using YZ_Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VolunteerController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IVolunteerDal _dal;
        private readonly IVolunteerBL _bl;
        private readonly IMapper _mapper;
        public VolunteerController(IConfiguration config, IVolunteerDal volunteerDal, IVolunteerBL bl, IMapper mapper)
        {
            _config=config;
            _dal = volunteerDal;
            _bl= bl;
            _mapper = mapper;
        }
        // GET: api/<VolunteerController>
        [HttpGet]
        public IEnumerable<string> GetVolunteer()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<VolunteerController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<VolunteerController>
        [HttpPost]
        public async Task<ActionResult<bool>> Post([FromBody] VolunteerDTO vDto)
        {
            if (vDto == null)
                return BadRequest();

            

            bool success = await _bl.AddVolunteer(vDto );
            if (!success)
                return StatusCode(500, "Failed to add volunteer");

            return Ok(true);
        }

        // PUT api/<VolunteerController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<VolunteerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
