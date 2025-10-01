using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Configurations
{
    internal class CategoryConfig:IEntityTypeConfiguration<Category>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.Title).HasColumnType("Varchar").HasMaxLength(50);
            builder.Property(x => x.Description).HasColumnType("Varchar").HasMaxLength(100);
        }
    }
}
