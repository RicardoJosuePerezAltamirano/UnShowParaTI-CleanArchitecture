using CleanArchitecture.Abstractions.UseCases;
using CleanArchitecture.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IAddCustomerInputPort addCustomerInputPort;

        public CustomerController(IAddCustomerInputPort addCustomerInputPort)
        {
            this.addCustomerInputPort = addCustomerInputPort;
        }
        [HttpPost]
        public async Task<IActionResult> Add(CustomerDTO customerDTO)
        {
            var response = await addCustomerInputPort.Handle(customerDTO);
            return Ok(response);
        }
    }
}
