using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DbInfo _dbInfo;

        public CustomerRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Customer>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var customers = await cn.QueryAsync<Customer>("Select * From Customer");
            return customers.ToList();
        }

        public async Task<Customer> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Customer>("Select * From Customer WHERE Id = @Id", new { id });
        }

        public async Task<List<Customer>> GetBySupportRepId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var customers = await cn.QueryAsync<Customer>("Select * From Customer WHERE SupportRepId = @Id", new { id });
            return customers.ToList();
        }
    }
}
