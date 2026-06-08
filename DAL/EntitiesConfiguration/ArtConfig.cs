using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EntitiesConfiguration
{   
    public class ArtConfig : BaseEntityConfig<Art> //apllies the base entity config
    {
        public override void Configure(EntityTypeBuilder<Art> builder)
        {
            base.Configure(builder); // applies BaseEntity config

            builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Author).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Price).HasColumnType("decimal(18,2)");
            builder.Property(a => a.Description).HasMaxLength(1000);
            builder.Property(a => a.Style).HasMaxLength(100);
            builder.Property(a => a.Period).HasMaxLength(100);
        }
    }
}
