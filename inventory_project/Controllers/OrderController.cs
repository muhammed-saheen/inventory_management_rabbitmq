using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProduct()
        {
            try
            {
                var result = await _service.GetProducts();
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> placeOrder(Guid productId)
        {
            try
            {
                var result = await _service.PlaceOrders(productId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex) {
                return StatusCode(500, ex.Message);

            }
        }
    }
}
    