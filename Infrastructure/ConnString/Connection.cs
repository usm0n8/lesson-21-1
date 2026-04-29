using System;
using Npgsql;

namespace Infrastructure.ConnString;

public class Connection
{
    public string connString = "Server=localhost;Database=lesson-21;User Id=postgres;password=mansur211";

    public NpgsqlConnection GetNpgsqlConn()
    {
        return new NpgsqlConnection(connString);
    }
}
