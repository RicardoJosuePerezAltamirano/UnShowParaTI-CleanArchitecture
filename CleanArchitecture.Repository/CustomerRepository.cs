using CleanArchitecture.Abstractions.Repositories;
using CleanArchitecture.Entities;

namespace CleanArchitecture.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        public Task<Customer> CreateAsync(Customer customer)
        {
            //TODO: conecta a base de datos SQL Server
            throw new NotImplementedException();
        }
    }
}
