using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EntitiesConfiguration
{
    public class UserConfig : BaseEntityConfig<User>
    {
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            base.Configure(builder);
            builder.Property(u => u.UserName).IsRequired().HasMaxLength(100);
            builder.Property(u => u.UserEmail).IsRequired().HasMaxLength(255);
            builder.HasIndex(u => u.UserEmail).IsUnique();
            builder.Property(u => u.Password).IsRequired().HasMaxLength(255);

        }
    }
}
