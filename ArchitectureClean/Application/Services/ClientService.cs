using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Domain.Entities;
using System.Collections.Generic;

namespace ArchitectureClean.Application.Services;

    public class ClientService : IClientService
    {
        private readonly IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Client> GetAll()
        {
            return _repository.GetAll();
        }

        public Client? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Client Create(Client client)
        {
            return _repository.Create(client);
        }

        public bool Update(int id, Client updatedClient)
        {
           return _repository.Update(id, updatedClient);
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }
    }

