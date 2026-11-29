
using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITripService
{
    ServiceResult<List<Trip>> GetAll(
        string? status = null,
        int? carriageId = null);

    ServiceResult<Trip> GetById(int id);

    ServiceResult<Trip> Create(
        CreateTripRequest request,
        int userId);

    ServiceResult<Trip> Assign(
        int id,
        int assigneeUserId);

    ServiceResult<Trip> ChangeStatus(
        int id,
        string status,
        int userId,
        string role);
}
