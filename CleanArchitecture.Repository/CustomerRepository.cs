using CleanArchitecture.Abstractions.Repositories;
using CleanArchitecture.Entities;

namespace CleanArchitecture.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        public async Task<Customer> CreateAsync(Customer customer)
        {
            //TODO: conecta a base de datos SQL Server
            //throw new NotImplementedException();
            Console.WriteLine("Uso de repositorio add en SQL Server");
            return customer;
        }
    }
}
