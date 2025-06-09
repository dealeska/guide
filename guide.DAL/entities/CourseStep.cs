using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace guide.DAL.entities
{
	public class CourseStep
	{
		public long Id { get; set; }
		public byte NumberOfSteps { get; set; }

		[Required]
		[MaxLength(50)]
		public string Header { get; set; }

		[Required]
		[MaxLength(1000)]
		public string Description { get; set; }

		public Course Course { get; set; }

		public List<User> CompletedBy { get; set; } = new List<User>();
	}
}
