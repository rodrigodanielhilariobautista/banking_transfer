using Banking.Application.Features.Transfers;
using Banking.Application.Features.Transfers.DTOs;
using Banking.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Banking.API.Controllers;

[ApiController]
[Route("api/v1/transfers")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _transferService;
    
    public TransfersController(ITransferService transferService)
    {
        _transferService = transferService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransferResponseDto>>> GetTransfers(
        [FromQuery] string customerId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Parámetro requerido",
                "El parámetro customerId es requerido",
                new Dictionary<string, string[]> { { "customerId", new[] { "El campo customerId es requerido" } } });
        }
        
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;
        
        try
        {
            var transfers = await _transferService.GetByCustomerIdAsync(customerId, from, to, status, page, pageSize);
            return Ok(transfers);
        }
        catch (Exception ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                ex.Message);
        }
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<TransferResponseDto>> GetTransfer(string id, [FromQuery] string customerId)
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
            var transfer = await _transferService.GetByIdAsync(id, customerId);
            return Ok(transfer);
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
    
    [HttpPost]
    public async Task<ActionResult<TransferResponseDto>> CreateTransfer(CreateTransferDto dto)
    {
        try
        {
            var transfer = await _transferService.CreateAsync(dto);
            
            var isNew = transfer.CreatedAt >= DateTime.UtcNow.AddSeconds(-5);
            
            if (isNew)
            {
                return CreatedAtAction(
                    nameof(GetTransfer), 
                    new { id = transfer.Id, customerId = transfer.CustomerId }, 
                    transfer);
            }
            
            return Ok(transfer);
        }
        catch (KeyNotFoundException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                ex.Message);
        }
        catch (ArgumentException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status400BadRequest,
                "Regla de negocio violada",
                ex.Message,
                new Dictionary<string, string[]> 
                { 
                    { "amount", new[] { ex.Message } } 
                });
        }
        catch (Exception ex)
        {
            return CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                $"Error interno: {ex.Message}");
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
