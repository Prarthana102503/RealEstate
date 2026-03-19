namespace RealEstate.Dto.Document
{
	public class DocumentDto
	{
		public int DocumentID { get; set; }
		public required string EntityType { get; set; }
		public int EntityID { get; set; }
		public required string DocumentType { get; set; }
		public required string URI { get; set; }
		public DateTime UploadedDate { get; set; }
	}
}
