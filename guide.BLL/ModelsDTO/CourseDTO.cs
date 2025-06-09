using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using guide.DAL.entities;

namespace guide.BLL.ModelsDTO
{
    public class CourseDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Rate { get; set; }
        public long NumberOfSubscribers { get; set; }
        public string Subject { get; set; }
        public string SubjectArea { get; set; }
        public string Description { get; set; }
        
        public DateTime DateCreation { get; set; }

        public UserDTO Creator { get; set; }
        
        public List<CourseStepDTO> Steps { get; set; }
        
        public List<ReviewDTO> Reviews { get; set; }

        public CourseDTO() {
            Creator = new UserDTO();
        }

        public CourseDTO(Course course) : this()
        {
            Id = course.Id;
            Name = course.Name;
            Subject = course.Subject;
            SubjectArea = course.SubjectArea;
            Rate = course.Rate;
            NumberOfSubscribers = course.NumberOfSubscribers;
            Description = course.Description;
        }
    }
}