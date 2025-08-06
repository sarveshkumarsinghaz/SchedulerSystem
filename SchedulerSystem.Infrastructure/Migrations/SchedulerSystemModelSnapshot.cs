using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SchedulerSystem.Core.Entities;

namespace SchedulerSystem.Infrastructure.Migrations
{
    public partial class SchedulerSystemModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "6.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            modelBuilder.Entity("SchedulerSystem.Core.Entities.Form", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<int>("Frequency")
                    .HasColumnType("int");

                b.Property<int?>("PeriodicFrequency")
                    .HasColumnType("int");

                b.HasKey("Id");

                b.ToTable("Forms");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.Schedule", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                b.Property<int>("FormId")
                    .HasColumnType("int");

                b.Property<int>("Frequency")
                    .HasColumnType("int");

                b.Property<int?>("PeriodicFrequency")
                    .HasColumnType("int");

                b.Property<DateTime?>("LastRun")
                    .HasColumnType("datetime2");

                b.HasKey("Id");

                b.HasIndex("FormId");

                b.ToTable("Schedules");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.ScheduleRunLog", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                b.Property<int>("ScheduleId")
                    .HasColumnType("int");

                b.Property<DateTime>("RunTime")
                    .HasColumnType("datetime2");

                b.Property<string>("Status")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");

                b.HasIndex("ScheduleId");

                b.ToTable("ScheduleRunLog");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.LastRunTracker", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                b.Property<int>("ScheduleId")
                    .HasColumnType("int");

                b.Property<DateTime?>("LastRunTime")
                    .HasColumnType("datetime2");

                b.Property<string>("Status")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");

                b.HasIndex("ScheduleId");

                b.ToTable("LastRunTracker");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.Schedule", b =>
            {
                b.HasOne("SchedulerSystem.Core.Entities.Form", "Form")
                    .WithMany()
                    .HasForeignKey("FormId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Form");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.ScheduleRunLog", b =>
            {
                b.HasOne("SchedulerSystem.Core.Entities.Schedule", "Schedule")
                    .WithMany()
                    .HasForeignKey("ScheduleId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Schedule");
            });

            modelBuilder.Entity("SchedulerSystem.Core.Entities.LastRunTracker", b =>
            {
                b.HasOne("SchedulerSystem.Core.Entities.Schedule", "Schedule")
                    .WithMany()
                    .HasForeignKey("ScheduleId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Schedule");
            });
        }
    }
}