using Data_Hospital_Manager.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital_Manager.Configurations
{
    internal class UserConfiguration :IEntityTypeConfiguration<User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(30);
            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);
            //builder.HasData(
            //    new User
            //    {
            //        Id = 1,
            //        Username = "admin",
            //        Password = "admin123",
            //        Role = "Admin"
            //    },
            //    new User
            //    {
            //        Id = 2,
            //        Username = "doctor",
            //        Password = "doctor123",
            //        Role = "Doctor"
            //    },
            //    new User
            //    {
            //        Id = 3,
            //        Username = "patient",
            //        Password = "patient123",
            //        Role = "Patient"
            //    });
        }
    }
}
