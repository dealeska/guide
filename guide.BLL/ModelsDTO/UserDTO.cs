using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using guide.DAL.entities;

namespace guide.BLL.ModelsDTO
{
    public class UserDTO
    {
        public long Id { get; set; }
        
        public string Username { get; set; }
        
        public IEnumerable<CourseDTO> CreatedCourses { get; set; }
        public IEnumerable<CourseDTO> History { get; set; }
        
        public UserDTO()
        {
            CreatedCourses = new List<CourseDTO>();
            History = new List<CourseDTO>();
        }
        public UserDTO(User user) : this()
        {
            Id = user.Id;
            Username = user.Username;
        }
    }
}