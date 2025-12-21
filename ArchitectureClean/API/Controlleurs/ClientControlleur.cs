using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchitectureClean.Domain.Entities;
using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Application.DTOs;
using System.Linq;
using ArchitectureClean.Infrastructure.Data;



namespace ArchitectureClean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        

        [Authorize(Roles = "User, Admin")]
        [HttpGet("all")]
        public ActionResult<IEnumerable<Client>> GetAll()
        {
            var clients = _clientService.GetAll();
            return Ok(clients);
        }

        

        [Authorize(Roles = "User, Admin")]
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var client = _clientService.GetById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

      

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create([FromBody] Client client)
        {
            var created = _clientService.Create(client);
            return Ok(created);
        }

        

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Client client)
        {
            var success = _clientService.Update(id, client);
            if (!success) return NotFound();
            return Ok(client);
        }

       

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var success = _clientService.Delete(id);
            if (!success) return NotFound();

            return Ok(new { message = "Client supprimé avec succès." });
        }
    }
}