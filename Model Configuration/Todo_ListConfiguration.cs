using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyTodo_Application.Models;

namespace MyTodo_Application.Model_Configuration
{
    public class Todo_ListConfiguration : IEntityTypeConfiguration<Todo_List>
    {
        public void Configure(EntityTypeBuilder<Todo_List> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title);

            builder.Property(x => x.Description).HasMaxLength(100);

            builder.Property(x => x.CreatedDate);
        }
    }
}
