using CleanArchitecture.DTO;
using CleanArchitecture.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Abstractions.UseCases
{
    public interface IAddCustomerInputPort
    {
        Task<CustomerDTO> Handle(CustomerDTO customer);
    }
}
