using Microsoft.AspNetCore.Mvc;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.BLL.Services;

namespace TobaccoShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)] 
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

       
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _orderService.GetOrderDetailsAsync(id, cancellationToken);
                return Ok(order);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

      
        [HttpGet("client/{clientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByClientId(long clientId, CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetClientOrdersAsync(clientId, cancellationToken);
            return Ok(orders);
        }

       
        /// <param name="status">Новий статус (0: Pending, 1: Confirmed, ...)</param>
        [HttpPut("{id}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(long id, [FromQuery] short status, CancellationToken cancellationToken)
        {
            if (status < 0 || status > 4) 
            {
                return BadRequest(new { message = "Invalid status value." });
            }

            try
            {
                await _orderService.UpdateOrderStatusAsync(id, status, cancellationToken);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
