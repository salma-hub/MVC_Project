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
    public class SessionConfiguration: IEntityTypeConfiguration<Session>
        {
            void IEntityTypeConfiguration<Session>.Configure(EntityTypeBuilder<Session> builder)
            {
              

                builder.HasOne(x => x.Trainer).WithMany(x => x.Sessions).HasForeignKey(x => x.TrainerId);
            builder.HasOne(x => x.Category).WithMany(x => x.Sessions).HasForeignKey(x => x.CategoryId);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Session_CapcityCheck", "capCapacity  between  and 25");
                x.HasCheckConstraint("Session_EndDate", "EndDate>StartDate");

            });

        }
        }
    }

