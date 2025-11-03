using Microsoft.AspNetCore.Mvc;

namespace SecurePayAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using SecurePayAPI.Models;

    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        [HttpPost]
        public ActionResult<SecurePayResponse> CreateTransaction([FromBody] SecurePayRequest request)
        {
            // Lógica para processar a transação vai aqui.
            // Para fins de demonstração, geramos um ID de transação aleatório.

            var response = new SecurePayResponse
            {
                TransactionId = $"SP-{new Random().Next(10000, 99999)}",
                Result = "success"
            };

            return Ok(response);
        }
    }

}
