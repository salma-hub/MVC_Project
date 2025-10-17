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
    public class TrainerConfiguration : GYMUserConfigruation<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        void IEntityTypeConfiguration<Trainer>.Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.createdAt).HasColumnName("HireDate").HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
