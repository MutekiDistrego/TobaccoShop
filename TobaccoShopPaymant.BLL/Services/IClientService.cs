using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;

namespace TobaccoShopPaymant.BLL.Services
{
    public interface IClientService
    {
        Task<ClientDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<ClientDto> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<ClientDto> CreateAsync(ClientCreateDto dto, CancellationToken cancellationToken = default);
        Task<ClientDto> UpdateAsync(ClientUpdateDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(long id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ClientDto>> SearchClientsAsync(string searchTerm, CancellationToken cancellationToken = default);
    }
}
