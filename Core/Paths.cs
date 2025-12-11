namespace Core;

public class Paths
{
    public static readonly string SQLITE_DATABASE = Environment.GetEnvironmentVariable("SQLITE_DATABASE") ?? @"/Users/mathiashvid/6. Semester/Arkitektur principper i praksis/seData copy/medium/searchDBmedium.db";
    public static readonly string POSTGRES_DATABASE = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING") ?? "Server=127.0.0.1;Port=5434;User Id=mathiashvid;Password=1234;database=search";
}