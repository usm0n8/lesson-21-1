using System;
using System.Text.RegularExpressions;
using Dapper;
using Infrastructure.ConnString;

namespace Infrastructure.Service;

public class GroupService
{
    Connection connection = new Connection();
    public void AddGroups(Group students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Name))
        {
            System.Console.WriteLine("Enter group name please");
            return;
        }

        var query = $@"insert into groups(GroupName, CourseId, MentorId, StartDate, EndDate)
                        values(@GroupName, @CourseId, @MentorId, @StartDate, @EndDate)";
        conn.Execute(query, students);
    }

    public void UpdateGroup(Group students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Name))
        {
            System.Console.WriteLine("Enter group name please");
            return;
        }

        var query = "update groups set GroupName = @GroupName, CourseId = @CourseId, MentorId = @MentorId, StartDate = @StartDate, EndDate = @EndDate";
        conn.Execute(query, students);
    }

    public void DeleteGroup(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var checkStudent = "select * from groups where GroupId = @id";
        var exists = conn.QueryFirstOrDefault(checkStudent, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Group not found");
            return;
        }

        var query = "delete from groups where GroupId = @id";
        conn.Execute(query, new { id });
    }

    public List<Group> GetGroups()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from Groups";
        return conn.Query<Group>(query).ToList();
    }

    public Group? GetGroupById(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from groups where GroupId = @id";
        return conn.QueryFirstOrDefault<Group>(query, new { id });
    }

    public List<dynamic> GetStudentsPerGroup()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select g.GroupName,count(sg.StudentId) Students
                    from Groups g
                    left join StudentGroups sg
                    on g.GroupId=sg.GroupId
                    group by g.GroupName
                    order by g.GroupName";
        return conn.Query(sql).ToList();
    }

    public List<dynamic> GetEmptyGroups()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select g.GroupName
                from Groups g
                left join StudentGroups sg
                on g.GroupId=sg.GroupId
                where sg.StudentId is null";
        return conn.Query(sql).ToList();
    }
}
