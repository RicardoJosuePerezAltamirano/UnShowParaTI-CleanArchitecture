using CleanArchitecture.Abstractions.Repositories;
using CleanArchitecture.Abstractions.UseCases;
using CleanArchitecture.DTO;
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

        public async Task<CustomerDTO> Handle(CustomerDTO customer)
        {
            if (customer != null)
            {
                /* Old
                Customer ToSend = new Customer()
                {
                    Id = customer.Id,
                    Name = customer.Name,
                };
                */
                Customer ToSend = new Customer(customer.Id+1)
                    .AddName(customer.Name)
                    .Build();
                Console.WriteLine("creacion de objeto en LN");
                if (customer.Name.Length > 0)
                {
                    var response=await customerRepository.CreateAsync(ToSend);
                    customer.Id=response.Id;
                }
            }
            Console.WriteLine("fin de LN");
            return customer;
        }
    }
}
