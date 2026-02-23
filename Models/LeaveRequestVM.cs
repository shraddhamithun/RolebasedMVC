namespace RoleBasedJwt3TierMVC.Models
{
    public class LeaveRequestVM
    {
        public int LeaveId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Remark { get; set; } // Manager remark
    }
}
