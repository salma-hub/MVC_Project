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
    public class BookingConfiguration:IEntityTypeConfiguration<Booking>
    {
        void IEntityTypeConfiguration<Booking>.Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(x => x.createdAt).HasColumnName("BookingDate").HasDefaultValueSql("GETDATE()");
            builder.Ignore(x=>x.Id);

            builder.HasOne(x=>x.Session).WithMany(x=>x.SessionMembers).HasForeignKey(x=>x.SessionId);
            builder.HasOne(x => x.Member).WithMany(x => x.MemberSessions).HasForeignKey(x => x.MemberId);
            builder.HasKey(x=>new {x.SessionId,x.MemberId });

        }
    }
}

