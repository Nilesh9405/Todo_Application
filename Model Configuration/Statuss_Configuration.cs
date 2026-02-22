using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTodo_Application.Models;

namespace MyTodo_Application.Model_Configuration
{
    public class Statuss_Configuration : IEntityTypeConfiguration<Statuss>
    {
        public void Configure(EntityTypeBuilder<Statuss> builder)
        {
            builder.HasKey(x => x.SId);

            builder.Property(x => x.Name);
        }
    }
}
