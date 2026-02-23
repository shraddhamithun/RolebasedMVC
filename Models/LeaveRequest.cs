using System;
using System.ComponentModel.DataAnnotations;

public class LeaveRequest
{
    public int LeaveId { get; set; }

    public string LeaveType { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string Reason { get; set; }

    public int UserId { get; set; }

    public string Status { get; set; }
}
