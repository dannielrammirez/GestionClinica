namespace GestionClinica.Domain.ValueObjects
{
	public sealed class Specialty
	{
		public string Value { get; }

		public Specialty(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
				throw new ArgumentException("Especialidad requerida.");
			Value = value.Trim();
		}
	}
}