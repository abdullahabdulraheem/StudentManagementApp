using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementApp.Data.Entities
{
    public class Student
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FullName { get; set; } = default!;
        public string Class {get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime DateOfBirth { get; set; } = default!;

    }
}