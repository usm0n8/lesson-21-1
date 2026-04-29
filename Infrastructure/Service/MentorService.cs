using System;
using Dapper;
using Domain;
using Infrastructure.ConnString;

namespace Infrastructure.Service;

public class MentorService
{
    Connection connection = new Connection();
    public void AddMentor(Mentors students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.FullName))
        {
            System.Console.WriteLine("Enter full name please");
            return;
        }

        var query = $@"insert into mentors(FullName, Email, Phone, Specialization)
                        values(@FullName, @Email, @Phone, @Specialization)";
        conn.Execute(query, students);
    }

    public void UpdateMentors(Mentors students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.FullName))
        {
            System.Console.WriteLine("Enter full name please");
            return;
        }

        var query = "update mentors set FullName = @FullName, Email = @Email, Phone = @Phone, Specialization = @Specialization";
        conn.Execute(query, students);
    }

    public void DeleteMentor(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var checkStudent = "select * from mentors where CourseId = @id";
        var exists = conn.QueryFirstOrDefault(checkStudent, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Mentor not found");
            return;
        }

        var query = "delete from mentors where MentorId = @id";
        conn.Execute(query, new { id });
    }

    public List<Mentors> GetMentors()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from Mentors";
        return conn.Query<Mentors>(query).ToList();
    }

    public Courses? GetMentorById(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from mentors where MentorId = @id";
        return conn.QueryFirstOrDefault<Courses>(query, new { id });
    }

    public dynamic? GetMentorWithMostStudents()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select m.FullName,count(sg.StudentId) Students
                from Mentors m
                join Groups g on m.MentorId=g.MentorId
                join StudentGroups sg on g.GroupId=sg.GroupId
                group by m.FullName
                order by Students desc
                limit 1";
        return conn.QueryFirstOrDefault(sql);
    }

    public List<dynamic> GetMentorsWithMultipleCourses()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select m.FullName,count(distinct g.CourseId) Courses
                from Mentors m
                join Groups g on m.MentorId=g.MentorId
                group by m.FullName
                having count(distinct g.CourseId) > 1";
        return conn.Query(sql).ToList();
    }
}
