using Klinova.Domain.Common;
using Klinova.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Klinova.Infrastructure.Persistence.Configurations;

internal sealed class WorkScheduleConfiguration : IEntityTypeConfiguration<WorkSchedule>
{
    public void Configure(EntityTypeBuilder<WorkSchedule> b)
    {
        b.Property(s => s.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(s => s.UpdatedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasOne(s => s.Doctor).WithMany().HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(s => new { s.DoctorId, s.DayOfWeek });
    }
}

internal sealed class DoctorLeaveConfiguration : IEntityTypeConfiguration<DoctorLeave>
{
    public void Configure(EntityTypeBuilder<DoctorLeave> b)
    {
        b.Property(l => l.Reason).HasMaxLength(FieldLengths.ShortText);
        b.Property(l => l.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(l => l.UpdatedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasOne(l => l.Doctor).WithMany().HasForeignKey(l => l.DoctorId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(l => new { l.DoctorId, l.StartDate, l.EndDate });
    }
}

internal sealed class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> b)
    {
        b.Property(h => h.Name).HasMaxLength(FieldLengths.ShortText).IsRequired();
        b.Property(h => h.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(h => h.UpdatedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasIndex(h => h.Date).IsUnique();
    }
}
