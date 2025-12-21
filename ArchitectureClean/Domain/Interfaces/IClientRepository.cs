using ArchitectureClean.Domain.Entities;

namespace ArchitectureClean.Domain.Interfaces;

public interface IClientRepository
{
    List<Client> GetAll();
    Client? GetById(int id);
    Client Create(Client client);
    bool Update(int id, Client updatedClient);
    bool Delete(int id);
}
