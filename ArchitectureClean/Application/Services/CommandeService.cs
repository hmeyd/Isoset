using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Domain.Entities;
using System.Collections.Generic;

namespace ArchitectureClean.Application.Services;

public class CommandeService : ICommandeService
{
    private readonly ICommandeRepository _commandeRepository;

    public CommandeService(ICommandeRepository commandeRepository)
    {
        _commandeRepository = commandeRepository;
    }

    public IEnumerable<Commande> GetAll()
    {
        return _commandeRepository.GetAll();
    }

    public Commande? GetById(int id)
    {
        return _commandeRepository.GetById(id);
    }

    public Commande Create(Commande commande)
    {
        var existingClient = _commandeRepository.GetClientById(commande.ClientId);
        if (existingClient == null)
            throw new InvalidOperationException($"Client with ID {commande.ClientId} not found.");

        return _commandeRepository.Create(commande);
    }

    public bool Update(int id, CommandeUpdateDto updatedCommande)
    {
        return _commandeRepository.Update(id, updatedCommande);
    }

    public bool Delete(int id)
    {
        return _commandeRepository.Delete(id);
    }
}
