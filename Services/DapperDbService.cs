using Dapper;
using InvoiceApp.Models;
using InvoiceApp.Models.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace InvoiceApp.Services
{
    public class DapperDbService(IConfiguration config)
    {
        private readonly string _connectionString = config.GetConnectionString("DefaultConnection")!;

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> CreateProductAsync(Product product)
        {
            const string sql = "EXEC CreateProduct @Name, @Price, @Stock";
            using var conn = Connection;
            return await conn.ExecuteScalarAsync<int>(sql, product);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            const string sql = "EXEC GetAllProducts";
            using var conn = Connection;
            return (await conn.QueryAsync<Product>(sql)).AsList();
        }

        public async Task<int> CreateCustomerAsync(Customer customer)
        {
            const string sql = "EXEC CreateCustomer @Name, @Email, @Phone, @Address";
            using var conn = Connection;
            return await conn.ExecuteScalarAsync<int>(sql, customer);
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            const string sql = "EXEC GetAllCustomers";
            using var conn = Connection;
            return (await conn.QueryAsync<Customer>(sql)).AsList();
        }

        public async Task<int> CreateInvoiceAsync(Invoice invoice)
        {
            using var conn = Connection;
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                int invoiceId = await conn.ExecuteScalarAsync<int>(
                    "EXEC CreateInvoice @CustomerId, @Total",
                    new { invoice.CustomerId, invoice.Total },
                    transaction
                );

                foreach (var item in invoice.Items)
                {
                    await conn.ExecuteAsync(
                        "EXEC CreateInvoiceItem @InvoiceId, @ProductId, @Quantity, @Price",
                        new { invoiceId, item.ProductId, item.Quantity, item.Price },
                        transaction
                    );
                }

                transaction.Commit();
                return invoiceId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<List<InvoiceListDto>> GetInvoicesAsync(int? customerId = null)
        {
            const string sql = "EXEC GetInvoices @CustomerId";
            using var conn = Connection;
            return (await conn.QueryAsync<InvoiceListDto>(sql, new { customerId })).AsList();
        }

        public async Task<List<InvoiceReportDto>> GetInvoiceDetailsAsync(int invoiceId)
        {
            const string sql = "EXEC GetInvoiceDetails @InvoiceId";
            using var conn = Connection;
            return (await conn.QueryAsync<InvoiceReportDto>(sql, new { invoiceId })).AsList();
        }
    }
}