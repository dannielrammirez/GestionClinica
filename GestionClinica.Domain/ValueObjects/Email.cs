using System.Text.RegularExpressions;

namespace GestionClinica.Domain.ValueObjects
{
	public sealed class Email
	{
		public string Value { get; }
		public Email(string value)
		{
			if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
				throw new ArgumentException("Email inválido.");
			Value = value;
		}

		public override bool Equals(object obj) => Value == ((Email)obj).Value;
		public override int GetHashCode() => Value.GetHashCode();
	}
}