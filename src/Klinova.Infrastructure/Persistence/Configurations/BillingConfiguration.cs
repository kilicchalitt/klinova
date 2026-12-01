using Klinova.Domain.Billing;
using Klinova.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Klinova.Infrastructure.Persistence.Configurations;

internal sealed class MedicalServiceConfiguration : IEntityTypeConfiguration<MedicalService>
{
    public void Configure(EntityTypeBuilder<MedicalService> b)
    {
        b.Property(s => s.Code).HasMaxLength(FieldLengths.Code).IsRequired();
        b.Property(s => s.Name).HasMaxLength(FieldLengths.ShortText).IsRequired();
        b.Property(s => s.Category).HasMaxLength(FieldLengths.Name);
        b.Property(s => s.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(s => s.UpdatedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasIndex(s => s.Code).IsUnique();
    }
}

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.Property(p => p.Note).HasMaxLength(FieldLengths.ShortText * 2);
        b.Property(p => p.ReceivedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasIndex(p => p.VisitId).IsUnique();
        b.HasIndex(p => p.PaidAtUtc);
    }
}
