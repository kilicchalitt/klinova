using Klinova.Domain.Common;
using Klinova.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Klinova.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.Property(n => n.Recipient).HasMaxLength(FieldLengths.Email).IsRequired();
        b.Property(n => n.Subject).HasMaxLength(FieldLengths.ShortText * 2).IsRequired();
        b.Property(n => n.Body).HasMaxLength(FieldLengths.LongText).IsRequired();
        b.Property(n => n.LastError).HasMaxLength(500);
        b.HasIndex(n => new { n.Status, n.CreatedAtUtc });
        b.HasIndex(n => n.PatientId);
    }
}
