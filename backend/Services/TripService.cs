
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TripService : ITripService
{
    private readonly AppDbContext _db;

    public TripService(AppDbContext db)
    {
        _db = db;
    }

    private static bool IsValidStatus(string? status)
    {
        return status is "New"
            or "InProgress"
            or "Closed"
            or "Cancelled";
    }

    public ServiceResult<List<Trip>> GetAll(
        string? status = null,
        int? carriageId = null)
    {
        var query = _db.Trips.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!IsValidStatus(status))
            {
                return ServiceResult<List<Trip>>.Fail(
                    ResultCode.Invalid,
                    "Недопустимый статус поездки.");
            }

            query = query.Where(t => t.Status == status);
        }

        if (carriageId.HasValue)
        {
            if (carriageId.Value <= 0)
            {
                return ServiceResult<List<Trip>>.Fail(
                    ResultCode.Invalid,
                    "CarriageId должен быть больше 0.");
            }

            query = query.Where(
                t => t.CarriageId == carriageId.Value);
        }

        var items = query
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return ServiceResult<List<Trip>>.Ok(items);
    }

    public ServiceResult<Trip> GetById(int id)
    {
        var trip = _db.Trips.AsNoTracking()
            .FirstOrDefault(t => t.Id == id);

        if (trip is null)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.NotFound,
                "Поездка не найдена.");
        }

        return ServiceResult<Trip>.Ok(trip);
    }

    public ServiceResult<Trip> Create(
        CreateTripRequest request,
        int userId)
    {
        var title = request.Title?.Trim() ?? "";
        var description = request.Description?.Trim() ?? "";

        if (title.Length < 5 || title.Length > 80)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Тема должна содержать от 5 до 80 символов.");
        }

        if (description.Length < 10 ||
            description.Length > 500)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Описание должно содержать от 10 до 500 символов.");
        }

        if (!_db.Carriages.Any(
            c => c.Id == request.CarriageId))
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Указанный тип вагона не существует.");
        }

        if (!_db.Users.Any(u => u.Id == userId))
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Пользователь не существует.");
        }

        using var transaction =
            _db.Database.BeginTransaction();

        var trip = new Trip
        {
            Number = Guid.NewGuid().ToString("N")[..20],
            Title = title,
            Description = description,
            CarriageId = request.CarriageId,
            Status = "New",
            CreatedByUserId = userId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };

        _db.Trips.Add(trip);
        _db.SaveChanges();

        trip.Number = $"П-{trip.Id:D4}";

        _db.SaveChanges();

        transaction.Commit();

        return ServiceResult<Trip>.Ok(trip);
    }

    public ServiceResult<Trip> Assign(
        int id,
        int assigneeUserId)
    {
        if (assigneeUserId <= 0)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "AssigneeUserId должен быть больше 0.");
        }

        using var transaction =
            _db.Database.BeginTransaction(
                System.Data.IsolationLevel.RepeatableRead);

        var trip = _db.Trips
            .FirstOrDefault(t => t.Id == id);

        if (trip is null)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.NotFound,
                "Поездка не найдена.");
        }

        if (trip.Status == "Closed" ||
            trip.Status == "Cancelled")
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Conflict,
                "Нельзя назначить проводника на завершённую или отменённую поездку.");
        }

        var user = _db.Users.AsNoTracking()
            .FirstOrDefault(u => u.Id == assigneeUserId);

        if (user is null)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Назначаемый пользователь не существует.");
        }

        if (user.Role != "conductor")
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Ответственным может быть только проводник.");
        }

        if (trip.CreatedByUserId == assigneeUserId)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Conflict,
                "Создатель поездки не может быть назначен ответственным за неё.");
        }

        trip.AssigneeUserId = assigneeUserId;

        _db.SaveChanges();

        transaction.Commit();

        return ServiceResult<Trip>.Ok(trip);
    }

    public ServiceResult<Trip> ChangeStatus(
        int id,
        string status,
        int userId,
        string role)
    {
        using var transaction =
            _db.Database.BeginTransaction(
                System.Data.IsolationLevel.RepeatableRead);

        var trip = _db.Trips
            .FirstOrDefault(t => t.Id == id);

        if (trip is null)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.NotFound,
                "Поездка не найдена.");
        }

        if (!IsValidStatus(status))
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Invalid,
                "Недопустимый статус поездки.");
        }

        // Проверка прав пассажира
        if (role == "passenger")
        {
            if (trip.CreatedByUserId != userId ||
                status != "Cancelled")
            {
                return ServiceResult<Trip>.Fail(
                    ResultCode.Forbidden,
                    "Пассажир может отменять только свои поездки.");
            }
        }

        // Проверка прав проводника
        else if (role == "conductor")
        {
            if (trip.AssigneeUserId != userId ||
                (status != "InProgress" &&
                 status != "Closed"))
            {
                return ServiceResult<Trip>.Fail(
                    ResultCode.Forbidden,
                    "Проводник может изменять только назначенные ему поездки.");
            }
        }
        else
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Forbidden,
                "Недостаточно прав.");
        }

        // Проверка допустимости перехода
        bool allowed =
            (trip.Status == "New" &&
             status == "InProgress") ||
            (trip.Status == "InProgress" &&
             status == "Closed") ||
            (trip.Status == "New" &&
             status == "Cancelled");

        if (!allowed)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Conflict,
                $"Переход из статуса {trip.Status} в {status} запрещён.");
        }

        // Для начала поездки необходим проводник
        if (status == "InProgress" &&
            trip.AssigneeUserId is null)
        {
            return ServiceResult<Trip>.Fail(
                ResultCode.Conflict,
                "Перед началом поездки необходимо назначить проводника.");
        }

        trip.Status = status;

        _db.SaveChanges();

        transaction.Commit();

        return ServiceResult<Trip>.Ok(trip);
    }
}
