using ArchitectureClean.Domain.Entities;
using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Infrastructure.Data;

namespace ArchitectureClean.Infrastructure.Repositories;

public class CommandeRepository : ICommandeRepository
{
    private readonly AppDbContext _context;

    public CommandeRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Commande> GetAll()
    {
        return _context.Commandes.ToList();
    }

    public Commande? GetById(int id)
    {
        return _context.Commandes.Find(id);
    }

    public Commande Create(Commande commande)
    {
        _context.Commandes.Add(commande);
        _context.SaveChanges();
        return commande;
    }

    public Client? GetClientById(int clientId)
    {
        return _context.Clients.Find(clientId);
    }


    public bool Update(int id, CommandeUpdateDto updatedCommande)
    {
        var existing = _context.Commandes.Find(id);
        if (existing == null) return false;  // juste un bool pour dire que ce n'est pas trouvé

        existing.NumeroCommande = updatedCommande.NumeroCommande;
        existing.DateCommande = updatedCommande.DateCommande;
        existing.MontantTotal = updatedCommande.MontantTotal;
        existing.Statut = updatedCommande.Statut;
        existing.ClientId = updatedCommande.ClientId;

        _context.SaveChanges(); // synchrone
        return true;
    }

    public bool Delete(int id)
    {
        var commande = _context.Commandes.Find(id);
        if (commande == null) return false;

        _context.Commandes.Remove(commande);
        _context.SaveChanges();
        return true;
    }
}
