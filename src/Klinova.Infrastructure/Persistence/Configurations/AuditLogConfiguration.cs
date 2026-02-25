using Klinova.Domain.Auditing;
using Klinova.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Klinova.Infrastructure.Persistence.Configurations;

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.Property(l => l.UserId).HasMaxLength(450);
        b.Property(l => l.UserName).HasMaxLength(FieldLengths.ShortText);
        b.Property(l => l.EntityName).HasMaxLength(FieldLengths.ShortText).IsRequired();
        b.Property(l => l.EntityId).HasMaxLength(FieldLengths.ShortText);
        b.HasIndex(l => l.TimestampUtc);
        b.HasIndex(l => new { l.EntityName, l.EntityId });
    }
}
