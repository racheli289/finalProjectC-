using AutoMapper;
using DAL_interfaces;
using Microsoft.AspNetCore.Mvc;
using Yedidim_2BL;
using YZ_Entities;
using DTO;
using Microsoft.Extensions.Configuration;
using BL_Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CallController : ControllerBase
    {
        IConfiguration _config;
        IcallDal _dal;
        ICallBl _bl;
        private readonly IMapper _mapper;
        public CallController(IConfiguration config,IcallDal dal, ICallBl bl, IMapper mapper)
        {
            _config = config;
            _dal = dal;
            _bl = bl;
            _mapper = mapper;
        }

        // GET: api/<CallController>
        [HttpGet]
        public ActionResult<List<CallDTO>> GetCalls()
        {

            // IcallDal dal = Cash.GetCallByConfig(_config );

            var calls = _bl.GetAllCals()
                           .Select(a => _mapper.Map<CallDTO>(a))
                           .ToList();
            return Ok(calls);
        }

        // GET api/<CallController>/5
        [HttpGet("{email}/{pass}")]
        public string Get(string email, string pass)
        {
            return "value";
        }

        // POST api/<CallController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CallController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CallController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
