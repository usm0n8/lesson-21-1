using System;
using Dapper;
using Domain;
using Infrastructure.ConnString;

namespace Infrastructure.Service;

public class CourseService
{
    Connection connection = new Connection();
    public void AddCourse(Courses students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Title))
        {
            System.Console.WriteLine("Enter tittle please");
            return;
        }

        var checkStudent = $@"select * from courses
                                where title = @title";

        var exists = conn.QueryFirstOrDefault(checkStudent, new { students.Title });
        if (exists != null)
        {
            System.Console.WriteLine("This student already exists");
            return;
        }

        var query = $@"insert into courses(Title, Description, DurationWeeks)
                        values(@Title, @Description, @DurationWeeks)";
        conn.Execute(query, students);
    }

    public void UpdateCourse(Courses students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.Title))
        {
            System.Console.WriteLine("Enter tittle please");
            return;
        }

        var checkStudent = $@"select * from courses
                            where title = @title";

        var exists = conn.QueryFirstOrDefault(checkStudent, new { fullname = students.Title });
        if (exists != null)
        {
            System.Console.WriteLine("This course already exists");
            return;
        }

        var query = "update courses set title = @title, Description = @Description, DurationWeeks = @DurationWeeks";
        conn.Execute(query, students);
    }

    public void DeleteCourse(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var checkStudent = "select * from courses where CourseId = @id";
        var exists = conn.QueryFirstOrDefault(checkStudent, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Course not found");
            return;
        }

        var query = "delete from Courses where CourseId = @id";
        conn.Execute(query, new { id });
    }

    public List<Courses> GetCourses()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from courses";
        return conn.Query<Courses>(query).ToList();
    }

    public Courses? GetCourseById(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from courses where CourseId = @id";
        return conn.QueryFirstOrDefault<Courses>(query, new { id });
    }

    public List<dynamic> GetStudentsPerCourse()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select c.Title,count(sg.StudentId) Students
                from Courses c
                left join Groups g on c.CourseId=g.CourseId
                left join StudentGroups sg on g.GroupId=sg.GroupId
                group by c.Title";
        return conn.Query(sql).ToList();
    }

    public dynamic? GetMostPopularCourse()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select c.Title,count(sg.StudentId) Students
                from Courses c
                join Groups g on c.CourseId=g.CourseId
                join StudentGroups sg on g.GroupId=sg.GroupId
                group by c.Title
                order by Students desc
                limit 1";
        return conn.QueryFirstOrDefault(sql);
    }

    public List<dynamic> GetLeastPopularCourses()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select c.Title,count(sg.StudentId) Students
                from Courses c
                left join Groups g on c.CourseId=g.CourseId
                left join StudentGroups sg on g.GroupId=sg.GroupId
                group by c.Title
                order by Students asc
                limit 3";
        return conn.Query(sql).ToList();
    }

    public List<dynamic> GetTopThreeCourses()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select c.Title,count(sg.StudentId) Students
                from Courses c
                join Groups g on c.CourseId=g.CourseId
                join StudentGroups sg on g.GroupId=sg.GroupId
                group by c.Title
                order by Students desc
                limit 3";
        return conn.Query(sql).ToList();
    }
}
