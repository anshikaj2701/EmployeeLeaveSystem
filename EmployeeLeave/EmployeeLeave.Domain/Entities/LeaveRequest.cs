using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLeave.Domain.Entities
{
    internal class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
