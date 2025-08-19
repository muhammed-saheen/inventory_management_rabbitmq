using DAL.Models;
using DAL.Repository;
using Shared.Rabbitmq;

namespace BLL.Services
{
    public interface IOrderService
    {
        public Task<ApiResponse<object>> PlaceOrders(Guid productiId);

        public Task<ApiResponse<IEnumerable<ProductModel>>> GetProducts();

    }
    public class OrderServices(IOrderRepository _repo,RabbitmqProducer _producer,RabbitmqConsumer _consumer) : IOrderService
    {
        public async Task<ApiResponse<IEnumerable<ProductModel>>> GetProducts()
        {
            try
            {
                var response = await _repo.GetAllProducts();
                return new ApiResponse<IEnumerable<ProductModel>>()
                {
                    Data = response,
                    Message = "success",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductModel>>()
                {
                    Message = ex.Message,
                    StatusCode=500,
                    Error="error in getting the products"
                    
                };
            }

        }
        public async Task<ApiResponse<object>> PlaceOrders(Guid productiId)
        {
            string trackId = Guid.NewGuid().ToString().Substring(0,9);
            try
            {
                var response = await _repo.PlaceOrder(productiId, trackId);
                if (response > 0)
                {
                    _producer.Produce(productiId,1);
                    return new ApiResponse<object>
                    {
                        StatusCode = 200,
                        Message = "success"
                    };
                    
                }
                return new ApiResponse<object>
                {
                    StatusCode = 400,
                    Message = "error in placing order"
                };
               
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>()
                {
                    Message = ex.Message,
                    StatusCode = 500,
                    Error = "error in placing order"

                };
            }

        }
    }
}
