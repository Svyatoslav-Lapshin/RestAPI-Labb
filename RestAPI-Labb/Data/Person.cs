namespace RestAPI_Labb.Data
{
	public class Person
	{
		public int PersonID { get; set; }
		public string PersonFirstName { get; set; } = null!;
		public string PersonLastName { get; set; } = null!;

		public string? PhoneNumber { get; set; }
		public string? Email { get; set; }

		public ICollection<PersonInterest> PersonInterests { get; set; } = new List<PersonInterest>();




	}
}
