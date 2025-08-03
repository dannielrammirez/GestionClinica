using GestionClinica.CrossCutting.Common;

namespace GestionClinica.CrossCutting.Utilities
{
	public static class ResponseFactory
	{
		public static GenericResponse<T> Ok<T>(T data, string message = "", string? traceId = null)
			=> GenericResponse<T>.Ok(data, message, traceId);

		public static GenericResponse<T> Fail<T>(List<string> errors, string message = "", string? traceId = null)
			=> GenericResponse<T>.Fail(errors, message, traceId);
	}
}