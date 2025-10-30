using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet("GetRandomNumber")]
        public ActionResult GetRandomNumber()
        {
            var number = "7";

            return Ok(number);
        }

        [HttpGet("GetFio")]
        public ActionResult GetFio()
        {
            var name = "Анастасия ";
            var lastname = "Соснина";
            var fio = name + lastname;
            return Ok(fio);
        }

        [HttpGet("GetMyNumber/{num}")]
        public ActionResult GetMyNumber(int num)
        {
 
            var result = num * 2;

            return Ok(result);
        }
    }
}
