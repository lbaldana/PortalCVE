using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DataEntry.Presentation.Common;

public class BaseController : ControllerBase
{
    protected int GetCurrentUserId()
        => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new NullReferenceException());

    protected string GetCurrentUserEmail() =>
        User.FindFirst(ClaimTypes.Email)?.Value ?? throw new NullReferenceException();

    protected IActionResult Ok<T>(T data)
        => data is ApiResponse alreadyWrapped
            ? base.Ok(alreadyWrapped)
            : base.Ok(new ApiResponseWithData<T> { Data = data, Success = true });

    protected IActionResult Ok<T>(T data, string message)
        => data is ApiResponse alreadyWrapped
            ? base.Ok(alreadyWrapped)
            : base.Ok(new ApiResponseWithData<T> { Data = data, Success = true, Message = message });

    protected IActionResult Created<T>(string routeName, object routeValues, T data)
        => data is ApiResponse alreadyWrapped
            ? base.CreatedAtRoute(routeName, routeValues, alreadyWrapped)
            : base.CreatedAtRoute(routeName, routeValues, new ApiResponseWithData<T> { Data = data, Success = true });

    protected IActionResult Created<T>(string routeName, object routeValues, T data, string message)
        => base.CreatedAtRoute(routeName, routeValues, new ApiResponseWithData<T> { Data = data, Success = true, Message = message });

    protected IActionResult BadRequest(string message)
        => base.BadRequest(new ApiResponse { Message = message, Success = false });

    protected IActionResult NotFound(string message = "Resource not found")
        => base.NotFound(new ApiResponse { Message = message, Success = false });

    protected IActionResult OkPaginated<T>(PaginatedList<T> pagedList)
        => base.Ok(new
        {
            currentPage = pagedList.CurrentPage,
            totalPages = pagedList.TotalPages,
            totalCount = pagedList.TotalCount,
            data = pagedList.Items,
            success = true,
            message = (pagedList.TotalCount == 0) ? "No records found" : $"{pagedList.TotalCount} records retrived successfully",
            errors = Array.Empty<object>()
        });

    protected IActionResult OkPaginated<T>(IEnumerable<T> items, int currentPage, int totalPages, int totalCount)
        => base.Ok(new
        {
            currentPage,
            totalPages,
            totalCount,
            data = items,
            success = true,
            message = totalCount == 0 ? "No records found" : $"{totalCount} records retrived successfully",
            errors = Array.Empty<object>()
        });
}
