using System;
using Dapper;
using Domain;
using Infrastructure.ConnString;
using Microsoft.VisualBasic;

namespace Infrastructure.Service;

public class StudentService
{
    Connection connection = new Connection();
    public void AddStudent(Students students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.FullName))
        {
            System.Console.WriteLine("Enter full name please");
            return;
        }
        else if (string.IsNullOrWhiteSpace(students.Phone))
        {
            System.Console.WriteLine("Enter your phone number");
            return;
        }
        else if (string.IsNullOrWhiteSpace(students.Email))
        {
            System.Console.WriteLine("Enter your phone number");
            return;
        }

        var checkStudent = $@"select * from students
                                where Email = @email
                                and FullName = @fullName";
        var exists = conn.QueryFirstOrDefault(checkStudent, new { students.Email, students.FullName });
        if (exists != null)
        {
            System.Console.WriteLine("This student already exists");
            return;
        }

        var query = $@"insert into students(StudentId, FullName, Email, Phone, EnrollmentDate)
                        values(@StudentId, @FullName, @Email, @Phone, @EnrollmentDate)";
        conn.Execute(query, students);
    }

    public void UpdateStudent(Students students)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        if (string.IsNullOrWhiteSpace(students.FullName))
        {
            System.Console.WriteLine("Enter full name please");
            return;
        }
        else if (string.IsNullOrWhiteSpace(students.Phone))
        {
            System.Console.WriteLine("Enter your phone number");
            return;
        }
        else if (string.IsNullOrWhiteSpace(students.Email))
        {
            System.Console.WriteLine("Enter your phone number");
            return;
        }

        var checkStudent = $@"select * from students
                            where FullName = @fullname
                            and Email = @email";
        var exists = conn.QueryFirstOrDefault(checkStudent, new {fullname = students.FullName, email = students.Email});
        if(exists != null)
        {
            System.Console.WriteLine("This students already exists");
            return;
        }

        var query = "update students set Fullname = @name, email = @email, phone = @phone, EnrollmentDate = @date";
        conn.Execute(query, students);
    }

    public void DeleteStudent(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var checkStudent = "select * from students where StudentId = @id";
        var exists = conn.QueryFirstOrDefault(checkStudent, new {id});
        if(exists == null)
        {
            System.Console.WriteLine("Student not found");
            return;
        }

        var query = "delete from students where StudentId = @id";
        conn.Execute(query, new {id});
    }

    public List<Students> GetStudents()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from students";
        return conn.Query<Students>(query).ToList();
    }

    public Students? GetStudentById(int id)
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select * from students where StudentId = @id";
        return conn.QueryFirstOrDefault<Students>(query, new {id}); 
    }

    public List<dynamic> GetStudentsWithGroups()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = $@"select s.Fullname, g.GroupName
                        from students s
                        join Studentgroups sg on sg.StudentId = s.StudentId  
                        join Groups g on sg.GroupId = g.GroupId";
        return conn.Query(query).ToList();
    }

    public List<Students> GetStudentsWithoutGroups()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = $@"select * from students
                        where studentid not in(
                            select studentid
                            from StudentGroups
                        )";
        return conn.Query<Students>(query).ToList();
    }

    public List<dynamic> GetDroppedOutStudents()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select s.FullName,g.GroupName
                from Students s
                join StudentGroups sg on s.StudentId=sg.StudentId
                join Groups g on g.GroupId=sg.GroupId
                where sg.Status='Отчислен'";
        return conn.Query(sql).ToList();
    }

    public List<dynamic> GetGraduatedStudents()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        string sql = @"select s.FullName,g.GroupName
                from Students s
                join StudentGroups sg on s.StudentId = sg.StudentId
                join Groups g on g.GroupId = sg.GroupId
                where sg.Status = 'Завершил'";
        return conn.Query(sql).ToList();
    }
}
