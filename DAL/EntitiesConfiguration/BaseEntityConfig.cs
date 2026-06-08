using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EntitiesConfiguration
{
    public class BaseEntityConfig<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {

        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(e => e.Tenant).IsRequired(false);
            builder.Property(e => e.CreatedAt).IsRequired();
            builder.Property(e => e.LastUpdated).IsRequired();
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
            builder.Property(e => e.RowVersion).IsRowVersion();
        }
    }
}
