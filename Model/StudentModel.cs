using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementApp.Model
{
    public record StudentModel
    {
        [Required]
        public string FullName { get; set; } = default!;
        public string Class {get; set; } = default!;
        [Required]
        public string Email { get; set; } = default!;
        public DateTime DateOfBirth { get; set; } = default!;
    }
   
    public record GetStudentModel(string Id, string FullName, string Class, string Email, DateTime DateOfBirth);
}