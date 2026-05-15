using CleanArchitecture.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Abstractions.UseCases
{
    public interface IAddCustomerInputPort
    {
        Task<Customer> Handle(Customer customer);
    }
}
