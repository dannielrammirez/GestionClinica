namespace GestionClinica.CrossCutting.Common
{
	public class GenericResponse<T>
	{
		public bool Success { get; private set; }
		public string Message { get; private set; }
		public T? Data { get; private set; }
		public List<string>? Errors { get; private set; }
		public string? TraceId { get; private set; }
		public DateTime Timestamp { get; private set; }

		private GenericResponse()
		{
			Timestamp = DateTime.UtcNow;
		}

		public static GenericResponse<T> Ok(T data, string message = "", string? traceId = null)
			=> new GenericResponse<T>
			{
				Success = true,
				Message = message,
				Data = data,
				TraceId = traceId
			};

		public static GenericResponse<T> Fail(List<string> errors, string message = "", string? traceId = null)
			=> new GenericResponse<T>
			{
				Success = false,
				Message = message,
				Errors = errors,
				TraceId = traceId
			};
	}
}