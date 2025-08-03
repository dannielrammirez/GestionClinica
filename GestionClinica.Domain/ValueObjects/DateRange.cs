namespace GestionClinica.Domain.ValueObjects
{
	public sealed class DateRange
	{
		public DateTime Start { get; }
		public DateTime End { get; }
		public DateRange(DateTime start, DateTime end)
		{
			if (end <= start)
				throw new ArgumentException("Rango de fechas inválido.");
			Start = start;
			End = end;
		}

		public bool Overlaps(DateRange other) =>
			Start < other.End && End > other.Start;
	}
}