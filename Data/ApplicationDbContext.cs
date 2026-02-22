using Microsoft.EntityFrameworkCore;
using MyTodo_Application.Models;
using MyTodo_Application.ViewModel;

namespace MyTodo_Application.Data
{
    public class ApplicationDbContext : DbContext
    {
        public  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
        }
       public  DbSet<Todo_List> todo_Lists { get; set; }
     

      public DbSet<Statuss> Statuss { get; set; }

    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }


    }
}
