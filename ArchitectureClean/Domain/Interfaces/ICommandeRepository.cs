using ArchitectureClean.Domain.Entities;

namespace ArchitectureClean.Domain.Interfaces;

public interface ICommandeRepository
{
    List<Commande> GetAll();
    Commande? GetById(int id);
    Commande Create(Commande commande);
    bool Update(int id, CommandeUpdateDto updatedCommande);
    bool Delete(int id);

    Client? GetClientById(int clientId);
}
