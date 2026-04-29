using System;

namespace Domain;

public class StudentGroups
{
    public int StudentGroupId { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string? Status { get; set; }
}
