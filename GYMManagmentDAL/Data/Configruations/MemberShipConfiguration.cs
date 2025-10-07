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
   
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        void IEntityTypeConfiguration<MemberShip>.Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x => x.createdAt).HasColumnName("MemberShipDate").HasDefaultValueSql("GETDATE()");
            builder.Ignore(x => x.Id);

            builder.HasOne(x => x.Member).WithMany(x => x.MemberPlans).HasForeignKey(x => x.MemberId);
            builder.HasOne(x => x.Plan).WithMany(x => x.PlanMembers).HasForeignKey(x => x.PlanId);
            builder.HasKey(x => new { x.PlanId, x.MemberId });

        }
    }
}

