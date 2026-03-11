using System;

namespace ShopProject
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    class Program
    {
        private const string ConnectionString = "Server=.;Database=ShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        static async Task Main()
        {
            var service = new ProductService(ConnectionString);

            var id = await service.CreateAsync(new Product { Name = "Laptop", Price = 1200, Stock = 5 });

            var products = await service.GetAllAsync();

            var product = await service.GetByIdAsync(id);
            if (product != null)
            {
                product.Price = 1150;
                await service.UpdateAsync(product);
            }

            await service.DeleteAsync(id);
        }
    }

    public class ProductService
    {
        private readonly string _cs;
        public ProductService(string cs) => _cs = cs;
        private IDbConnection DB => new SqlConnection(_cs);

        public async Task<int> CreateAsync(Product p) =>
            await DB.QuerySingleAsync<int>(@"INSERT INTO Products (Name, Price, Stock) 
                                            VALUES (@Name, @Price, @Stock);
                                            SELECT CAST(SCOPE_IDENTITY() as int);", p);

        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await DB.QueryAsync<Product>("SELECT * FROM Products");

        public async Task<Product> GetByIdAsync(int id) =>
            await DB.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE Id = @Id", new { Id = id });

        public async Task<bool> UpdateAsync(Product p) =>
            await DB.ExecuteAsync("UPDATE Products SET Name=@Name, Price=@Price, Stock=@Stock WHERE Id=@Id", p) > 0;

        public async Task<bool> DeleteAsync(int id) =>
            await DB.ExecuteAsync("DELETE FROM Products WHERE Id = @Id", new { Id = id }) > 0;
    }
}