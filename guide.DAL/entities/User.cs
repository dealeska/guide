using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace guide.DAL.entities
{
	public class User
	{
		public long Id { get; set; }

		[Required]
		[MaxLength(70)]
		public string Username { get; set; }
		
		[Required]
		[MaxLength(10)]
		public string Role { get; set; }

		[Required]
		[MaxLength(64)]
		public string Password { get; set; }
		
		
		[Required]
		[StringLength(8)]
		public string Salt { get; set; }

		public List<CourseStep> CompletedSteps { get; set; } = new List<CourseStep>();
	}
}
