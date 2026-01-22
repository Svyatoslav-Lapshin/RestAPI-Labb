namespace RestAPI_Labb.Data
{
	public class PersonInterestLink
	{

		public int PeronInterestLinkID { get; set; }

		public string Url { get; set; } = null!;

		public int PersonInterestID { get; set; }
		public PersonInterest PersonInterest { get; set; } = null!;	

	}
}
