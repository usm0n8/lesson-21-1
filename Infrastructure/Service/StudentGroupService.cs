using System;
using Dapper;
using Domain;
using Infrastructure.ConnString;

namespace Infrastructure.Service;

public class StudentGroupService
{
    Connection connection = new Connection();
    public void AddStudentGroup(StudentGroups students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Status))
        {
            System.Console.WriteLine("Enter group status please");
            return;
        }

        var query = $@"insert into StudentGroups(StudentId, GroupId, Status)
                        values(@StudentId, @GroupId, @Status)";
        conn.Execute(query, students);
    }

    public void UpdateStudentGroup(StudentGroups students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Status))
        {
            System.Console.WriteLine("Enter group status please");
            return;
        }

        var query = "update StudentGroups set StudentId = @StudentId, GroupId = @GroupId, Status = @Status";
        conn.Execute(query, students);
    }

    public void DeleteStudentGroup(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var checkStudent = "select * from StudentGroups where StudentGroupsId = @id";
        var exists = conn.QueryFirstOrDefault(checkStudent, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Group not found");
            return;
        }

        var query = "delete from StudentGroups where StudentGroupsId = @id";
        conn.Execute(query, new { id });
    }

    public List<StudentGroups> GetStudentGroups()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from StudentGroups";
        return conn.Query<StudentGroups>(query).ToList();
    }

    public StudentGroups? GetStudentGroupById(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from StudentGroups where GroupId = @id";
        return conn.QueryFirstOrDefault<StudentGroups>(query, new { id });
    }
}
