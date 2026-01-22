namespace RestAPI_Labb.Data
{
	public class PersonInterest
	{
		public int PersonInterestID { get; set; }

		public int PersonID { get; set; }
		public Person Person { get; set; } = null!;

		public int InterestID { get; set; }
		public Interest Interest { get; set; } = null!;

		public ICollection<PersonInterestLink> PersonInterestLinks { get; set; } = new List<PersonInterestLink>();	


	}

}
