using Microsoft.AspNetCore.Mvc;
using SisAzul.Application.DTOs;
using SisAzul.Application.Interfaces;
using SisAzul.Infrastructure.Singletons;

namespace SisAzul.Api.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    private readonly ICustomerService _customerService = customerService;

    [HttpGet]    
    public async Task<IActionResult> Get()
    {
        var result = Enumerable.Empty<CustomerDto>();

        try
        {
            result = await _customerService.GetCustomersAsync();
            LoggerSingleton.Instance.LogInfo("Retrieved customers successfully");
        }
        catch (Exception ex)
        {
            LoggerSingleton.Instance.LogError("Error retrieving customers", ex);
        }        

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = null as CustomerDto;

        try
        {
            result = await _customerService.GetCustomerByIdAsync(id);
        }
        catch (Exception ex)
        {
            LoggerSingleton.Instance.LogError($"Error retrieving customer with ID {id}", ex);
        }        

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CustomerDto customerDto)
    {
        var result = null as CustomerDto;

        try
        {
            result = await _customerService.CreateCustomerAsync(customerDto);
            LoggerSingleton.Instance.LogInfo($"Created customer with ID {customerDto.Id} successfully");
        }
        catch (Exception ex)
        {
            LoggerSingleton.Instance.LogError("Error creating customer", ex);
        }        

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] CustomerDto customerDto)
    {
        try
        {
            await _customerService.UpdateCustomerAsync(id, customerDto);
            LoggerSingleton.Instance.LogInfo($"Updated customer with ID {id} successfully");
        }
        catch (Exception ex)
        {
            LoggerSingleton.Instance.LogError($"Error updating customer with ID {id}", ex);
        }        

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _customerService.DeleteCustomerAsync(id);
            LoggerSingleton.Instance.LogInfo($"Deleted customer with ID {id} successfully");
        }
        catch (Exception ex)
        {
            LoggerSingleton.Instance.LogError($"Error deleting customer with ID {id}", ex);
        }        

        return Ok();
    }
}
