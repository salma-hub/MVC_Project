using GYMManagmentDAL.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Configruations
{
    public class GYMUserConfigruation<T>: IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
           builder.Property(x=>x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.OwnsOne(x => x.Address, address => {
                address.Property(x => x.BuildingNo).HasColumnName("BuildingNo");
                address.Property(x=>x.City).HasColumnName("City")
                .HasColumnType("varchar").HasMaxLength(50);

                address.Property(x => x.Street).HasColumnName("Street")
    .HasColumnType("varchar").HasMaxLength(100);

            });
            builder.HasIndex(x => x.Email).IsUnique();
       
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("GymUser_EmailCheck", "Email like '_%@_%._%'");
                x.HasCheckConstraint( "GymUser_PhoneCheck", "(Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%') AND Phone NOT LIKE '%[^0-9]%'");

            });
        }
    }
}
