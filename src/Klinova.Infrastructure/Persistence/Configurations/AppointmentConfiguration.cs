using Klinova.Domain.Appointments;
using Klinova.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Klinova.Infrastructure.Persistence.Configurations;

internal sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> b)
    {
        b.Property(a => a.ConfirmationCode).HasMaxLength(8).IsUnicode(false).IsRequired();
        b.Property(a => a.PatientNote).HasMaxLength(Appointment.NoteMaxLength);
        b.Property(a => a.CancellationReason).HasMaxLength(FieldLengths.ShortText * 2);
        b.Property(a => a.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(a => a.UpdatedBy).HasMaxLength(FieldLengths.ShortText);

        b.HasOne(a => a.Patient).WithMany().HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(a => a.Doctor).WithMany().HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(a => a.Polyclinic).WithMany().HasForeignKey(a => a.PolyclinicId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Domain.Visits.Visit>().WithMany().HasForeignKey(a => a.VisitId).OnDelete(DeleteBehavior.Restrict);

        // A physician's slot can be held by only one appointment unless it was cancelled.
        // The filter is plain SQL understood by both SQLite and SQL Server.
        b.HasIndex(a => new { a.DoctorId, a.Date, a.StartTime })
            .IsUnique()
            .HasFilter($"[Status] <> {(int)AppointmentStatus.Cancelled}")
            .HasDatabaseName("IX_Appointments_ActiveSlot");

        b.HasIndex(a => new { a.PatientId, a.Status });
        b.HasIndex(a => new { a.Date, a.Status });
        b.HasIndex(a => a.ConfirmationCode);
        b.HasIndex(a => a.VisitId).IsUnique();
    }
}

internal sealed class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
{
    public void Configure(EntityTypeBuilder<WaitlistEntry> b)
    {
        b.Property(w => w.CreatedBy).HasMaxLength(FieldLengths.ShortText);
        b.Property(w => w.UpdatedBy).HasMaxLength(FieldLengths.ShortText);
        b.HasOne(w => w.Patient).WithMany().HasForeignKey(w => w.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(w => w.Polyclinic).WithMany().HasForeignKey(w => w.PolyclinicId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(w => w.Doctor).WithMany().HasForeignKey(w => w.DoctorId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(w => new { w.PolyclinicId, w.Status });
        b.HasIndex(w => new { w.PatientId, w.Status });
    }
}
