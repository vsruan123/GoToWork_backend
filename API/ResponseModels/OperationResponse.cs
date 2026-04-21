using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace API.ResponseModels;

public class OperationResponse
{
	protected HttpStatusCode StatusCode { get; set; }

	protected object? Result { get; set; }

	protected string? FileName { get; set; }

	public IActionResult GetResponse(HttpRequest request, HttpResponse response)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(response);

		response.StatusCode = (int)StatusCode;

		if (Result is null)
		{
			return new StatusCodeResult((int)StatusCode);
		}
		if (Result is Stream stream)
		{
			return new FileStreamResult(stream, "application/octet-stream")
			{
				FileDownloadName = FileName
			};
		}

		return new ObjectResult(Result);
	}

	public static OperationResponse OK<TData>(TData data) => new() { StatusCode = HttpStatusCode.OK, Result = data };

	public static OperationResponse NoContent() => new() { StatusCode = HttpStatusCode.NoContent };

	public static OperationResponse BadRequest(string? errorMessage = null) => new() { StatusCode = HttpStatusCode.BadRequest, Result = errorMessage };

	public static OperationResponse NotFound(string? errorMessage = null) => new() { StatusCode = HttpStatusCode.NotFound, Result = errorMessage };
	
	public static OperationResponse InternalServerError(string? errorMessage = null) => new() { StatusCode = HttpStatusCode.InternalServerError, Result = errorMessage };
}