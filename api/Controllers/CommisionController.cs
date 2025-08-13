using Microsoft.AspNetCore.Mvc;
using FCamara.CommissionCalculator.Application.DTOs;
using FCamara.CommissionCalculator.Application.Services;

namespace FCamara.CommissionCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CommissionController : ControllerBase
{
    private readonly ICommissionCalculationService _commissionService;
    private readonly ILogger<CommissionController> _logger;

    public CommissionController(
        ICommissionCalculationService commissionService,
        ILogger<CommissionController> logger)
    {
        _commissionService = commissionService;
        _logger = logger;
    }

    /// <summary>
    /// Calculates commission amounts for FCamara and competitors
    /// </summary>
    /// <param name="request">Commission calculation parameters</param>
    /// <returns>Commission calculation results</returns>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CommissionCalculationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CommissionCalculationResponse>> CalculateAsync(
        [FromBody] CommissionCalculationRequest request)
    {
        try
        {
            _logger.LogInformation("Calculating commission for {LocalSales} local sales, {ForeignSales} foreign sales, average amount {AverageAmount}",
                request.LocalSalesCount, request.ForeignSalesCount, request.AverageSaleAmount);

            var response = await _commissionService.CalculateCommissionAsync(request);

            _logger.LogInformation("Commission calculated successfully: FCamara={FCamaraAmount}, Competitor={CompetitorAmount}",
                response.FCamaraCommissionAmount, response.CompetitorCommissionAmount);

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request parameters");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during commission calculation");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { error = "An unexpected error occurred" });
        }
    }
}
