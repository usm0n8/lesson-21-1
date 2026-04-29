using System;
using Dapper;
using Infrastructure.ConnString;

namespace Infrastructure.Service;

public class StatisticsService
{
    Connection connection = new Connection();
    public int GetTotalStudentsCount()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select count(*) from Students";
        return conn.ExecuteScalar<int>(query);
    }

    public int GetTotalGroupsCount()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select count(*) from Groups";
        return conn.ExecuteScalar<int>(query);
    }

    public int GetTotalCoursesCount()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select count(*) from courses";
        return conn.ExecuteScalar<int>(query);
    }

    public int GetTotalMentorsCount()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select count(*) from mentors";
        return conn.ExecuteScalar<int>(query);
    }

    public List<DateTime> GetAllStartDates()
    {
        using var conn = connection.GetNpgsqlConn();
        conn.Open();

        var query = "select startDate from Groups";
        return conn.Query<DateTime>(query, conn).ToList();
    }
}
