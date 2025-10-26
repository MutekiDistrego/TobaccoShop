using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.DAL.Interfaces;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.BLL.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ClientService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ClientDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var client = await _uow.Clients.GetByIdAsync(id, cancellationToken);
            if (client == null)
            {
                throw new KeyNotFoundException($"Client with ID {id} not found.");
            }
            return _mapper.Map<ClientDto>(client);
        }

        public async Task<ClientDto> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var client = await _uow.Clients.GetByEmailAsync(email, cancellationToken);
            if (client == null)
            {
                throw new KeyNotFoundException($"Client with email {email} not found.");
            }
            return _mapper.Map<ClientDto>(client);
        }

        public async Task<ClientDto> CreateAsync(ClientCreateDto dto, CancellationToken cancellationToken = default)
        {
            if (await _uow.Clients.GetByEmailAsync(dto.Email, cancellationToken) != null)
            {
                throw new InvalidOperationException($"Client with email {dto.Email} already exists.");
            }

            var clientEntity = _mapper.Map<Client>(dto);
            clientEntity.CreatedAt = DateTime.UtcNow;
            clientEntity.IsDeleted = false;

            await _uow.Clients.CreateAsync(clientEntity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ClientDto>(clientEntity);
        }

        public async Task<ClientDto> UpdateAsync(ClientUpdateDto dto, CancellationToken cancellationToken = default)
        {
            var client = await _uow.Clients.GetByIdAsync(dto.Id, cancellationToken);
            if (client == null)
            {
                throw new KeyNotFoundException($"Client with ID {dto.Id} not found for update.");
            }

            if (dto.Email != null && dto.Email != client.Email)
            {
                if (await _uow.Clients.GetByEmailAsync(dto.Email, cancellationToken) != null)
                {
                    throw new InvalidOperationException($"Cannot update: Client with email {dto.Email} already exists.");
                }
            }

            _mapper.Map(dto, client);

            await _uow.Clients.UpdateAsync(client, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ClientDto>(client);
        }

        public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var success = await _uow.Clients.DeleteAsync(id, cancellationToken);

            if (!success)
            {
                throw new KeyNotFoundException($"Client with ID {id} not found for deletion.");
            }

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<ClientDto>> SearchClientsAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            var clients = await _uow.Clients.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<ClientDto>>(clients);
        }
    }
}

