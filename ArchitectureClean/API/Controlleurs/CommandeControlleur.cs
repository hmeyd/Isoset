using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchitectureClean.Domain.Entities;
using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Infrastructure.Data;



using System.Collections.Generic;

namespace ArchitechtureClean.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CommandeController : ControllerBase
    {
        private readonly ICommandeService _commandeService;

        public CommandeController(ICommandeService commandeService)
        {
            _commandeService = commandeService;
        }

        
        [Authorize(Roles = "User,Admin")]
        [HttpGet]
        public ActionResult<IEnumerable<Commande>> GetAll()
        {
            var commandes = _commandeService.GetAll();
            return Ok(commandes);
        }

        
        [Authorize(Roles = "User,Admin")]
        [HttpGet("{id:int}")]
        public ActionResult<Commande> GetById(int id)
        {
            var commande = _commandeService.GetById(id);
            if (commande == null) return NotFound();
            return Ok(commande);
        }

     
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create([FromBody] Commande commande)
        {
            var createdCommande = _commandeService.Create(commande);
            return Ok(createdCommande);
        }

        
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] CommandeUpdateDto updatedCommande)
        {
            var success = _commandeService.Update(id, updatedCommande);
            if (!success) return NotFound();
            return Ok(updatedCommande);
        }

      
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var success = _commandeService.Delete(id);
            if (!success) return NotFound();

            return Ok(new { message = "Commande supprimée avec succès." });
        }
    }
}
