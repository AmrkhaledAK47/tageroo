using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Services.Orders;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Orders;
using TagerAI.DAL.Data.Models.Orders.Enums;

namespace TagerAI.API.Controllers.Orders;

[ApiController]
[Route("api/orders")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class OrdersController : ControllerBase
{
    private readonly IOrderStatusService _orderStatusService;
    private readonly IOrderService _orderService;

    public OrdersController(IOrderStatusService orderStatusService, IOrderService orderService)
    {
        _orderStatusService = orderStatusService;
        _orderService = orderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(GeneralResult<PaginatedList<OrderSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? status,
        [FromQuery] string? dateFilter,
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _orderService.GetOrdersAsync(tenantId.Value, status, dateFilter, search, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<OrderDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderDetails(Guid orderId)
    {
        var (tenantId, _, _) = ExtractClaims();
        if (tenantId == null) return Unauthorized();

        var result = await _orderService.GetOrderDetailsAsync(orderId, tenantId.Value);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GeneralResult<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var (tenantId, userId, tenantRole) = ExtractClaims();
        if (tenantId == null || userId == null)
            return Unauthorized();

        var result = await _orderService.CreateOrderAsync(dto, tenantId.Value, userId.Value);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{orderId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrder(Guid orderId, [FromBody] UpdateOrderDto dto)
    {
        var (tenantId, userId, _) = ExtractClaims();
        if (tenantId == null || userId == null) return Unauthorized();

        var result = await _orderService.UpdateOrderAsync(orderId, dto, tenantId.Value, userId.Value);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpDelete("{orderId:guid}")]
    [ProducesResponseType(typeof(GeneralResult<OrderStatusResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(Guid orderId)
    {
        var (tenantId, userId, tenantRole) = ExtractClaims();
        if (tenantId == null || userId == null) return Unauthorized();

        var result = await _orderStatusService.UpdateStatusAsync(
            orderId,
            new UpdateOrderStatusDto { ToStatus = DAL.Data.Models.Orders.Enums.OrderStates.Cancelled, Note = "Order cancelled via DELETE mapping." },
            tenantId.Value,
            userId.Value,
            tenantRole ?? string.Empty);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPut("{orderId:guid}/status")]
    [ProducesResponseType(typeof(GeneralResult<OrderStatusResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<OrderStatusResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid orderId, [FromBody] UpdateOrderStatusDto dto)
    {
        var (tenantId, userId, tenantRole) = ExtractClaims();
        if (tenantId == null || userId == null)
            return Unauthorized();

        var result = await _orderStatusService.UpdateStatusAsync(
            orderId, dto, tenantId.Value, userId.Value, tenantRole ?? string.Empty);



        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == "Forbidden"))
                return StatusCode(StatusCodes.Status403Forbidden, result);
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        if (dto.ToStatus == OrderStates.Confirmed)
        {
          await _orderService.ConfirmOrderAsync(orderId);
        }

        return Ok(result);
    }

    [HttpGet("{orderId:guid}/status-history")]
    [ProducesResponseType(typeof(GeneralResult<List<OrderStatusHistoryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatusHistory(Guid orderId)
    {
        var (tenantId, userId, _) = ExtractClaims();
        if (tenantId == null || userId == null)
            return Unauthorized();

        var result = await _orderStatusService.GetStatusHistoryAsync(orderId, tenantId.Value);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("statuses")]
    [ProducesResponseType(typeof(GeneralResult<List<string>>), StatusCodes.Status200OK)]
    public IActionResult GetAllStatuses()
    {
        var statuses = new List<string>
        {
            DAL.Data.Models.Orders.Enums.OrderStates.Received,
            DAL.Data.Models.Orders.Enums.OrderStates.Confirmed,
            DAL.Data.Models.Orders.Enums.OrderStates.Preparing,
            DAL.Data.Models.Orders.Enums.OrderStates.Ready,
            DAL.Data.Models.Orders.Enums.OrderStates.Shipped,
            DAL.Data.Models.Orders.Enums.OrderStates.Delivered,
            DAL.Data.Models.Orders.Enums.OrderStates.Complete,
            DAL.Data.Models.Orders.Enums.OrderStates.Cancelled
        };

        return Ok(GeneralResult<List<string>>.Ok(statuses));
    }

    private (Guid? TenantId, Guid? UserId, string? TenantRole) ExtractClaims()
    {
        var tenantIdClaim = User.FindFirstValue("tenant_id");
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var tenantRoleClaim = User.FindFirstValue("tenant_role");

        Guid? tenantId = Guid.TryParse(tenantIdClaim, out var tid) ? tid : null;
        Guid? userId = Guid.TryParse(userIdClaim, out var uid) ? uid : null;

        return (tenantId, userId, tenantRoleClaim);
    }

    [Authorize]
    [HttpGet("export")]
    public async Task<IActionResult> ExportOrders(
    [FromQuery] string? status,
    [FromQuery] DateTimeOffset? dateFrom,
    [FromQuery] DateTimeOffset? dateTo,
    [FromQuery] Guid? customerId)
    {
        var tenantIdClaim = User.FindFirstValue("tenant_id");
        Guid.TryParse(tenantIdClaim, out var tenantId);

        if (tenantId == null)
            return BadRequest(new { Message = "Tenant not found!" });

        var result = await _orderService.ExportOrdersAsync(tenantId, status, dateFrom, dateTo, customerId);

        if (!result.Success)
            return BadRequest(result.Errors);

        return File(result.Data!, "text/csv", $"orders_export_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
    }


    [HttpGet("OrderDetailsById/{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetOrderDetailsById(Guid id)
    {
        var result = await _orderService.getorderByidAsync(id);

        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Type == Errors.NotFoundType))
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }


}
