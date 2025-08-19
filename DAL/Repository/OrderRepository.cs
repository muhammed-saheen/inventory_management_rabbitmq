using DAL.Models;
using Dapper;
using Shared.Database;

namespace DAL.Repository
{
    public interface IOrderRepository
    {
        public Task<IEnumerable<ProductModel>> GetAllProducts();
        public Task<int> PlaceOrder(Guid productid, string trackid);


    }
    public class OrderRepository(IConnectionFactory _db) : IOrderRepository
    {
        public async Task<IEnumerable<ProductModel>> GetAllProducts()
        {
            using var _connection = _db.CreateConnection();
            var result = await _connection.QueryAsync<ProductModel>("select * from products");
            return result;
        }
        public async Task<int> PlaceOrder(Guid productid, string trackid)
        {
            using var _connection = _db.CreateConnection();
            var sql = "INSERT INTO orders (id, product_id, trackid) VALUES (UUID(), @ProductId, @TrackId)";
            var response = await _connection.ExecuteAsync(sql, new
            {
                ProductId = productid,
                TrackId = trackid
            });
            return response;
        }

       


    }
}
