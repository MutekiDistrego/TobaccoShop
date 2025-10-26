using Microsoft.AspNetCore.Mvc;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.BLL.Services;

namespace TobaccoShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)] 
        public async Task<IActionResult> Create([FromBody] ClientCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var client = await _clientService.CreateAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
   
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            try
            {
                var client = await _clientService.GetByIdAsync(id, cancellationToken);
                return Ok(client);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

   
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Search([FromQuery] string searchTerm, CancellationToken cancellationToken)
        {
            var clients = await _clientService.SearchClientsAsync(searchTerm, cancellationToken);
            return Ok(clients);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(long id, [FromBody] ClientUpdateDto dto, CancellationToken cancellationToken)
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID in URL must match ID in body." });
            }

            try
            {
                var updatedClient = await _clientService.UpdateAsync(dto, cancellationToken);
                return Ok(updatedClient);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            try
            {
                await _clientService.DeleteAsync(id, cancellationToken);
                return NoContent(); 
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
