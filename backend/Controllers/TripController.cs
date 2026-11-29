
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/trips")]
[Produces("application/json")]
public class TripController : ControllerBase
{
    private readonly ITripService _service;

    public TripController(ITripService service)
    {
        _service = service;
    }

    // GET /api/trips
    [HttpGet]
    [ProducesResponseType(typeof(List<TripResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public ActionResult<List<TripResponse>> GetAll(
        [FromQuery] string? status,
        [FromQuery] int? carriageId)
    {
        var result = _service.GetAll(status, carriageId);

        if (result.Code != ResultCode.Success)
            return ToProblem(result);

        return Ok(result.Value!
            .Select(ToResponse)
            .ToList());
    }

    // GET /api/trips/{id}
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TripResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public ActionResult<TripResponse> GetById(int id)
    {
        var result = _service.GetById(id);

        if (result.Code != ResultCode.Success)
            return ToProblem(result);

        return Ok(ToResponse(result.Value!));
    }

    // POST /api/trips
    [HttpPost]
    [Authorize(Roles = "passenger")]
    [ProducesResponseType(typeof(TripResponse), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public ActionResult<TripResponse> Create(
        [FromBody] CreateTripRequest request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Problem(
                statusCode: 401,
                title: "Необходима аутентификация");
        }

        var result = _service.Create(request, userId);

        if (result.Code != ResultCode.Success)
            return ToProblem(result);

        var created = result.Value!;

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ToResponse(created));
    }

    // PATCH /api/trips/{id}/assignee
    [HttpPatch("{id}/assignee")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(TripResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public ActionResult<TripResponse> Assign(
        int id,
        [FromBody] UpdateAssigneeRequest request)
    {
        var result = _service.Assign(
            id, request.AssigneeUserId);

        if (result.Code != ResultCode.Success)
            return ToProblem(result);

        return Ok(ToResponse(result.Value!));
    }

    // PATCH /api/trips/{id}/status
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "passenger,conductor")]
    [ProducesResponseType(typeof(TripResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 403)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public ActionResult<TripResponse> ChangeStatus(
        int id,
        [FromBody] UpdateStatusRequest request)
    {
        if (!TryGetUserId(out var userId))
        {
            return Problem(
                statusCode: 401,
                title: "Необходима аутентификация");
        }

        var role = User.FindFirstValue(ClaimTypes.Role) ?? "";

        var result = _service.ChangeStatus(
            id, request.Status, userId, role);

        if (result.Code != ResultCode.Success)
            return ToProblem(result);

        return Ok(ToResponse(result.Value!));
    }

    // Преобразование результата сервиса в HTTP-ответ
    private ObjectResult ToProblem<T>(
        ServiceResult<T> result)
    {
        return result.Code switch
        {
            ResultCode.NotFound => Problem(
                statusCode: 404,
                title: "Ресурс не найден",
                detail: result.Message),

            ResultCode.Conflict => Problem(
                statusCode: 409,
                title: "Нарушение бизнес-правил",
                detail: result.Message),

            ResultCode.Invalid => Problem(
                statusCode: 400,
                title: "Некорректные данные",
                detail: result.Message),

            ResultCode.Forbidden => Problem(
                statusCode: 403,
                title: "Недостаточно прав",
                detail: result.Message),

            _ => Problem(
                statusCode: 500,
                title: "Внутренняя ошибка сервера")
        };
    }

    // Получение идентификатора пользователя из Cookie
    private bool TryGetUserId(out int userId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId) && userId > 0;
    }

    private static TripResponse ToResponse(Trip t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        CarriageId = t.CarriageId,
        CreatedByUserId = t.CreatedByUserId,
        AssigneeUserId = t.AssigneeUserId,
        CreatedAt = t.CreatedAt
    };
}
