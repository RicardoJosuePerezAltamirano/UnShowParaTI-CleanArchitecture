using CleanArchitecture.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Abstractions.Repositories
{
    public interface ICustomerReadOnlyRepository
    {
        Task<List<Customer>> GetAllCustomers();
    }
}
