using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Uchebka.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Academic> Academics { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Departmenthead> Departmentheads { get; set; }

    public virtual DbSet<Discipline> Disciplines { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Engineer> Engineers { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Student1> Students1 { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PractikaOrDeath;Username=postgres;Password=Bill0405h/");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Academic>(entity =>
        {
            entity.HasKey(e => e.Fullname).HasName("academics_pkey");

            entity.ToTable("academics");

            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("fullname");
            entity.Property(e => e.Dateofbirthday).HasColumnName("dateofbirthday");
            entity.Property(e => e.Specialization)
                .HasMaxLength(50)
                .HasColumnName("specialization");
            entity.Property(e => e.Yearofrankassignment).HasColumnName("yearofrankassignment");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("countries_pkey");

            entity.ToTable("countries");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Area).HasColumnName("area");
            entity.Property(e => e.Capital)
                .HasMaxLength(100)
                .HasColumnName("capital");
            entity.Property(e => e.Continent)
                .HasMaxLength(50)
                .HasColumnName("continent");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Population).HasColumnName("population");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("department_pkey");

            entity.ToTable("department");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.Faculty)
                .HasMaxLength(10)
                .HasColumnName("faculty");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");

            entity.HasOne(d => d.FacultyNavigation).WithMany(p => p.Departments)
                .HasForeignKey(d => d.Faculty)
                .HasConstraintName("department_faculty_fkey");
        });

        modelBuilder.Entity<Departmenthead>(entity =>
        {
            entity.HasKey(e => e.TabNumber).HasName("departmenthead_pkey");

            entity.ToTable("departmenthead");

            entity.Property(e => e.TabNumber)
                .ValueGeneratedNever()
                .HasColumnName("tab_number");
            entity.Property(e => e.Experience).HasColumnName("experience");

            entity.HasOne(d => d.TabNumberNavigation).WithOne(p => p.Departmenthead)
                .HasForeignKey<Departmenthead>(d => d.TabNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("departmenthead_tab_number_fkey");
        });

        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("discipline_pkey");

            entity.ToTable("discipline");

            entity.Property(e => e.Code)
                .ValueGeneratedNever()
                .HasColumnName("code");
            entity.Property(e => e.Executor)
                .HasMaxLength(10)
                .HasColumnName("executor");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.ExecutorNavigation).WithMany(p => p.Disciplines)
                .HasForeignKey(d => d.Executor)
                .HasConstraintName("discipline_executor_fkey");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.TabNumber).HasName("employee_pkey");

            entity.ToTable("employee");

            entity.Property(e => e.TabNumber)
                .ValueGeneratedNever()
                .HasColumnName("tab_number");
            entity.Property(e => e.Chief).HasColumnName("chief");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .HasColumnName("position");
            entity.Property(e => e.Salary)
                .HasPrecision(10, 2)
                .HasColumnName("salary");

            entity.HasOne(d => d.ChiefNavigation).WithMany(p => p.InverseChiefNavigation)
                .HasForeignKey(d => d.Chief)
                .HasConstraintName("employee_chief_fkey");

            entity.HasOne(d => d.CodeNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.Code)
                .HasConstraintName("employee_code_fkey");
        });

        modelBuilder.Entity<Engineer>(entity =>
        {
            entity.HasKey(e => e.TabNumber).HasName("engineer_pkey");

            entity.ToTable("engineer");

            entity.Property(e => e.TabNumber)
                .ValueGeneratedNever()
                .HasColumnName("tab_number");
            entity.Property(e => e.Specialty)
                .HasMaxLength(50)
                .HasColumnName("specialty");

            entity.HasOne(d => d.TabNumberNavigation).WithOne(p => p.Engineer)
                .HasForeignKey<Engineer>(d => d.TabNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("engineer_tab_number_fkey");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => new { e.Date, e.DisciplineCode, e.RegNumber }).HasName("exam_pkey");

            entity.ToTable("exam");

            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.DisciplineCode).HasColumnName("discipline_code");
            entity.Property(e => e.RegNumber).HasColumnName("reg_number");
            entity.Property(e => e.Classroom)
                .HasMaxLength(20)
                .HasColumnName("classroom");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.TabNumber).HasColumnName("tab_number");

            entity.HasOne(d => d.DisciplineCodeNavigation).WithMany(p => p.Exams)
                .HasForeignKey(d => d.DisciplineCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exam_discipline_code_fkey");

            entity.HasOne(d => d.RegNumberNavigation).WithMany(p => p.Exams)
                .HasForeignKey(d => d.RegNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exam_reg_number_fkey");

            entity.HasOne(d => d.TabNumberNavigation).WithMany(p => p.Exams)
                .HasForeignKey(d => d.TabNumber)
                .HasConstraintName("exam_tab_number_fkey");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Abbreviation).HasName("faculty_pkey");

            entity.ToTable("faculty");

            entity.Property(e => e.Abbreviation)
                .HasMaxLength(10)
                .HasColumnName("abbreviation");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("specialty_pkey");

            entity.ToTable("specialty");

            entity.Property(e => e.Number)
                .HasMaxLength(20)
                .HasColumnName("number");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.Direction)
                .HasMaxLength(100)
                .HasColumnName("direction");

            entity.HasOne(d => d.CodeNavigation).WithMany(p => p.Specialties)
                .HasForeignKey(d => d.Code)
                .HasConstraintName("specialty_code_fkey");

            entity.HasMany(d => d.DisciplineCodes).WithMany(p => p.SpecialtyNumbers)
                .UsingEntity<Dictionary<string, object>>(
                    "Request",
                    r => r.HasOne<Discipline>().WithMany()
                        .HasForeignKey("DisciplineCode")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("request_discipline_code_fkey"),
                    l => l.HasOne<Specialty>().WithMany()
                        .HasForeignKey("SpecialtyNumber")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("request_specialty_number_fkey"),
                    j =>
                    {
                        j.HasKey("SpecialtyNumber", "DisciplineCode").HasName("request_pkey");
                        j.ToTable("request");
                        j.IndexerProperty<string>("SpecialtyNumber")
                            .HasMaxLength(20)
                            .HasColumnName("specialty_number");
                        j.IndexerProperty<int>("DisciplineCode").HasColumnName("discipline_code");
                    });
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("students_pkey");

            entity.ToTable("students");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Points)
                .HasPrecision(5, 2)
                .HasColumnName("points");
            entity.Property(e => e.School)
                .HasMaxLength(50)
                .HasColumnName("school");
            entity.Property(e => e.Subject)
                .HasMaxLength(50)
                .HasColumnName("subject");
        });

        modelBuilder.Entity<Student1>(entity =>
        {
            entity.HasKey(e => e.RegNumber).HasName("student_pkey");

            entity.ToTable("student");

            entity.Property(e => e.RegNumber)
                .ValueGeneratedNever()
                .HasColumnName("reg_number");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.SpecialtyNumber)
                .HasMaxLength(20)
                .HasColumnName("specialty_number");

            entity.HasOne(d => d.SpecialtyNumberNavigation).WithMany(p => p.Student1s)
                .HasForeignKey(d => d.SpecialtyNumber)
                .HasConstraintName("student_specialty_number_fkey");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TabNumber).HasName("teacher_pkey");

            entity.ToTable("teacher");

            entity.Property(e => e.TabNumber)
                .ValueGeneratedNever()
                .HasColumnName("tab_number");
            entity.Property(e => e.Degree)
                .HasMaxLength(50)
                .HasColumnName("degree");
            entity.Property(e => e.Rank)
                .HasMaxLength(50)
                .HasColumnName("rank");

            entity.HasOne(d => d.TabNumberNavigation).WithOne(p => p.Teacher)
                .HasForeignKey<Teacher>(d => d.TabNumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("teacher_tab_number_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
