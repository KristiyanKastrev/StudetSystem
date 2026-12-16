using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StudetSystem.Models
{
    public class StudentCourses
    {
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }

        public Students Student { get; set; }

        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }

        public Course Course { get; set; }
    }
}
