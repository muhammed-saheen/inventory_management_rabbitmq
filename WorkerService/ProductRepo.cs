using Dapper;
using Shared.Database;
namespace WorkerService
{
    public interface IProductRepo
    {
        public Task<int> UpdateStock(Guid productId, int quantity);

    }
    public class ProductRepo(IConnectionFactory _connectionFactory) : IProductRepo
    {

        public async Task<int> UpdateStock(Guid productId, int quantity)
        {
            using var _connection = _connectionFactory.CreateConnection();
            var sql = @"UPDATE products 
                SET stock = stock-@Quantity
                WHERE id = @ProductId";

            var response = await _connection.ExecuteAsync(sql, new
            {
                Quantity = quantity,
                ProductId = productId
            });

            return response;
        }
    }
}
