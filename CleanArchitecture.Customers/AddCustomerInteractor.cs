using CleanArchitecture.Abstractions.Repositories;
using CleanArchitecture.Abstractions.UseCases;
using CleanArchitecture.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Customers
{
    public class AddCustomerInteractor : IAddCustomerInputPort
    {
        private readonly ICustomerRepository customerRepository;

        public AddCustomerInteractor(ICustomerRepository customerRepository)
        {
            this.customerRepository = customerRepository;
        }
        public async Task<Customer> Handle(Customer customer)
        {
            if (customer != null)
            {
                if (customer.Name.Length > 0)
                {
                    await customerRepository.CreateAsync(customer);
                }
            }
            return customer;
        }
    }
}
