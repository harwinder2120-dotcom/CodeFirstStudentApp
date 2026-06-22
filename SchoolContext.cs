using System.Data.Entity;

public class SchoolContext : DbContext
{
    public SchoolContext() : base("SchoolDB")
    {
    }

    public DbSet<Student> Students { get; set; }
}
