using Microsoft.AspNetCore.Mvc;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.BLL.Services;

namespace TobaccoShop.Controllers
{
    [ApiController]
    [Route("api/orders/{orderId}/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

       
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDetails(long orderId, CancellationToken cancellationToken)
        {
            try
            {
                var payment = await _paymentService.GetPaymentDetailsByOrderIdAsync(orderId, cancellationToken);
                return Ok(payment);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("process")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ProcessPayment(long orderId, [FromBody] PaymentProcessDto dto, CancellationToken cancellationToken)
        {
          
            if (string.IsNullOrEmpty(dto.PaymentIntentId) || dto.Amount <= 0)
            {
                return BadRequest(new { message = "Invalid payment data." });
            }

            try
            {
                var paymentResult = await _paymentService.ProcessPaymentAsync(
                    orderId,
                    dto.Amount,
                    dto.PaymentIntentId,
                    cancellationToken
                );
                return Ok(paymentResult);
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
    }
}
