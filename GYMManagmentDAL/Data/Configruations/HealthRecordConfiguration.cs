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
    public class HealthRecordConfiguration: IEntityTypeConfiguration<HealthRecord>
    {
        void IEntityTypeConfiguration<HealthRecord>.Configure(EntityTypeBuilder<HealthRecord> builder)
        {
          builder.Ignore(x=>x.createdAt);
            builder.Ignore(x => x.updatedAt);

        }
    }
}

