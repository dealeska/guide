using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using guide.DAL;
using guide.BLL.ModelsDTO;
using guide.DAL.entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace guide.BLL
{
    public class CourseManager
    {
        private static CourseManager _instance;
        private static Mutex _mutex = new Mutex();
        public static CourseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _mutex.WaitOne();
                    _instance = new CourseManager();
                    _mutex.ReleaseMutex();
                }

                return _instance;
            }
        }
        public IEnumerable<CourseDTO> GetCourses()
        {
            using var applicationContext = new ApplicationContext();
            var coursesUsers = (from mark in applicationContext.Marks
                where mark.IsAuthor
                join course in applicationContext.Courses on EF.Property<long>(mark, "CourseId") equals course.Id
                join user in applicationContext.Users on EF.Property<long>(mark, "UserId") equals user.Id 
                select new {Course = course, isAuthor = mark.IsAuthor, User = user, Value = mark.Value, DateCreation = EF.Property<DateTime>(course, "DateCreation")});
            var coursesDTO = new List<CourseDTO>();
            foreach (var cu in coursesUsers)
            {
                var course = new CourseDTO(cu.Course);
                course.Creator = new UserDTO(cu.User);
                course.DateCreation = cu.DateCreation;
                coursesDTO.Add(course);
            }
            return coursesDTO;
        }
        
        public IEnumerable<CourseDTO> GetCourses(string subject)
        {
            using var context = new ApplicationContext();
            var coursesUsers = (from mark in context.Marks
                where mark.IsAuthor
                join course in (from c in context.Courses where c.Subject == subject select c) 
                    on EF.Property<long>(mark, "CourseId") equals course.Id
                join user in context.Users 
                    on EF.Property<long>(mark, "UserId") equals user.Id
                select new {Course = course, isAuthor = mark.IsAuthor, User = user, Value = mark.Value, DateCreation = context.Entry(course).Property<DateTime>("DateCreation")});
            var coursesDTO = new List<CourseDTO>();
            foreach (var cu in coursesUsers)
            {
                var course = new CourseDTO(cu.Course);
                course.Creator = new UserDTO(cu.User);
                coursesDTO.Add(course);
            }
            return coursesDTO;
        }

        public CourseDTO GetCourse(long courseId, string username)
        {
            using var context = new ApplicationContext();
            var course = context.Courses.Find(courseId);
            var userMark = (from mark in context.Marks where mark.IsAuthor
                where EF.Property<long>(mark, "CourseId") == course.Id select mark).First();
            var dbCreator = context.Users.Find(context.Entry(userMark).Property<long?>("UserId").CurrentValue);
            var creator = new UserDTO(dbCreator);
            var courseDTO = new CourseDTO(course) {Creator = creator, DateCreation = context.Entry(course).Property<DateTime>("DateCreation").CurrentValue};
            var steps = (from step in context.CourseSteps
                where EF.Property<long>(step, "CourseId") == courseId
                select step).ToList();
            courseDTO.Steps = new List<CourseStepDTO>();
            var requester = (username != null) ? context.Users.Include(u => u.CompletedSteps).FirstOrDefault(u => u.Username == username) :null; 
            foreach (var step in steps)
            {
                var courseStep = new CourseStepDTO()
                {
                    NumberOfSteps = step.NumberOfSteps, Id = step.Id,
                    Description = step.Description, Header = step.Header, IsCompleted = false
                };
                if (requester != null)
                {
                    if (requester.CompletedSteps.Contains(step))
                        courseStep.IsCompleted = true;
                }
                courseDTO.Steps.Add(courseStep);
            }

            var reviews = (from review in context.Reviews
                where EF.Property<long>(review, "CourseId") == courseId
                select review).ToList();

            courseDTO.Reviews = new List<ReviewDTO>();
            foreach (var review in reviews)
            {
                var userId = context.Entry(review).Property<long?>("UserId").CurrentValue;
                var author = context.Users.Find(userId);
                var authorDTO = new UserDTO(author);
                courseDTO.Reviews.Add(new ReviewDTO(){Author = authorDTO, Course = null, Id = review.Id, 
                    Text = review.Text, DateCreation = context.Entry(review).Property<DateTime>("DateCreation").CurrentValue});
            }
            return courseDTO;
        }

        public CourseStepDTO GetCourseStep(long stepId, string username)
        {
            using var context = new ApplicationContext();
            var step = context.CourseSteps.Find(stepId);
            var stepDto =  new CourseStepDTO() { Description = step.Description, Header = step.Header, IsCompleted = false, NumberOfSteps = step.NumberOfSteps, Id = step.Id};
            var reviews = (from review in context.Reviews
                where EF.Property<long>(review, "CourseStepId") == stepId
                select review).ToList();
            stepDto.Reviews = new List<ReviewDTO>();
            
            var requester = (username != null) ? context.Users.Include(u => u.CompletedSteps).FirstOrDefault(u => u.Username == username) :null; 
            
            if (requester != null)
            {
                if (requester.CompletedSteps.Contains(step))
                    stepDto.IsCompleted = true;
            }
            
            foreach (var review in reviews)
            {
                var userId = context.Entry(review).Property<long?>("UserId").CurrentValue;
                var author = context.Users.Find(userId);
                var authorDTO = new UserDTO(author);
                stepDto.Reviews.Add(new ReviewDTO(){Author = authorDTO, Course = null, 
                    Id = review.Id, Text = review.Text, DateCreation = context.Entry(review).Property<DateTime>("DateCreation").CurrentValue});
            }
            return stepDto;
        }


        public CourseDTO CreateCourse(CourseDTO courseDto, string creatorUsername)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == creatorUsername);
            var course = new Course() {Description = courseDto.Description, Name = courseDto.Name, Rate = 0, 
                Subject = courseDto.Subject, SubjectArea = courseDto.SubjectArea, NumberOfSubscribers = 0};
            context.Courses.Add(course);
            var time = DateTime.Now;
            context.Entry(course).Property("DateCreation").CurrentValue = time;
            var mark = new Mark() {Course = course, User = user, IsAuthor = true};
            context.Marks.Add(mark);
            context.SaveChanges();
            courseDto.DateCreation = time;
            courseDto.Id = (context.Courses.Max(c => c.Id));
            return courseDto;
        }

        public void EditCourse(CourseDTO courseDto, long courseId)
        {
            using var context = new ApplicationContext();
            var course = context.Courses.Find(courseId);
            course.Name = courseDto.Name ?? course.Name;
            course.Description = courseDto.Description ?? course.Description;
            course.Subject = courseDto.Subject ?? course.Subject;
            course.SubjectArea = courseDto.SubjectArea ?? course.SubjectArea;
            context.SaveChanges();
        }

        public CourseStepDTO AddStep(CourseStepDTO csDto, long courseId)
        {
            using var context = new ApplicationContext();
            var courseStep = new CourseStep() {Header = csDto.Header, Description = csDto.Description, 
                NumberOfSteps = csDto.NumberOfSteps};
            context.CourseSteps.Add(courseStep);
            context.Entry(courseStep).Property("CourseId").CurrentValue = courseId;
            context.SaveChanges();
            csDto.Id = (context.CourseSteps.Max(c => c.Id));
            return csDto;
        }

        public void EditStep(CourseStepDTO csDto, long courseStepId)
        {
            using var context = new ApplicationContext();
            var cs = context.CourseSteps.Find(courseStepId);
            cs.Header = csDto.Header ?? cs.Header;
            cs.Description = csDto.Description ?? cs.Description;
            cs.NumberOfSteps = csDto.NumberOfSteps != 0? csDto.NumberOfSteps : cs.NumberOfSteps;
            context.SaveChanges();
        }

        public void RemoveStep(long courseStepId)
        {
            using var context = new ApplicationContext();
            var cs = new CourseStep() {Id = courseStepId};
            context.CourseSteps.Attach(cs);
            context.CourseSteps.Remove(cs);
            context.SaveChanges();
        }


        public void RemoveCourse(long courseId)
        {
            using var context = new ApplicationContext();
            var course = new Course() {Id = courseId};
            context.Courses.Attach(course);
            context.Courses.Remove(course);
            context.SaveChanges();
        }

        public void RemoveReview(long reviewId)
        {
            using var context = new ApplicationContext();
            var review = new Review() {Id = reviewId};
            context.Reviews.Attach(review);
            context.Reviews.Remove(review);
            context.SaveChanges();
        }
        
        public void AddReviewToCourse(ReviewDTO reviewData, long courseId)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == reviewData.Author.Username);
            var review = new Review()
            {
                Text = reviewData.Text,
                ForStep = false,
                CourseStep = null,
                User = user
            };
            context.Reviews.Add(review);
            context.Entry(review).Property("CourseId").CurrentValue = courseId;
            context.SaveChanges();
        }
        
        public void AddReviewToCourseStep(ReviewDTO reviewData, long courseId, long courseStepId)
        {
            using var context = new ApplicationContext();
            var review = new Review()
            {
                Text = reviewData.Text,
                ForStep = false,
                Course = null,
            };
            context.Reviews.Add(review);
            context.Entry(review).Property("CourseStepId").CurrentValue = courseStepId;
            var userId = context.Users.FirstOrDefault(u => u.Username == reviewData.Author.Username).Id;
            context.Entry(review).Property("UserId").CurrentValue = userId; 
            context.SaveChanges();
        }

        public IEnumerable<CourseDTO> GetUserCourses(string username, bool authored)
        {
            var userId = UserManager.Instance.GetUserId(username);
            using var context = new ApplicationContext();
            var courses = from mark in context.Marks
                where mark.IsAuthor == authored
                where EF.Property<long>(mark, "UserId") == userId
                join course in context.Courses on EF.Property<long>(mark, "CourseId") equals course.Id
                select course;
            var coursesDTO = new List<CourseDTO>();
            foreach (var course in courses)
            {
                var c = new CourseDTO(course);
                coursesDTO.Add(c);
            }
            return coursesDTO;
        }

        public void Subscribe(string username, long courseId)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == username);
            var course = context.Courses.Find(courseId);
            course.NumberOfSubscribers++;
            var mark = new Mark(){Course = course, User = user, IsAuthor = false};
            context.Marks.Add(mark);
            context.SaveChanges();
        }

        public void SetCourseStepState(string username, long courseStepId)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == username);
            var courseStep = context.CourseSteps.Find(courseStepId);
            user.CompletedSteps.Add(courseStep);
            courseStep.CompletedBy.Add(user);
            context.SaveChanges();
        }


        private string GetFileType(string filename)
        {
            var ext = Path.GetExtension(filename);
            switch (ext)
            {
                case ".jpeg":
                case ".jpg":
                case ".png":
                    return ".image";
                case ".mp4":
                    return ".video";
                case ".mp3":
                    return ".audio";
                case ".pdf":
                case ".epub":
                    return ".document";
                case ".fb2":
                    return ".book";
                default:
                    return ".binary";
            }
        }

        public void AttachFile(string filename, long courseStepId)
        {
            using var context = new ApplicationContext();
            var attachment = new Attachment() {Path = filename, Type = GetFileType(filename)};
            context.Attachments.Add(attachment);
            context.Entry(attachment).Property<long>("CourseStepId").CurrentValue = courseStepId;
            context.SaveChanges();
        }


        public bool SetMarkForCourse(string username, long courseId, int markI)
        {
            using var context = new ApplicationContext();
            var user = context.Users.FirstOrDefault(u => u.Username == username);
            var mark = context.Marks.Find(user.Id, courseId);
            var course = context.Courses.Find(courseId);
            if (mark == null)
            {
                return false;
            }

            switch (markI)
            {
                case 1:
                    if (mark.Value == false)
                        course.Rate += 2;
                    if (mark.Value == null)
                        course.Rate++;
                    mark.Value = true;
                    break;
                case 0:
                    if (mark.Value == false)
                        course.Rate++;
                    if (mark.Value == true)
                        course.Rate--;
                    mark.Value = null;
                    break;
                case -1:
                    if (mark.Value == true)
                        course.Rate -= 2;
                    if (mark.Value == null)
                        course.Rate--;
                    mark.Value = false;
                    break;
                default:
                    mark.Value = mark.Value;
                    break;
            }
            context.SaveChanges();
            return true;
        }
    }
}
