using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TestApp.DBContex;

public partial class ClinicContext : DbContext
{
    public ClinicContext()
    {
    }

    public ClinicContext(DbContextOptions<ClinicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAuditLog> TblAuditLogs { get; set; }

    public virtual DbSet<TblCategory> TblCategories { get; set; }

    public virtual DbSet<TblDoctor> TblDoctors { get; set; }

    public virtual DbSet<TblDosage> TblDosages { get; set; }

    public virtual DbSet<TblFrequency> TblFrequencies { get; set; }

    public virtual DbSet<TblInvoice> TblInvoices { get; set; }

    public virtual DbSet<TblMedicalRecord> TblMedicalRecords { get; set; }

    public virtual DbSet<TblMedicine> TblMedicines { get; set; }

    public virtual DbSet<TblMedicineType> TblMedicineTypes { get; set; }

    public virtual DbSet<TblPatient> TblPatients { get; set; }

    public virtual DbSet<TblPaymentMode> TblPaymentModes { get; set; }

    public virtual DbSet<TblPaymentStatus> TblPaymentStatuses { get; set; }

    public virtual DbSet<TblPrescription> TblPrescriptions { get; set; }

    public virtual DbSet<TblPrescriptionDetail> TblPrescriptionDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-29VA7EP\\MSSQLSERVER25;Initial Catalog=Clinic;Persist Security Info=True;User ID=sa;Password=Sql123;Encrypt=False;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__tblAudit__5E54864871E97BC4");

            entity.ToTable("tblAuditLog");

            entity.Property(e => e.ActionName).HasMaxLength(100);
            entity.Property(e => e.ChangedBy).HasMaxLength(100);
            entity.Property(e => e.ChangedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(50)
                .HasColumnName("IPAddress");
            entity.Property(e => e.OperationType).HasMaxLength(20);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TableName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("tblCategory");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblDoctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId).HasName("PK__tblDocto__2DC00EBFAF4BA707");

            entity.ToTable("tblDoctor");

            entity.HasIndex(e => e.Email, "UQ__tblDocto__A9D10534B837375E").IsUnique();

            entity.Property(e => e.Contact)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Qualification).HasMaxLength(100);
            entity.Property(e => e.Specialization).HasMaxLength(100);
        });

        modelBuilder.Entity<TblDosage>(entity =>
        {
            entity.HasKey(e => e.DosageId).HasName("PK__tblDosag__FD7BEA82BC45CAFF");

            entity.ToTable("tblDosage");

            entity.Property(e => e.DosageText).HasMaxLength(50);
        });

        modelBuilder.Entity<TblFrequency>(entity =>
        {
            entity.HasKey(e => e.FrequencyId).HasName("PK__tblFrequ__59247498D4D53ABB");

            entity.ToTable("tblFrequency");

            entity.Property(e => e.FrequencyText).HasMaxLength(50);
        });

        modelBuilder.Entity<TblInvoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__tblInvoi__D796AAB51B79BA01");

            entity.ToTable("tblInvoice");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Patient).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK__tblInvoic__Patie__5535A963");

            entity.HasOne(d => d.PaymentModeNavigation).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.PaymentMode)
                .HasConstraintName("FK_tblInvoice_tblPaymentMode");

            entity.HasOne(d => d.PaymentStatusNavigation).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.PaymentStatus)
                .HasConstraintName("FK_tblInvoice_tblPaymentStatus");
        });

        modelBuilder.Entity<TblMedicalRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__tblMedic__FBDF78E95BEEA812");

            entity.ToTable("tblMedicalRecord");

            entity.HasOne(d => d.Doctor).WithMany(p => p.TblMedicalRecords)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__tblMedica__Docto__5165187F");

            entity.HasOne(d => d.Patient).WithMany(p => p.TblMedicalRecords)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK__tblMedica__Patie__5070F446");
        });

        modelBuilder.Entity<TblMedicine>(entity =>
        {
            entity.HasKey(e => e.MedicineId).HasName("PK__tblMedic__4F212890243C0083");

            entity.ToTable("tblMedicine");

            entity.Property(e => e.Content).HasMaxLength(100);
            entity.Property(e => e.MedicineName).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(200);
            entity.Property(e => e.Strength).HasMaxLength(50);

            entity.HasOne(d => d.CategoryNavigation).WithMany(p => p.TblMedicines)
                .HasForeignKey(d => d.Category)
                .HasConstraintName("FK_tblMedicine_tblCategory");

            entity.HasOne(d => d.MedicineTypeNavigation).WithMany(p => p.TblMedicines)
                .HasForeignKey(d => d.MedicineType)
                .HasConstraintName("FK_tblMedicine_tblType");
        });

        modelBuilder.Entity<TblMedicineType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK_tblType");

            entity.ToTable("tblMedicineType");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPatient>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK__tblPatie__970EC36681DE798A");

            entity.ToTable("tblPatient");

            entity.HasIndex(e => e.Email, "UQ__tblPatie__A9D1053419EEC45E").IsUnique();

            entity.Property(e => e.Contact)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<TblPaymentMode>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.ToTable("tblPaymentMode");

            entity.Property(e => e.Mode).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPaymentStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId);

            entity.ToTable("tblPaymentStatus");

            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPrescription>(entity =>
        {
            entity.HasKey(e => e.PrescriptionId).HasName("PK__tblPresc__40130832582B4F64");

            entity.ToTable("tblPrescription");

            entity.HasIndex(e => e.PatientId, "IX_tblPrescription_PatientId");

            entity.HasOne(d => d.Doctor).WithMany(p => p.TblPrescriptions)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__tblPrescr__Docto__4D94879B");

            entity.HasOne(d => d.Patient).WithMany(p => p.TblPrescriptions).HasForeignKey(d => d.PatientId);
        });

        modelBuilder.Entity<TblPrescriptionDetail>(entity =>
        {
            entity.HasKey(e => e.PrescriptionDetailId).HasName("PK__tblPresc__6DB766EA60CD21BE");

            entity.ToTable("tblPrescriptionDetails");

            entity.Property(e => e.Duration).HasMaxLength(50);
            entity.Property(e => e.Instructions).HasMaxLength(200);

            entity.HasOne(d => d.DosageNavigation).WithMany(p => p.TblPrescriptionDetails)
                .HasForeignKey(d => d.Dosage)
                .HasConstraintName("FK_tblPrescriptionDetails_tblDosage");

            entity.HasOne(d => d.FrequencyNavigation).WithMany(p => p.TblPrescriptionDetails)
                .HasForeignKey(d => d.Frequency)
                .HasConstraintName("FK_tblPrescriptionDetails_tblFrequency");

            entity.HasOne(d => d.Medicine).WithMany(p => p.TblPrescriptionDetails)
                .HasForeignKey(d => d.MedicineId)
                .HasConstraintName("FK__tblPrescr__Medic__5AEE82B9");

            entity.HasOne(d => d.Prescription).WithMany(p => p.TblPrescriptionDetails)
                .HasForeignKey(d => d.PrescriptionId)
                .HasConstraintName("FK__tblPrescr__Presc__59FA5E80");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
