using Npgsql;
namespace Domain.Data;
public class ApplicationDbcontext
{
     private readonly string connString="Host=Localhost;Port=5432;Database=finance;Username=portgres;Password=1234";
     public NpgsqlConnection   Connection() => new NpgsqlConnection(connString);
}