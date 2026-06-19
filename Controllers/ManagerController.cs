using api_microservices_manager.Interface;
using api_microservices_manager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api_microservices_manager.Controllers
{
    [Route("managers")]
    [ApiController]
    public class ManagerController : ControllerBase
    {
        IManagerService service;
        public ManagerController(IManagerService service)
        {
            this.service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddManager(ManagerDTO dto)
        {
            await service.AddManager(dto);
            return Ok("Manager Added");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindManagerById(int id)
        {
            var data=await service.FindmanagerById(id);
            return Ok(data); 
        }


    }
}
