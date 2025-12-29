using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using guide.BLL;
using guide.BLL.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace guide.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoursesController : ControllerBase
    {

        private readonly ILogger<CoursesController> _logger;

        private readonly IWebHostEnvironment _environment;
        
        public CoursesController(ILogger<CoursesController> logger, IWebHostEnvironment appEnvironment)
        {
            _logger = logger;
            _environment = appEnvironment;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                IEnumerable<CourseDTO> courses;
                if (Request.Query.ContainsKey("subject"))
                    courses = BLL.CourseManager.Instance.GetCourses(subject: Request.Query["subject"]);
                else
                    courses = BLL.CourseManager.Instance.GetCourses();
                return Ok(courses);
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }
        
        [HttpGet("{courseId:int}")]
        public IActionResult GetCourse(long courseId)
        {
            try
            {
                var course = BLL.CourseManager.Instance.GetCourse(courseId, User.Identity.Name);
                var isSubscribed = false;
                var isVoted = false;
                if (User.Identity.IsAuthenticated)
                {
                    isSubscribed = BLL.UserManager.Instance.IsUserSubscribed(User.Identity.Name, courseId);
                    isVoted = BLL.UserManager.Instance.IsUserVoted(User.Identity.Name, courseId);
                }

                return Ok(new {Course = course, IsSubscribed = isSubscribed, IsVoted = isVoted});
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }


        [HttpGet("{courseId:int}/steps/{courseStepId:int}")]
        public IActionResult GetStep(long courseStepId)
        {
            try
            {
                return Ok(BLL.CourseManager.Instance.GetCourseStep(courseStepId, User.Identity.Name));
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpPut]
        [Authorize]
        public IActionResult CreateCourse(CourseDTO course)
        {
            try
            {
                Response.StatusCode = 200;
                return Ok(BLL.CourseManager.Instance.CreateCourse(course, User.Identity.Name));
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpPost("{courseId:int}")]
        [Authorize]
        public IActionResult EditCourse(CourseDTO course, long courseId)
        {
            try
            {
                Response.StatusCode = 200;
                BLL.CourseManager.Instance.EditCourse(course, courseId);
                return Ok();
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        
        [HttpPost("{courseId:int}/steps/{courseStepId:int}")]
        [Authorize]
        public IActionResult EditCourseStep(CourseStepDTO courseStep, int courseStepId)
        {
            try
            {
                Response.StatusCode = 200;
                BLL.CourseManager.Instance.EditStep(courseStep, courseStepId);
                return Ok();
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }
        
        
        [HttpPut("{courseId:int}")]
        [Authorize]
        public IActionResult AddStep(CourseStepDTO courseStep, int courseId)
        {
            try
            {
                return Ok(BLL.CourseManager.Instance.AddStep(courseStep, courseId));
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpDelete("{courseId:int}/steps/{courseStepId:int}")]
        [Authorize]
        public IActionResult RemoveStep(int courseStepId)
        {
            try
            {
                Response.StatusCode = 200;
                BLL.CourseManager.Instance.RemoveStep(courseStepId);
                return Ok();
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpDelete("{courseId:int}")]
        [Authorize]
        public IActionResult RemoveCourse(long courseId)
        {
            try
            {
                Response.StatusCode = 200;
                BLL.CourseManager.Instance.RemoveCourse(courseId);
                return Ok();
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpPut("{courseId:int}/reviews")]
        [Authorize]
        public IActionResult AddReviewToCourse(ReviewDTO reviewData, long courseId)
        {
            try
            {
                reviewData.Author = new UserDTO {Username = User.Identity.Name};
                BLL.CourseManager.Instance.AddReviewToCourse(reviewData, courseId);
                return Ok(new { Status="Success"});
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }
        
        [HttpPut("{courseId:int}/steps/{courseStepId:int}/reviews")]
        [Authorize]
        public IActionResult AddReviewToCourseStep(ReviewDTO reviewData, long courseId, long courseStepId)
        {
            try
            {
                reviewData.Author = new UserDTO {Username = User.Identity.Name};
                BLL.CourseManager.Instance.AddReviewToCourseStep(reviewData, courseId, courseStepId);
                return Ok(new { Status="Success"});
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpGet("createdCourses")]
        [Authorize]
        public IActionResult GetCreatedCourses()
        {
            try
            {
                return Ok(BLL.CourseManager.Instance.GetUserCourses(User.Identity.Name, true));
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }
        
        [HttpGet("subscribedCourses")]
        [Authorize]
        public IActionResult GetSubscribedCourses()
        {
            try
            {
                return Ok(BLL.CourseManager.Instance.GetUserCourses(User.Identity.Name, false));
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpGet("subscribe/{courseId:int}")]
        [Authorize]
        public IActionResult Subscribe(int courseId)
        {
            try
            {
                var course = BLL.CourseManager.Instance.GetCourse(courseId, User.Identity.Name);
                if (course != null && course.Author.Username == User.Identity.Name)
                {
                    return Forbid("You cannot subscribe to your own course.");
                }
                BLL.CourseManager.Instance.Subscribe(User.Identity.Name, courseId);
                return Ok(new {Message = "Success"});
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }
        
        [HttpOptions("{courseId:int}")]
        [Authorize]
        public IActionResult SetMarkForCourse(long courseId)
        {
            if (Request.Query.ContainsKey("mark"))
            {

                var mark = Request.Query["mark"];
                int markI = mark.ToString() switch
                {
                    "1" => 1,
                    "0" => 0,
                    "-1" => -1,
                    _ => -100
                };
                if (markI == -100)
                {
                    return StatusCode(418, new {Message = "mark can be only 1,0 or -1."});
                }
                var res = BLL.CourseManager.Instance.SetMarkForCourse(User.Identity.Name, courseId, markI);
                if (res)
                    return Ok(new {Status = "Success"});
                else
                    return StatusCode(418, new {Message = "You must subscribe to course to mark."});
            }
            else
            {
                return StatusCode(418, new { Message="You must set a mark."});
            }
        }

        [HttpOptions("{courseId:int}/steps/{courseStepId:int}")]
        [Authorize]
        public IActionResult SetCourseStepState(long courseStepId)
        {
            try
            {
                BLL.CourseManager.Instance.SetCourseStepState(User.Identity.Name, courseStepId);
                return Ok(new {Status = "Success"});
            }
            catch (Exception e)
            {
                return StatusCode(500, new {Error = e.Message});
            }
        }

        [HttpPut("{courseId:int}/steps/{courseStepId:int}/addFile")]
        [Authorize]
        public IActionResult AttachFile(IFormFile uploadedFile, long courseStepId)
        {
            if (uploadedFile != null)
            {
                var path = "/Files/" + uploadedFile.FileName;
                using (var fileStream = new FileStream(_environment.WebRootPath + path, FileMode.Create))
                {
                    uploadedFile.CopyTo(fileStream);
                }
                BLL.CourseManager.Instance.AttachFile(uploadedFile.FileName, courseStepId);
                return Ok(new {Message = "File uploaded!"});
            }

            return new EmptyResult();
        }
    }
}