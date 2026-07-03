using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.EntityConfiguratios
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);

            // Los Ids en Notification los tienes como string, es buena práctica limitar su tamaño
            builder.Property(n => n.ReceiverId).HasMaxLength(450);
            builder.Property(n => n.TriggerUserId).HasMaxLength(450);
        }
    }
}
