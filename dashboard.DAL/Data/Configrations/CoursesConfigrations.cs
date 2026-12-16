using dashboard.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace dashboard.DAL.Data.Configrations
{
    internal class CoursesConfigrations : IEntityTypeConfiguration<Course>

    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(C => C.Id).UseIdentityColumn(10, 10);
        }
    }
}
