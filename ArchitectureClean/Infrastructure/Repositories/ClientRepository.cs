using ArchitectureClean.Domain.Entities;
using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Infrastructure.Data;

namespace ArchitectureClean.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Client> GetAll()
    {
        return _context.Clients.ToList();
    }

    public Client? GetById(int id)
    {
        return _context.Clients.Find(id);
    }

    public Client Create(Client client)
    {
        _context.Clients.Add(client);
        _context.SaveChanges();
        return client;
    }

    public bool Update(int id, Client updatedClient)
    {
        _context.Clients.Update(updatedClient);
        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var client = _context.Clients.Find(id);
        if (client == null) return false;

        _context.Clients.Remove(client);
        _context.SaveChanges();
        return true;
    }
}
