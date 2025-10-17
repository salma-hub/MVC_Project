using GYMManagmentDAL.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Configruations
{
    public class MemberConfiguration : GYMUserConfigruation<Member>, IEntityTypeConfiguration<Member>
    {
        void IEntityTypeConfiguration<Member>.Configure(EntityTypeBuilder<Member> builder)
        {
       builder.Property(x=>x.createdAt).HasColumnName("JoinDate").HasDefaultValueSql("GETDATE()");
            builder.HasOne(x => x.HealthRecord).WithOne().HasForeignKey<HealthRecord>(x => x.Id);
            base.Configure(builder);
        }

    }
}
