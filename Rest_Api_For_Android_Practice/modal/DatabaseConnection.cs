using Microsoft.EntityFrameworkCore;

namespace Rest_Api_For_Android_Practice.modal
{
    public class DatabaseConnection : DbContext
    {
      
public DatabaseConnection(DbContextOptions options) : base(options)
        {   }

      public DbSet<user_table> user_table { get; set; }
    }
}
