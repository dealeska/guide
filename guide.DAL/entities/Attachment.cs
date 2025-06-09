using System.ComponentModel.DataAnnotations;

namespace guide.DAL.entities
{
	public class Attachment
	{
		public long Id { get; set; }

		[Required]
		[MaxLength(20)]
		public string Type { get; set; }

		[Required]
		[MaxLength(256)]
		public string Path { get; set; }

		public CourseStep CourseStep { get; set; }
	}
}
