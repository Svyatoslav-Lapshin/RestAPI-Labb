namespace RestAPI_Labb.Data
{
	public class Interest
	{
		public int InterestID { get; set; }

		public string? Title { get; set; } = null!;
		public string? Description { get; set; } = null!;

		public ICollection<PersonInterest> PersonInterests { get; set; } = new List<PersonInterest>();


	}


}
