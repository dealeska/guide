using System.ComponentModel.DataAnnotations;

namespace guide.DAL.entities
{
	public class Review
	{
		public long Id { get; set; }
		public bool ForStep { get; set; }

		[Required]
		[MaxLength(300)]
		public string Text { get; set; }


		public Course Course { get; set; }
		public CourseStep CourseStep { get; set; }

		public User User { get; set; }
	}
}
