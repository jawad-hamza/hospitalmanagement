using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using hospitalproject.Models;

namespace hospitalproject.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccEmployeeSalary> AccEmployeeSalaries { get; set; }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Advance> Advances { get; set; }

    public virtual DbSet<AntenatalTest> AntenatalTests { get; set; }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentsView> AppointmentsViews { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<DemondOrder> DemondOrders { get; set; }

    public virtual DbSet<DemondOrderItem> DemondOrderItems { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DepartmentalView> DepartmentalViews { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<ExpenseType> ExpenseTypes { get; set; }

    public virtual DbSet<Fee> Fees { get; set; }

    public virtual DbSet<FinancialYear> FinancialYears { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<InvItem> InvItems { get; set; }

    public virtual DbSet<InvOrder> InvOrders { get; set; }

    public virtual DbSet<InvOrderItem> InvOrderItems { get; set; }

    public virtual DbSet<InvPurchase> InvPurchases { get; set; }

    public virtual DbSet<InvPurchasedItem> InvPurchasedItems { get; set; }

    public virtual DbSet<InvSale> InvSales { get; set; }

    public virtual DbSet<InvSaledItem> InvSaledItems { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<MainDepartment> MainDepartments { get; set; }

    public virtual DbSet<MedicalDatum> MedicalData { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientDiagnosisSample> PatientDiagnosisSamples { get; set; }

    public virtual DbSet<PatientExaminationSample> PatientExaminationSamples { get; set; }

    public virtual DbSet<PatientHistorySample> PatientHistorySamples { get; set; }

    public virtual DbSet<PatientInterventionSample> PatientInterventionSamples { get; set; }

    public virtual DbSet<PatientList> PatientLists { get; set; }

    public virtual DbSet<PatientPlanSample> PatientPlanSamples { get; set; }

    public virtual DbSet<Policy> Policies { get; set; }

    public virtual DbSet<RefHospital> RefHospitals { get; set; }

    public virtual DbSet<ReportPortal> ReportPortals { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SystemLocation> SystemLocations { get; set; }

    public virtual DbSet<SystemRegistration> SystemRegistrations { get; set; }

    public virtual DbSet<TSubject> TSubjects { get; set; }

    public virtual DbSet<Tehseel> Tehseels { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestInovice> TestInovices { get; set; }

    public virtual DbSet<TestTemp> TestTemps { get; set; }

    public virtual DbSet<TestTool> TestTools { get; set; }

    public virtual DbSet<TestsSummaryPolicywise> TestsSummaryPolicywises { get; set; }

    public virtual DbSet<Timing> Timings { get; set; }

    public virtual DbSet<TotalAc> TotalAcs { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TransactionDetail> TransactionDetails { get; set; }

    public virtual DbSet<Treatment> Treatments { get; set; }

    public virtual DbSet<UnitPrice> UnitPrices { get; set; }

    public virtual DbSet<UserLog> UserLogs { get; set; }

    public virtual DbSet<UserPermission> UserPermissions { get; set; }

    public virtual DbSet<VRagClinicalNote> VRagClinicalNotes { get; set; }

    public virtual DbSet<VRagPatientVisitSummary> VRagPatientVisitSummaries { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<Village> Villages { get; set; }

    public virtual DbSet<Voucher> Vouchers { get; set; }

    public virtual DbSet<VoucherType> VoucherTypes { get; set; }

    public virtual DbSet<VwLabReport> VwLabReports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=HOSPITAL;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccEmployeeSalary>(entity =>
        {
            entity.HasKey(e => e.SalaryId);

            entity.ToTable("Acc_EmployeeSalary");

            entity.Property(e => e.SalaryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.AdvanceRemains)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Advance_Remains");
            entity.Property(e => e.CurrentSalary)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Current_Salary");
            entity.Property(e => e.Dayoff).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Deduction).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.DeductionReason)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.IssueDate).HasColumnType("datetime");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("LAST_MODIFIED");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.NetSalary)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Net Salary");

            entity.HasOne(d => d.Employee).WithMany(p => p.AccEmployeeSalaries)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Acc_EmployeeSalary_Employees");
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("ACCOUNT");

            entity.Property(e => e.AccountId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ACCOUNT_ID");
            entity.Property(e => e.AcDate)
                .HasColumnType("datetime")
                .HasColumnName("AC_DATE");
            entity.Property(e => e.AcType)
                .HasDefaultValue(1m)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("AC_TYPE");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Autokey)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autokey");
            entity.Property(e => e.Bankaccountnumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BANKACCOUNTNUMBER");
            entity.Property(e => e.Bankaddress)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("BANKADDRESS");
            entity.Property(e => e.Bankname)
                .HasMaxLength(100)
                .HasColumnName("BANKNAME");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))")
                .HasColumnName("CITY");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))")
                .HasColumnName("COUNTRY");
            entity.Property(e => e.Descn)
                .HasMaxLength(500)
                .HasColumnName("DESCN");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("LAST_MODIFIED");
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MOBILE");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.NicNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIC_NO");
            entity.Property(e => e.OperationType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OPERATION_TYPE");
            entity.Property(e => e.Parentnode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PARENTNODE");
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PHONE");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("TITLE");
        });

        modelBuilder.Entity<Advance>(entity =>
        {
            entity.HasKey(e => e.SNo);

            entity.ToTable("Advance");

            entity.Property(e => e.SNo)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("S_NO");
            entity.Property(e => e.Advance1)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Advance");
            entity.Property(e => e.CurrentSalary)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Current_Salary");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DaysOff)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Days_off");
            entity.Property(e => e.Deduction).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.EmployeeId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("Last_Modified");
            entity.Property(e => e.Modifier).HasMaxLength(50);
            entity.Property(e => e.NetSalary)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Net_Salary");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<AntenatalTest>(entity =>
        {
            entity.HasKey(e => e.Atid);

            entity.ToTable("AntenatalTest");

            entity.Property(e => e.Atid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ATID");
            entity.Property(e => e.Atname).HasColumnName("ATName");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.ApId);

            entity.ToTable("Appointment");

            entity.Property(e => e.ApId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ApID");
            entity.Property(e => e.Bp)
                .HasMaxLength(50)
                .HasColumnName("BP");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Fee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Hr)
                .HasMaxLength(50)
                .HasColumnName("HR");
            entity.Property(e => e.OrgCode).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.PatientStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Policy)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.RefDoctId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RefDoctID");
            entity.Property(e => e.Rhfrom).HasColumnName("RHFrom");
            entity.Property(e => e.RhtoId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RHToID");
            entity.Property(e => e.SystemLocId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SystemLocID");
            entity.Property(e => e.SystemMac)
                .HasMaxLength(50)
                .HasColumnName("SystemMAC");
            entity.Property(e => e.TokenDate).HasColumnType("datetime");
            entity.Property(e => e.TokenNumber).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TokenStatus)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.Total).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<AppointmentsView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Appointments_View");

            entity.Property(e => e.ApId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ApID");
            entity.Property(e => e.Bp)
                .HasMaxLength(50)
                .HasColumnName("BP");
            entity.Property(e => e.Discounts).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DoctorId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctorID");
            entity.Property(e => e.Expr1)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Fees).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Hr)
                .HasMaxLength(50)
                .HasColumnName("HR");
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.PatientStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Policy)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.RefDoctId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RefDoctID");
            entity.Property(e => e.ReferDoctor)
                .HasMaxLength(50)
                .HasColumnName("Refer_Doctor");
            entity.Property(e => e.Rhfrom).HasColumnName("RHFrom");
            entity.Property(e => e.RhtoId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RHToID");
            entity.Property(e => e.SystemLocId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SystemLocID");
            entity.Property(e => e.SystemMac)
                .HasMaxLength(50)
                .HasColumnName("SystemMAC");
            entity.Property(e => e.TokenNumber).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TokenStatus)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.Totals).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");

            entity.Property(e => e.CategoryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityCode).HasName("PK_City_1");

            entity.ToTable("City");

            entity.Property(e => e.CityCode)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ByDefault).HasDefaultValue(false);
            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DbStatus).HasDefaultValue(true);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Clientid).HasName("PK_Client_1");

            entity.ToTable("Client");

            entity.Property(e => e.Clientid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Accountid).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ByDefault).HasDefaultValue(false);
            entity.Property(e => e.Citycode).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Countrycode).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DbStatus).HasDefaultValue(true);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("Last_Modified");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nic)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NIC");
            entity.Property(e => e.OperationType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Operation_Type");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupplierCreationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Company");

            entity.Property(e => e.CompanyId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CompanyName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryCode);

            entity.ToTable("Country");

            entity.Property(e => e.CountryCode)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ByDefault).HasDefaultValue(false);
            entity.Property(e => e.CountryName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DbStatus).HasDefaultValue(true);
        });

        modelBuilder.Entity<DemondOrder>(entity =>
        {
            entity.HasKey(e => e.Orderid);

            entity.ToTable("DemondOrder");

            entity.Property(e => e.Orderid).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.DealingPerson).HasMaxLength(50);
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.NetTotal)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("netTotal");
            entity.Property(e => e.OrderDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<DemondOrderItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DemondOrderItem");

            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("id");
            entity.Property(e => e.ItemName).HasMaxLength(50);
            entity.Property(e => e.NetPrice).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Orderid).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Quantity).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Unitprice).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.DepartmentId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DepartmentID");
            entity.Property(e => e.Discreption).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<DepartmentalView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DepartmentalView");

            entity.Property(e => e.Age).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.FatherName)
                .HasMaxLength(50)
                .HasColumnName("Father_Name");
            entity.Property(e => e.Home).HasMaxLength(50);
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Policy)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TokenNumber).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.DesignationCode);

            entity.ToTable("Designation");

            entity.Property(e => e.ByDefault).HasDefaultValue(false);
            entity.Property(e => e.DbStatus).HasDefaultValue(true);
            entity.Property(e => e.DesignationName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("District");

            entity.Property(e => e.Dcode)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DistId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("Doctor");

            entity.Property(e => e.DoctorId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctorID");
            entity.Property(e => e.EMail)
                .HasMaxLength(50)
                .HasColumnName("E_Mail");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.EmployeeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Blood)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Bps).HasColumnName("BPS");
            entity.Property(e => e.Dpt).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.EmergencyContact)
                .HasMaxLength(50)
                .HasColumnName("Emergency_Contact");
            entity.Property(e => e.EmployeeSalary)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.FatherHusbandName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Grade).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nic)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NIC");
            entity.Property(e => e.PerDay)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Per_Day");
            entity.Property(e => e.Picture).HasColumnType("image");
            entity.Property(e => e.Qr)
                .HasColumnType("image")
                .HasColumnName("QR");
            entity.Property(e => e.Signautres)
                .HasColumnType("image")
                .HasColumnName("SIgnautres");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.HasOne(d => d.DesignationNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.Designation)
                .HasConstraintName("FK_Employees_Designation");
        });

        modelBuilder.Entity<ExpenseType>(entity =>
        {
            entity.HasKey(e => e.Code);

            entity.ToTable("ExpenseType");

            entity.Property(e => e.Code)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Fee>(entity =>
        {
            entity.ToTable("Fee");

            entity.Property(e => e.FeeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FeeID");
            entity.Property(e => e.HiF).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PolicyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PolicyID");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TestFee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TestId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestID");
        });

        modelBuilder.Entity<FinancialYear>(entity =>
        {
            entity.HasKey(e => e.FinancialYearId).HasName("PK__Financia__6ECE4CF143D61337");

            entity.ToTable("FinancialYear");

            entity.Property(e => e.FinancialYearId)
                .ValueGeneratedNever()
                .HasColumnName("FinancialYearID");
            entity.Property(e => e.DefaultStatus)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Year)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.YearName).HasMaxLength(50);
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("GroupID");

            entity.Property(e => e.GroupId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("GroupID");
            entity.Property(e => e.DeptId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DeptID");
            entity.Property(e => e.Discreption).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<InvItem>(entity =>
        {
            entity.HasKey(e => e.ItemId);

            entity.ToTable("Inv_Items");

            entity.Property(e => e.ItemId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Active)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Alertstock).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CategoryId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CompanyId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ItemName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ItemNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Mfgdate).HasColumnName("MFGDate");
            entity.Property(e => e.OpeningStock).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PackUnit).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PackingCost)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("packingCost");
            entity.Property(e => e.Purchaseprice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Purchaseprice2)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("purchaseprice2");
            entity.Property(e => e.RecentUnitPrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.RetailPrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Saleprice2)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("saleprice2");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Usercode)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("usercode");

            entity.HasOne(d => d.Location).WithMany(p => p.InvItems)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Inv_Items_Location");
        });

        modelBuilder.Entity<InvOrder>(entity =>
        {
            entity.HasKey(e => e.Vid).HasName("PK_Inv_Order_1");

            entity.ToTable("Inv_Order");

            entity.Property(e => e.Vid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("vid");
            entity.Property(e => e.Commesion).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustommerId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DealingPerson)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OrderOrInvoice)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Payment).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SaleDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<InvOrderItem>(entity =>
        {
            entity.HasKey(e => e.EntryId);

            entity.ToTable("Inv_OrderItems");

            entity.Property(e => e.EntryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ItemId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ItemName).HasMaxLength(50);
            entity.Property(e => e.LastModified)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Modifier)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NetPrice).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Sno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SNo");
            entity.Property(e => e.UnitPrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.UnitSalePrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Vid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("vid");

            entity.HasOne(d => d.VidNavigation).WithMany(p => p.InvOrderItems)
                .HasForeignKey(d => d.Vid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inv_OrderItems_Inv_Order");
        });

        modelBuilder.Entity<InvPurchase>(entity =>
        {
            entity.HasKey(e => e.PurchaseId);

            entity.ToTable("Inv_Purchase");

            entity.Property(e => e.PurchaseId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Commesion).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DealingPerson)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OrderOrpurchase)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Payment).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.SupplierId).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<InvPurchasedItem>(entity =>
        {
            entity.HasKey(e => e.EntryId).HasName("PK_Inv_PurchasedItems_1");

            entity.ToTable("Inv_PurchasedItems");

            entity.Property(e => e.EntryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.BatchNo).HasMaxLength(50);
            entity.Property(e => e.Bonus).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ItemId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ItemName).HasMaxLength(50);
            entity.Property(e => e.Margin).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.NetPrice).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PurchaseId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PurchaseType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Quality)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SNo");
            entity.Property(e => e.UnitPrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Warranty).HasMaxLength(50);

            entity.HasOne(d => d.Purchase).WithMany(p => p.InvPurchasedItems)
                .HasForeignKey(d => d.PurchaseId)
                .HasConstraintName("FK_Inv_PurchasedItems_Inv_Purchase");
        });

        modelBuilder.Entity<InvSale>(entity =>
        {
            entity.HasKey(e => e.SaleId);

            entity.ToTable("Inv_Sale");

            entity.Property(e => e.SaleId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ClientId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Commesion).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CustommerId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DealingPerson)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OrderOrInvoice)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Payment).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SaleDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<InvSaledItem>(entity =>
        {
            entity.HasKey(e => e.EntryId);

            entity.ToTable("Inv_SaledItems");

            entity.Property(e => e.EntryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.ItemId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ItemName).HasMaxLength(50);
            entity.Property(e => e.NetPrice).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Particulars)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.SaleId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.SaleType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Sno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SNo");
            entity.Property(e => e.UnitPrice).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.UnitSalePrice).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.Warranty)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Sale).WithMany(p => p.InvSaledItems)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inv_SaledItems_Inv_Sale");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocId);

            entity.ToTable("Location");

            entity.Property(e => e.LocId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("LocID");
            entity.Property(e => e.LocName).HasMaxLength(50);
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.UserCode);

            entity.ToTable("login");

            entity.Property(e => e.UserCode)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Access)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DefaultPrinter).HasMaxLength(50);
            entity.Property(e => e.Hr).HasColumnName("HR");
            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID");
            entity.Property(e => e.MainDeptId).HasColumnName("MainDeptID");
            entity.Property(e => e.Name)
                .HasMaxLength(90)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<MainDepartment>(entity =>
        {
            entity.HasKey(e => e.MaidDepartmentId);

            entity.ToTable("MainDepartment");

            entity.Property(e => e.MaidDepartmentId).HasColumnName("MaidDepartmentID");
            entity.Property(e => e.MainDepartmentName).HasMaxLength(50);
        });

        modelBuilder.Entity<MedicalDatum>(entity =>
        {
            entity.HasKey(e => e.Mdid);

            entity.Property(e => e.Mdid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("MDID");
            entity.Property(e => e.AC)
                .HasMaxLength(50)
                .HasColumnName("A_C");
            entity.Property(e => e.AntRemarks).HasMaxLength(50);
            entity.Property(e => e.AppId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("AppID");
            entity.Property(e => e.BabyGender)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Baby_Gender");
            entity.Property(e => e.CheckupDate)
                .HasColumnType("datetime")
                .HasColumnName("Checkup_Date");
            entity.Property(e => e.DeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("Delivery_Date");
            entity.Property(e => e.DeliveryRemarks)
                .HasMaxLength(50)
                .HasColumnName("Delivery_Remarks");
            entity.Property(e => e.DeliveryType)
                .HasMaxLength(50)
                .HasColumnName("Delivery_Type");
            entity.Property(e => e.Edd).HasColumnName("EDD");
            entity.Property(e => e.Gravidity).HasMaxLength(50);
            entity.Property(e => e.Lmp).HasColumnName("LMP");
            entity.Property(e => e.Parity).HasMaxLength(50);
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TreatedBy).HasMaxLength(50);
            entity.Property(e => e.Weeks)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.OrgCode);

            entity.ToTable("Organization");

            entity.Property(e => e.OrgCode)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DefaultFee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DefaultPrints)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.OrgCell).HasMaxLength(50);
            entity.Property(e => e.OrgEmail).HasMaxLength(50);
            entity.Property(e => e.OrgLogo).HasColumnType("image");
            entity.Property(e => e.OrgName).HasMaxLength(50);
            entity.Property(e => e.OrgPhone).HasMaxLength(50);
            entity.Property(e => e.OrgPhone1).HasMaxLength(50);
            entity.Property(e => e.OrgPhone2).HasMaxLength(50);
            entity.Property(e => e.OrgPic).HasColumnType("image");
            entity.Property(e => e.OrgSite).HasMaxLength(50);
            entity.Property(e => e.ShortCode)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patient");

            entity.Property(e => e.PatientId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.Age).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.Cnic)
                .HasMaxLength(50)
                .HasColumnName("CNIC");
            entity.Property(e => e.Color)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DateIn).HasColumnType("datetime");
            entity.Property(e => e.DisttId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DisttID");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.DoctId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctID");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FatherName)
                .HasMaxLength(50)
                .HasColumnName("Father_Name");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Home).HasMaxLength(50);
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.OperId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OperID");
            entity.Property(e => e.OperationType)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.PatientImage).HasColumnType("image");
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Policy).HasMaxLength(50);
            entity.Property(e => e.Qrimage)
                .HasColumnType("image")
                .HasColumnName("QRImage");
            entity.Property(e => e.Remarks)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TehId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TehID");
            entity.Property(e => e.VillId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VillID");

            entity.HasOne(d => d.Oper).WithMany(p => p.Patients)
                .HasForeignKey(d => d.OperId)
                .HasConstraintName("FK_Patient_login");

            entity.HasOne(d => d.Vill).WithMany(p => p.Patients)
                .HasForeignKey(d => d.VillId)
                .HasConstraintName("FK_Patient_Doctor");
        });

        modelBuilder.Entity<PatientDiagnosisSample>(entity =>
        {
            entity.HasKey(e => e.PatientDiagnosisId);

            entity.ToTable("PatientDiagnosisSample");

            entity.Property(e => e.PatientDiagnosisId).HasColumnName("PatientDiagnosisID");
            entity.Property(e => e.PatientDiagnosisSample1).HasColumnName("PatientDiagnosisSample");
        });

        modelBuilder.Entity<PatientExaminationSample>(entity =>
        {
            entity.HasKey(e => e.PatientExaminationId);

            entity.ToTable("PatientExaminationSample");

            entity.Property(e => e.PatientExaminationId).HasColumnName("PatientExaminationID");
            entity.Property(e => e.PatientExaminationSample1).HasColumnName("PatientExaminationSample");
        });

        modelBuilder.Entity<PatientHistorySample>(entity =>
        {
            entity.HasKey(e => e.PatientHistoryId);

            entity.ToTable("PatientHistorySample");

            entity.Property(e => e.PatientHistoryId).HasColumnName("PatientHistoryID");
            entity.Property(e => e.PatientHistorySample1).HasColumnName("PatientHistorySample");
        });

        modelBuilder.Entity<PatientInterventionSample>(entity =>
        {
            entity.HasKey(e => e.PatientInterventionId);

            entity.ToTable("PatientInterventionSample");

            entity.Property(e => e.PatientInterventionId).HasColumnName("PatientInterventionID");
            entity.Property(e => e.PatientInterventionSample1).HasColumnName("PatientInterventionSample");
        });

        modelBuilder.Entity<PatientList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PatientList");

            entity.Property(e => e.Age).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.ApId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ApID");
            entity.Property(e => e.Cnic)
                .HasMaxLength(50)
                .HasColumnName("CNIC");
            entity.Property(e => e.DoctId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctID");
            entity.Property(e => e.DoctorName)
                .HasMaxLength(50)
                .HasColumnName("Doctor_Name");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Expr1).HasMaxLength(50);
            entity.Property(e => e.Fee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Home).HasMaxLength(50);
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.OperId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OperID");
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.Policy)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TokenNumber).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.VillId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VillID");
        });

        modelBuilder.Entity<PatientPlanSample>(entity =>
        {
            entity.HasKey(e => e.PatientPlanId);

            entity.ToTable("PatientPlanSample");

            entity.Property(e => e.PatientPlanId).HasColumnName("PatientPlanID");
            entity.Property(e => e.PatientPlanSample1).HasColumnName("PatientPlanSample");
        });

        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(e => e.Pid);

            entity.ToTable("Policy");

            entity.Property(e => e.Pid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Color)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Fee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OldPolicyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("OldPolicyID");
            entity.Property(e => e.PercentageTest).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Pname).HasMaxLength(50);
        });

        modelBuilder.Entity<RefHospital>(entity =>
        {
            entity.HasKey(e => e.RhlId);

            entity.ToTable("RefHospital");

            entity.Property(e => e.RhlId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("RHlID");
            entity.Property(e => e.Rhaddress).HasColumnName("RHAddress");
            entity.Property(e => e.Rhname).HasColumnName("RHName");
            entity.Property(e => e.Rhphone)
                .HasMaxLength(50)
                .HasColumnName("RHPhone");
            entity.Property(e => e.Rhtype)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("RHType");
        });

        modelBuilder.Entity<ReportPortal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ReportPortal");

            entity.Property(e => e.Age).HasMaxLength(66);
            entity.Property(e => e.DeptId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DeptID");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Home).HasMaxLength(50);
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.PolicyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PolicyID");
            entity.Property(e => e.RefBy).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Results");

            entity.Property(e => e.Amount).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.DateIn).HasColumnType("datetime");
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.PatientName).HasMaxLength(50);
            entity.Property(e => e.Policy).HasMaxLength(50);
            entity.Property(e => e.ReferBy).HasMaxLength(50);
            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SId);

            entity.Property(e => e.SId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("S_ID");
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .HasColumnName("Subject_Name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK_Supplier_1");

            entity.ToTable("Supplier");

            entity.Property(e => e.SupplierId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Accountid).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ByDefault).HasDefaultValue(false);
            entity.Property(e => e.Citycode).HasMaxLength(50);
            entity.Property(e => e.Countrycode).HasMaxLength(50);
            entity.Property(e => e.DbStatus).HasDefaultValue(true);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("Last_Modified");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nic)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NIC");
            entity.Property(e => e.OperationType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Operation_Type");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SupplierCreationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SystemLocation>(entity =>
        {
            entity.ToTable("SystemLocation");

            entity.Property(e => e.SystemLocationId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SystemLocationID");
            entity.Property(e => e.SystemLocationName).HasMaxLength(50);
        });

        modelBuilder.Entity<SystemRegistration>(entity =>
        {
            entity.HasKey(e => e.SregId);

            entity.ToTable("SystemRegistration");

            entity.Property(e => e.SregId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SRegID");
            entity.Property(e => e.RegBy).HasMaxLength(50);
            entity.Property(e => e.RegDate).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.SystemLocationId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SystemLocationID");
            entity.Property(e => e.SystemMac)
                .HasMaxLength(50)
                .HasColumnName("SystemMAC");
            entity.Property(e => e.SystemNam).HasMaxLength(50);

            entity.HasOne(d => d.SystemLocation).WithMany(p => p.SystemRegistrations)
                .HasForeignKey(d => d.SystemLocationId)
                .HasConstraintName("FK_SystemRegistration_SystemLocation");
        });

        modelBuilder.Entity<TSubject>(entity =>
        {
            entity.HasKey(e => e.SNo);

            entity.ToTable("T_subjects");

            entity.Property(e => e.SNo)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("S_No");
            entity.Property(e => e.EmployeeId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .HasColumnName("Subject_Name");
        });

        modelBuilder.Entity<Tehseel>(entity =>
        {
            entity.HasKey(e => e.TehId);

            entity.ToTable("Tehseel");

            entity.Property(e => e.TehId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TehID");
            entity.Property(e => e.DidtId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TehName).HasMaxLength(50);
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.ToTable("Test");

            entity.Property(e => e.TestId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestID");
            entity.Property(e => e.ApproxDays).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ApproxHour).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ApproxMinut).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CatId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CatID");
            entity.Property(e => e.DeptId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DeptID");
            entity.Property(e => e.Groups).HasMaxLength(50);
            entity.Property(e => e.MainDeptId).HasColumnName("MainDeptID");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TestFee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TestName).HasMaxLength(50);
            entity.Property(e => e.TestToolId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestToolID");

            entity.HasOne(d => d.Cat).WithMany(p => p.Tests)
                .HasForeignKey(d => d.CatId)
                .HasConstraintName("FK_Test_Category");

            entity.HasOne(d => d.TestTool).WithMany(p => p.Tests)
                .HasForeignKey(d => d.TestToolId)
                .HasConstraintName("FK_Test_TestTool");
        });

        modelBuilder.Entity<TestInovice>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Test_Inovice");

            entity.Property(e => e.Age).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.Amount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Home).HasMaxLength(50);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NetTotal).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PatientImage).HasColumnType("image");
            entity.Property(e => e.Qrimage)
                .HasColumnType("image")
                .HasColumnName("QRImage");
            entity.Property(e => e.RefTo).HasMaxLength(50);
            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
        });

        modelBuilder.Entity<TestTemp>(entity =>
        {
            entity.HasKey(e => e.TestId);

            entity.ToTable("TestTemp");

            entity.Property(e => e.TestId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestID");
            entity.Property(e => e.ApproxDays).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ApproxHour).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ApproxMinut).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CatId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("CatID");
            entity.Property(e => e.DeptId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DeptID");
            entity.Property(e => e.Groups).HasMaxLength(50);
            entity.Property(e => e.MainDeptId).HasColumnName("MainDeptID");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TestFee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TestName).HasMaxLength(50);
            entity.Property(e => e.TestToolId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestToolID");
        });

        modelBuilder.Entity<TestTool>(entity =>
        {
            entity.HasKey(e => e.ToolId).HasName("ToolId");

            entity.ToTable("TestTool");

            entity.Property(e => e.ToolId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.ToolName)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TestsSummaryPolicywise>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TestsSummaryPolicywise");

            entity.Property(e => e.Amount).HasColumnType("numeric(38, 0)");
            entity.Property(e => e.Date)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.PolicyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PolicyID");
            entity.Property(e => e.PolicyName).HasMaxLength(50);
            entity.Property(e => e.TestsName).HasMaxLength(50);
        });

        modelBuilder.Entity<Timing>(entity =>
        {
            entity.HasKey(e => e.TmId);

            entity.Property(e => e.TmId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TmID");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TmName)
                .HasMaxLength(50)
                .HasColumnName("Tm_Name");
        });

        modelBuilder.Entity<TotalAc>(entity =>
        {
            entity.HasKey(e => e.SNo);

            entity.ToTable("TotalAC");

            entity.Property(e => e.SNo)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("S_no");
            entity.Property(e => e.Comession).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Remaining).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.SaleId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Tac)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TAC");

            entity.HasOne(d => d.Sale).WithMany(p => p.TotalAcs)
                .HasForeignKey(d => d.SaleId)
                .HasConstraintName("FK_TotalAC_Inv_Sale");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TrsId);

            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
            entity.Property(e => e.DateIn).HasColumnType("datetime");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DoctId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctID");
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.NetAmount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.OperationType)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.Payment).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.PolicyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PolicyID");
            entity.Property(e => e.Remarks).IsUnicode(false);
            entity.Property(e => e.TestAmount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.UserId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("UserID");
            entity.Property(e => e.Usernameid).HasMaxLength(50);

            entity.HasOne(d => d.Patient).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK_Transactions_Patient");

            entity.HasOne(d => d.Policy).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.PolicyId)
                .HasConstraintName("FK_Transactions_Policy");

            entity.HasOne(d => d.User).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Transactions_login");
        });

        modelBuilder.Entity<TransactionDetail>(entity =>
        {
            entity.HasKey(e => e.TrsDetailId);

            entity.ToTable("TransactionDetail");

            entity.Property(e => e.TrsDetailId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsDetailID");
            entity.Property(e => e.Amount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.AppxDays).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.AppxHours).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.AppxMinuts).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.DeptId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DeptID");
            entity.Property(e => e.Discount).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Group).HasMaxLength(50);
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.LowerLimit).HasMaxLength(50);
            entity.Property(e => e.Modifier).HasMaxLength(50);
            entity.Property(e => e.NetTotal).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TestId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestID");
            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
            entity.Property(e => e.UpperLimit).IsUnicode(false);
        });

        modelBuilder.Entity<Treatment>(entity =>
        {
            entity.HasKey(e => e.Tid);

            entity.ToTable("Treatment");

            entity.Property(e => e.Tid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.AppId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("AppID");
            entity.Property(e => e.BeforeMeal)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Before_Meal");
            entity.Property(e => e.NoOfDays)
                .HasMaxLength(50)
                .HasColumnName("No_of_Days");
            entity.Property(e => e.Pid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PID");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.Timing).HasMaxLength(50);
        });

        modelBuilder.Entity<UnitPrice>(entity =>
        {
            entity.HasKey(e => e.UnitId);

            entity.ToTable("UnitPrice");

            entity.Property(e => e.UnitId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.UnitName).HasMaxLength(50);
        });

        modelBuilder.Entity<UserLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.ToTable("UserLog");

            entity.Property(e => e.LogId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("LogID");
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => e.PermissionId);

            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.FormId).HasColumnName("FormID");
            entity.Property(e => e.FormName).HasMaxLength(150);
            entity.Property(e => e.UserCode).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<VRagClinicalNote>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_rag_clinical_notes");

            entity.Property(e => e.AppId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("AppID");
            entity.Property(e => e.CheckupDate)
                .HasColumnType("datetime")
                .HasColumnName("Checkup_Date");
            entity.Property(e => e.Mdid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("MDID");
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.RagText).HasColumnName("RAG_Text");
        });

        modelBuilder.Entity<VRagPatientVisitSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_rag_patient_visit_summary");

            entity.Property(e => e.Age).HasColumnType("numeric(18, 1)");
            entity.Property(e => e.ApId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ApID");
            entity.Property(e => e.Bp)
                .HasMaxLength(50)
                .HasColumnName("BP");
            entity.Property(e => e.DoctorId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctorID");
            entity.Property(e => e.DoctorName).HasMaxLength(50);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Hr)
                .HasMaxLength(50)
                .HasColumnName("HR");
            entity.Property(e => e.Mrn)
                .HasMaxLength(50)
                .HasColumnName("MRN");
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.PatientStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Policy).HasMaxLength(50);
            entity.Property(e => e.RagText).HasColumnName("RAG_Text");
            entity.Property(e => e.TokenDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicle");

            entity.Property(e => e.Vehicleid)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.LastModified).HasMaxLength(50);
            entity.Property(e => e.Modifier).HasMaxLength(50);
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(50)
                .HasColumnName("Registration_No");
        });

        modelBuilder.Entity<Village>(entity =>
        {
            entity.ToTable("Village");

            entity.Property(e => e.VillageId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("VillageID");
            entity.Property(e => e.Constitency)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DistId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DistID");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TehId).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<Voucher>(entity =>
        {
            entity.HasKey(e => e.SNo);

            entity.Property(e => e.SNo)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("S_No");
            entity.Property(e => e.Accountid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("ACCOUNTID");
            entity.Property(e => e.Credit)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("CREDIT");
            entity.Property(e => e.Debit)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("DEBIT");
            entity.Property(e => e.Expensetypeid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("EXPENSETYPEID");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("LAST_MODIFIED");
            entity.Property(e => e.Modifier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.Particulars)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PARTICULARS");
            entity.Property(e => e.PurchaseId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PurchaseID");
            entity.Property(e => e.TrDate)
                .HasColumnType("datetime")
                .HasColumnName("TR_DATE");
            entity.Property(e => e.Vouchertype)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("VOUCHERTYPE");

            entity.HasOne(d => d.Account).WithMany(p => p.Vouchers)
                .HasForeignKey(d => d.Accountid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vouchers_ACCOUNT");
        });

        modelBuilder.Entity<VoucherType>(entity =>
        {
            entity.HasKey(e => e.Vouchertype1);

            entity.ToTable("VoucherType");

            entity.Property(e => e.Vouchertype1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("VOUCHERTYPE");
            entity.Property(e => e.Descn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DESCN");
        });

        modelBuilder.Entity<VwLabReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_LabReports");

            entity.Property(e => e.CategoryId).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DoctorId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DoctorID");
            entity.Property(e => e.DoctorName).HasMaxLength(50);
            entity.Property(e => e.LowerLimit).HasMaxLength(50);
            entity.Property(e => e.PatientId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("PatientID");
            entity.Property(e => e.PatientName).HasMaxLength(50);
            entity.Property(e => e.ResultStatus)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.TestFee).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.TestId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TestID");
            entity.Property(e => e.TestName).HasMaxLength(50);
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TrsDetailId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsDetailID");
            entity.Property(e => e.TrsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TrsID");
            entity.Property(e => e.UpperLimit).IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
