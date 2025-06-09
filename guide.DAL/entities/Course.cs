using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace guide.DAL.entities
{
	public class Course
	{
		public long Id { get; set; }
		public int Rate { get; set; }
		public long NumberOfSubscribers { get; set; }

		[Required]
		[MaxLength(50)]
		public string Name { get; set; }

		[Required]
		[MaxLength(50)]
		public string Subject { get; set; }

		[MaxLength(50)]
		public string SubjectArea { get; set; }

		[MaxLength(200)]
		public string Description { get; set; }
	}
}
