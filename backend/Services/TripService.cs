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

    public List<Trip> GetAll(
        string? status = null,
        int? carriageId = null)
    {
        var query = _db.Trips.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (status != "New" &&
                status != "InProgress" &&
                status != "Closed" &&
                status != "Cancelled")
            {
                throw new ArgumentException(
                    "Недопустимый статус поездки.");
            }

            query = query.Where(t => t.Status == status);
        }

        if (carriageId.HasValue)
        {
            if (carriageId.Value <= 0)
            {
                throw new ArgumentException(
                    "CarriageId должен быть больше 0.");
            }

            query = query.Where(
                t => t.CarriageId == carriageId.Value);
        }

        return query
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }

    public Trip? GetById(int id) =>
        _db.Trips.AsNoTracking()
            .FirstOrDefault(t => t.Id == id);

    public Trip Create(CreateTripRequest request, int userId)
    {
        var title = request.Title?.Trim() ?? "";
        var description = request.Description?.Trim() ?? "";

        if (title.Length < 5 || title.Length > 80)
        {
            throw new ArgumentException(
                "Тема должна содержать от 5 до 80 символов.");
        }

        if (description.Length < 10 || description.Length > 500)
        {
            throw new ArgumentException(
                "Описание должно содержать от 10 до 500 символов.");
        }

        if (!_db.Carriages.Any(c => c.Id == request.CarriageId))
        {
            throw new ArgumentException(
                "Указанный тип вагона не существует.");
        }

        if (!_db.Users.Any(u => u.Id == userId))
        {
            throw new ArgumentException(
                "Пользователь не существует.");
        }

        using var transaction = _db.Database.BeginTransaction();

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

        return trip;
    }

    public Trip? Assign(int id, int assigneeUserId)
    {
        using var transaction = _db.Database.BeginTransaction(
            System.Data.IsolationLevel.RepeatableRead);

        var trip = _db.Trips.FirstOrDefault(t => t.Id == id);

        if (trip is null)
            return null;

        if (trip.Status == "Closed" ||
            trip.Status == "Cancelled")
        {
            throw new InvalidOperationException(
                "Нельзя назначить проводника на завершённую или отменённую поездку.");
        }

        var user = _db.Users.AsNoTracking()
            .FirstOrDefault(u => u.Id == assigneeUserId);

        if (user is null)
        {
            throw new ArgumentException(
                "Назначаемый пользователь не существует.");
        }

        if (user.Role != "conductor")
        {
            throw new ArgumentException(
                "Ответственным может быть только проводник.");
        }

        if (trip.CreatedByUserId == assigneeUserId)
        {
            throw new InvalidOperationException(
                "Создатель поездки не может быть назначен ответственным за неё.");
        }

        trip.AssigneeUserId = assigneeUserId;

        _db.SaveChanges();

        transaction.Commit();

        return trip;
    }

    public Trip? ChangeStatus(
        int id,
        string status,
        int userId,
        string role)
    {
        using var transaction = _db.Database.BeginTransaction(
            System.Data.IsolationLevel.RepeatableRead);

        var trip = _db.Trips.FirstOrDefault(t => t.Id == id);

        if (trip is null)
            return null;

        // Проверка допустимости статуса
        if (status != "New" &&
            status != "InProgress" &&
            status != "Closed" &&
            status != "Cancelled")
        {
            throw new ArgumentException(
                "Недопустимый статус поездки.");
        }

        // Проверка прав пассажира
        if (role == "passenger")
        {
            if (trip.CreatedByUserId != userId ||
                status != "Cancelled")
            {
                throw new UnauthorizedAccessException(
                    "Пассажир может отменять только свои поездки.");
            }
        }

        // Проверка прав проводника
        else if (role == "conductor")
        {
            if (trip.AssigneeUserId != userId ||
                (status != "InProgress" && status != "Closed"))
            {
                throw new UnauthorizedAccessException(
                    "Проводник может изменять только назначенные ему поездки.");
            }
        }
        else
        {
            throw new UnauthorizedAccessException(
                "Недостаточно прав.");
        }

        // Проверка допустимости перехода
        bool allowed =
            (trip.Status == "New" && status == "InProgress") ||
            (trip.Status == "InProgress" && status == "Closed") ||
            (trip.Status == "New" && status == "Cancelled");

        if (!allowed)
        {
            throw new InvalidOperationException(
                $"Переход из статуса {trip.Status} в {status} запрещён.");
        }

        // Для начала поездки необходим проводник
        if (status == "InProgress" &&
            trip.AssigneeUserId is null)
        {
            throw new InvalidOperationException(
                "Перед началом поездки необходимо назначить проводника.");
        }

        trip.Status = status;

        _db.SaveChanges();

        transaction.Commit();

        return trip;
    }
}