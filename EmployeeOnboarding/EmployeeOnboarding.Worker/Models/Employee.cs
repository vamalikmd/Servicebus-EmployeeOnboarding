using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeOnboarding.Worker.Models
{
    public class Employee
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
