namespace RestAPI_Labb.DTOs
{
	public class PersonDto
	{
		public int Id { get; init; }
		public string FirstName { get; init; } = null!;
		public string LastName { get; init; } = null!;
		public string? PhoneNumber { get; init; }
		public string? Email { get; init; }

	}
}
