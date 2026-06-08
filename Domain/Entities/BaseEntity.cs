using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id {  get; set; }
        public Guid? Tenant { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime LastUpdated { get; set; }
        public bool IsDeleted { get; set; }

        //for optimistic concurrency control
        public byte[] RowVersion { get; set; }

    }
}
