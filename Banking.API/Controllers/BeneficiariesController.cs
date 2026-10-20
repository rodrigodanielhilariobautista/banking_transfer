using Banking.Application.Features.Beneficiaries;
using Banking.Application.Features.Beneficiaries.DTOs;
using Banking.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Banking.API.Controllers;

[ApiController]
[Route("api/v1/beneficiaries")]
public class BeneficiariesController : ControllerBase
{
    private readonly IBeneficiaryService _beneficiaryService;
    
    public BeneficiariesController(IBeneficiaryService beneficiaryService)
    {
        _beneficiaryService = beneficiaryService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BeneficiaryResponseDto>>> GetBeneficiaries([FromQuery] string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Parámetro requerido",
                "El parámetro customerId es requerido",
                new Dictionary<string, string[]> { { "customerId", new[] { "El campo customerId es requerido" } } });
        }
        
        var beneficiaries = await _beneficiaryService.GetByCustomerIdAsync(customerId);
        return Ok(beneficiaries);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<BeneficiaryResponseDto>> GetBeneficiary(string id, [FromQuery] string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Parámetro requerido",
                "El parámetro customerId es requerido",
                new Dictionary<string, string[]> { { "customerId", new[] { "El campo customerId es requerido" } } });
        }
        
        try
        {
            var beneficiary = await _beneficiaryService.GetByIdAsync(id, customerId);
            return Ok(beneficiary);
        }
        catch (KeyNotFoundException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                ex.Message);
        }
    }
    
    [HttpPost]
    public async Task<ActionResult<BeneficiaryResponseDto>> CreateBeneficiary(CreateBeneficiaryDto dto)
    {
        try
        {
            var created = await _beneficiaryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetBeneficiary), 
                new { id = created.Id, customerId = created.CustomerId }, 
                created);
        }
        catch (ArgumentException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                ex.Message);
        }
        catch (Exception ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                ex.Message);
        }
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult<BeneficiaryResponseDto>> UpdateBeneficiary(
        string id, 
        [FromQuery] string customerId, 
        UpdateBeneficiaryDto dto)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Parámetro requerido",
                "El parámetro customerId es requerido",
                new Dictionary<string, string[]> { { "customerId", new[] { "El campo customerId es requerido" } } });
        }
        
        try
        {
            var updated = await _beneficiaryService.UpdateAsync(id, customerId, dto);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                ex.Message);
        }
        catch (ConcurrencyException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status409Conflict,
                "Conflicto de concurrencia",
                ex.Message);
        }
        catch (ArgumentException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                ex.Message);
        }
        catch (Exception ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                ex.Message);
        }
    }
    
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBeneficiary(string id, [FromQuery] string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Parámetro requerido",
                "El parámetro customerId es requerido",
                new Dictionary<string, string[]> { { "customerId", new[] { "El campo customerId es requerido" } } });
        }
        
        try
        {
            var deleted = await _beneficiaryService.DeleteAsync(id, customerId);
            if (deleted)
            {
                return Ok(new 
                { 
                    message = "Beneficiario desactivado exitosamente",
                    beneficiaryId = id,
                    action = "soft_delete",
                    timestamp = DateTime.UtcNow
                });
            }
            return CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                $"Beneficiario con ID {id} no encontrado");
        }
        catch (KeyNotFoundException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                ex.Message);
        }
        catch (Exception ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                ex.Message);
        }
    }
    
    private ObjectResult CreateProblemDetails(
        int statusCode, 
        string title, 
        string detail, 
        Dictionary<string, string[]>? errors = null)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path,
            Type = GetProblemType(statusCode)
        };
        
        if (errors != null)
        {
            problemDetails.Extensions["errors"] = errors;
        }
        
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow.ToString("o");
        
        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
    
    private static string GetProblemType(int statusCode)
    {
        return statusCode switch
        {
            400 => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            404 => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            409 => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
            500 => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            _ => "https://tools.ietf.org/html/rfc7231"
        };
    }
}
