using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDataBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Accounting");

            migrationBuilder.EnsureSchema(
                name: "CRM");

            migrationBuilder.EnsureSchema(
                name: "HR");

            migrationBuilder.EnsureSchema(
                name: "Manufacturing");

            migrationBuilder.EnsureSchema(
                name: "MasterData");

            migrationBuilder.EnsureSchema(
                name: "Sales");

            migrationBuilder.EnsureSchema(
                name: "Inventory");

            migrationBuilder.EnsureSchema(
                name: "Procurement");

            migrationBuilder.CreateSequence(
                name: "ActivityBaseSequence");

            migrationBuilder.CreateTable(
                name: "AdvanceTypes",
                schema: "HR",
                columns: table => new
                {
                    AdvanceTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameAR = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameEN = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvanceTypes", x => x.AdvanceTypeId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfilePictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                schema: "MasterData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountingGuidances",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountingGuidances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountingGuidances_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountingGuidances_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AccountTypes",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameAR = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Branches",
                schema: "MasterData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Branches_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Branches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CallQueues",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueueName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallQueues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CallQueues_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallQueues_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CostCenterTree",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CostCenterNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAR = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParentCostCenterId = table.Column<int>(type: "int", nullable: true),
                    CostLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsParent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AllowPosting = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsExpenses = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCenterTree", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CostCenterTree_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CostCenterTree_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CostCenterTree_CostCenterTree_ParentCostCenterId",
                        column: x => x.ParentCostCenterId,
                        principalSchema: "Accounting",
                        principalTable: "CostCenterTree",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DisbursementRequests",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisbursementRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DisbursementRequests_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSalaries",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    EmployeeCode = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VisaCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BasicSalary = table.Column<double>(type: "float", nullable: false),
                    DailyRate = table.Column<double>(type: "float", nullable: false),
                    AttendanceDays = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<double>(type: "float", nullable: false),
                    Insurance = table.Column<double>(type: "float", nullable: false),
                    NetSalary = table.Column<double>(type: "float", nullable: false),
                    Taxes = table.Column<double>(type: "float", nullable: false),
                    Advances = table.Column<double>(type: "float", nullable: false),
                    AmountDue = table.Column<double>(type: "float", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSalaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeSalaries_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeSalaries_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FiscalYears",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalYears", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FiscalYears_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FiscalYears_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemUnits",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemUnits_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemUnits_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobLevels",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobLevels_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobLevels_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobTypes",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Leads",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeadStatus = table.Column<int>(type: "int", nullable: false),
                    BusinessDomain = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OwnerId = table.Column<int>(type: "int", nullable: true),
                    Source = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LegalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LegalNameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AddressLine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsConverted = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Leads_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Leads_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MainGroups",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainGroups_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MainGroups_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RestrictionTypes",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestrictionTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RestrictionTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StoreTypes",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StoreTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskManagements",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    TextResults = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultDates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultUsers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileResultName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileResultPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsRedirected = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskManagements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskManagements_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskManagements_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CallCenterSettings",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IVRIntegrationUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DefaultCallQueueId = table.Column<int>(type: "int", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WorkingHours = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallCenterSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CallCenterSettings_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallCenterSettings_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallCenterSettings_CallQueues_DefaultCallQueueId",
                        column: x => x.DefaultCallQueueId,
                        principalSchema: "CRM",
                        principalTable: "CallQueues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccountTree",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParentAccountId = table.Column<int>(type: "int", nullable: true),
                    AccountLevel = table.Column<int>(type: "int", nullable: false),
                    AccountType = table.Column<int>(type: "int", nullable: false),
                    NameAR = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsParent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AllowPosting = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AccountNature = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    CostCenterTreeId = table.Column<int>(type: "int", nullable: true),
                    PreDebit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreCredit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AccountTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTree", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountTree_AccountTree_ParentAccountId",
                        column: x => x.ParentAccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountTree_AccountTypes_AccountTypeId",
                        column: x => x.AccountTypeId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountTree_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountTree_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountTree_CostCenterTree_CostCenterTreeId",
                        column: x => x.CostCenterTreeId,
                        principalSchema: "Accounting",
                        principalTable: "CostCenterTree",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LeadId = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Accounts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Accounts_Leads_LeadId",
                        column: x => x.LeadId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemGroups",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MainGroupId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemGroups_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemGroups_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemGroups_MainGroups_MainGroupId",
                        column: x => x.MainGroupId,
                        principalSchema: "Inventory",
                        principalTable: "MainGroups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DailyRestrictions",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestrictionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RestrictionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountingGuidance = table.Column<int>(type: "int", nullable: false),
                    RestrictionType = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPosted = table.Column<bool>(type: "bit", nullable: false),
                    PostedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFromTransaction = table.Column<bool>(type: "bit", nullable: false),
                    RestrictionTypeId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyRestrictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyRestrictions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyRestrictions_RestrictionTypes_RestrictionTypeId",
                        column: x => x.RestrictionTypeId,
                        principalSchema: "Accounting",
                        principalTable: "RestrictionTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskAttachments",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaskManagementId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskAttachments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskAttachments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskAttachments_TaskManagements_TaskManagementId",
                        column: x => x.TaskManagementId,
                        principalSchema: "HR",
                        principalTable: "TaskManagements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Banks",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(550)", maxLength: 550, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InitialBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    CurrentBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    ClosedIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Banks_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Banks_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Banks_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(550)", maxLength: 550, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CommercialRegistration = table.Column<string>(type: "nvarchar(550)", maxLength: 550, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customers_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Customers_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Customers_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobDepartments",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobDepartments_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobDepartments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobDepartments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    StoreTypeId = table.Column<int>(type: "int", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stores_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Stores_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Stores_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Stores_StoreTypes_StoreTypeId",
                        column: x => x.StoreTypeId,
                        principalSchema: "Inventory",
                        principalTable: "StoreTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    AccountCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ResponsibleName1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResponsibleName2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Job = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Fax1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Fax2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1050)", maxLength: 1050, nullable: true),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Suppliers_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Suppliers_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Suppliers_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Taxes",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Taxes_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Taxes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Taxes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Treasuries",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", maxLength: 250, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treasuries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Treasuries_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Treasuries_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Treasuries_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Treasuries_Branches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "MasterData",
                        principalTable: "Branches",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    LeadId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contacts_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Contacts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Contacts_Leads_LeadId",
                        column: x => x.LeadId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Opportunities",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LeadId = table.Column<int>(type: "int", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    EstimatedValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpectedCloseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Stage = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opportunities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Opportunities_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Opportunities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Opportunities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Opportunities_Leads_LeadId",
                        column: x => x.LeadId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OrderLimit = table.Column<int>(type: "int", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: true),
                    SalesTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HasBarcode = table.Column<bool>(type: "bit", nullable: false),
                    IsGroupHead = table.Column<bool>(type: "bit", nullable: false),
                    OpeningBalance = table.Column<long>(type: "bigint", nullable: false),
                    CurrentBalance = table.Column<long>(type: "bigint", nullable: false),
                    AverageCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: true),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    HasExpiryDate = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Items_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Items_ItemGroups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "Inventory",
                        principalTable: "ItemGroups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Items_ItemUnits_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Inventory",
                        principalTable: "ItemUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DailyRestrictionDetails",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Debit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Credit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: true),
                    From = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    To = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyRestrictionDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyRestrictionDetails_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyRestrictionDetails_CostCenterTree_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "Accounting",
                        principalTable: "CostCenterTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyRestrictionDetails_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AdditionNotices",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdditionNoticeNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionNotices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdditionNotices_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdditionNotices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdditionNotices_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AdditionNotices_Banks_BankId",
                        column: x => x.BankId,
                        principalSchema: "Accounting",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdditionNotices_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DebitNotices",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DebitNoticeNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebitNotices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DebitNotices_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DebitNotices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DebitNotices_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DebitNotices_Banks_BankId",
                        column: x => x.BankId,
                        principalSchema: "Accounting",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DebitNotices_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Projects_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Projects_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "Sales",
                        principalTable: "Customers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobTitles",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    JobDepartmentId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTitles_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobTitles_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobTitles_JobDepartments_JobDepartmentId",
                        column: x => x.JobDepartmentId,
                        principalSchema: "HR",
                        principalTable: "JobDepartments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssuePermissions",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PermissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(850)", maxLength: 850, nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    DisbursementRequestId = table.Column<int>(type: "int", nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    IsAutoIssue = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssuePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssuePermissions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssuePermissions_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssuePermissions_DisbursementRequests_DisbursementRequestId",
                        column: x => x.DisbursementRequestId,
                        principalSchema: "Inventory",
                        principalTable: "DisbursementRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssuePermissions_Stores_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "Inventory",
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DispensePermissions",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DispensePermissionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DispenseTo = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TreasuryId = table.Column<int>(type: "int", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    HasReceiptPermission = table.Column<bool>(type: "bit", nullable: false),
                    ReceiptPermissionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DispensePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DispensePermissions_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DispensePermissions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DispensePermissions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DispensePermissions_CostCenterTree_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "Accounting",
                        principalTable: "CostCenterTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DispensePermissions_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DispensePermissions_Treasuries_TreasuryId",
                        column: x => x.TreasuryId,
                        principalSchema: "Accounting",
                        principalTable: "Treasuries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TreasuryMovements",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TreasuryNumber = table.Column<int>(type: "int", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OpenedIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    TotalCredits = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDebits = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TreasuryId = table.Column<int>(type: "int", nullable: false),
                    IsReEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreasuryMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreasuryMovements_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TreasuryMovements_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TreasuryMovements_Treasuries_TreasuryId",
                        column: x => x.TreasuryId,
                        principalSchema: "Accounting",
                        principalTable: "Treasuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CallLogs",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeadId = table.Column<int>(type: "int", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    AgentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CallType = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    CallStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CallEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CallStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DurationInSeconds = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContactsId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CallLogs_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallLogs_AspNetUsers_AgentId",
                        column: x => x.AgentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallLogs_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallLogs_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallLogs_Contacts_ContactsId",
                        column: x => x.ContactsId,
                        principalSchema: "CRM",
                        principalTable: "Contacts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallLogs_Leads_LeadId",
                        column: x => x.LeadId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    ContactId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Tickets_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalSchema: "CRM",
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DisbursementRequestItems",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    DisbursementRequestId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisbursementRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DisbursementRequestItems_DisbursementRequests_DisbursementRequestId",
                        column: x => x.DisbursementRequestId,
                        principalSchema: "Inventory",
                        principalTable: "DisbursementRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DisbursementRequestItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemAverageCosts",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AverageCost = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    AverageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAverageCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemAverageCosts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemAverageCosts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemAverageCosts_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "Manufacturing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_ItemGroups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "Inventory",
                        principalTable: "ItemGroups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_ItemUnits_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Inventory",
                        principalTable: "ItemUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectAttachments",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    UploadedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectAttachments_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "Sales",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AvatarPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserLoginId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    MaritalStatus = table.Column<int>(type: "int", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    JobTitleId = table.Column<int>(type: "int", nullable: true),
                    JobTypeId = table.Column<int>(type: "int", nullable: true),
                    JobLevelId = table.Column<int>(type: "int", nullable: true),
                    JobDepartmentId = table.Column<int>(type: "int", nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Tax = table.Column<int>(type: "int", nullable: true),
                    Insurance = table.Column<int>(type: "int", nullable: true),
                    AnnualDays = table.Column<int>(type: "int", nullable: true),
                    VisaCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Allowances = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Deductions = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rate = table.Column<double>(type: "float", nullable: true),
                    ResignationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsAuthorized = table.Column<bool>(type: "bit", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staff_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_AspNetUsers_UserLoginId",
                        column: x => x.UserLoginId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Staff_Branches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "MasterData",
                        principalTable: "Branches",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_JobDepartments_JobDepartmentId",
                        column: x => x.JobDepartmentId,
                        principalSchema: "HR",
                        principalTable: "JobDepartments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_JobLevels_JobLevelId",
                        column: x => x.JobLevelId,
                        principalSchema: "HR",
                        principalTable: "JobLevels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_JobTitles_JobTitleId",
                        column: x => x.JobTitleId,
                        principalSchema: "HR",
                        principalTable: "JobTitles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_JobTypes_JobTypeId",
                        column: x => x.JobTypeId,
                        principalSchema: "HR",
                        principalTable: "JobTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staff_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "Sales",
                        principalTable: "Projects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssueItems",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    MaterialIssuePermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssueItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItems_MaterialIssuePermissions_MaterialIssuePermissionId",
                        column: x => x.MaterialIssuePermissionId,
                        principalSchema: "Inventory",
                        principalTable: "MaterialIssuePermissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreasuryOperations",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(550)", maxLength: 550, nullable: true),
                    ReceivedFrom = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    TreasuryId = table.Column<int>(type: "int", nullable: false),
                    TreasuryMovementId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreasuryOperations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreasuryOperations_Treasuries_TreasuryId",
                        column: x => x.TreasuryId,
                        principalSchema: "Accounting",
                        principalTable: "Treasuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TreasuryOperations_TreasuryMovements_TreasuryMovementId",
                        column: x => x.TreasuryMovementId,
                        principalSchema: "Accounting",
                        principalTable: "TreasuryMovements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TicketMessages",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFromCustomer = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketMessages_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TicketMessages_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TicketMessages_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TicketMessages_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalSchema: "CRM",
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillOfMaterials",
                schema: "Manufacturing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LossPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillOfMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_ItemUnits_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Inventory",
                        principalTable: "ItemUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Manufacturing",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ManufacturingOrders",
                schema: "Manufacturing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    RequiredQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProducedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PlannedStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlannedEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsUrgent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    OrderStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentOperationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EfficiencyPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OperatingExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LaborCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrders_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrders_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Manufacturing",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionOperationTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    OperationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    ExpectedHours = table.Column<double>(type: "float", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionOperationTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOperationTemplate_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductionOperationTemplate_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductionOperationTemplate_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "Manufacturing",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    VisaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftHours = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    DaysNumbers = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    RequiredHours = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    FinerprintHours = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ActualDays = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    OfficalHolidays = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Fridays = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TotalDays = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    AdditionalOrDiscount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    NetDays = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendance_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attendance_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attendance_Branches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "MasterData",
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Attendance_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceSalaries",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WorkHours = table.Column<int>(type: "int", nullable: true),
                    WorkDays = table.Column<double>(type: "float(10)", precision: 10, scale: 2, nullable: true),
                    RequiredHours = table.Column<int>(type: "int", nullable: true),
                    TotalFingerprintHours = table.Column<double>(type: "float(10)", precision: 10, scale: 2, nullable: true),
                    SickDays = table.Column<double>(type: "float(10)", precision: 10, scale: 2, nullable: true),
                    OtherDays = table.Column<double>(type: "float(10)", precision: 10, scale: 2, nullable: true),
                    Fridays = table.Column<int>(type: "int", nullable: true),
                    TotalDays = table.Column<int>(type: "int", nullable: true),
                    Overtime = table.Column<int>(type: "int", nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceSalaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceSalaries_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttendanceSalaries_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttendanceSalaries_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CallActivities",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ActivityBaseSequence]"),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RelatedToId = table.Column<int>(type: "int", nullable: true),
                    RelatedToType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Outcome = table.Column<int>(type: "int", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    AccountsId = table.Column<int>(type: "int", nullable: true),
                    ContactsId = table.Column<int>(type: "int", nullable: true),
                    LeadsId = table.Column<int>(type: "int", nullable: true),
                    CallType = table.Column<int>(type: "int", nullable: false),
                    DurationInSeconds = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CallActivities_Accounts_AccountsId",
                        column: x => x.AccountsId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallActivities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallActivities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallActivities_Contacts_ContactsId",
                        column: x => x.ContactsId,
                        principalSchema: "CRM",
                        principalTable: "Contacts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallActivities_Leads_LeadsId",
                        column: x => x.LeadsId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CallActivities_Staff_AssignedToId",
                        column: x => x.AssignedToId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClientContracts",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    FirstContractDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagementFees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdsBudget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContractValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CampaignsTotalAfterTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ResponsibleId = table.Column<int>(type: "int", nullable: true),
                    SocialLinks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientContracts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClientContracts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClientContracts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "Sales",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientContracts_Staff_ResponsibleId",
                        column: x => x.ResponsibleId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAdvances",
                schema: "HR",
                columns: table => new
                {
                    StaffAdvanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdvanceNumber = table.Column<int>(type: "int", nullable: false),
                    AdvanceTypeId = table.Column<int>(type: "int", nullable: false),
                    AdvanceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdvanceAmount = table.Column<double>(type: "float(18)", precision: 18, scale: 2, nullable: false),
                    PaymentAmount = table.Column<double>(type: "float(18)", precision: 18, scale: 2, nullable: false),
                    Benefit = table.Column<double>(type: "float(18)", precision: 18, scale: 2, nullable: true),
                    PaymentFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WorkflowStatusId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAdvances", x => x.StaffAdvanceId);
                    table.ForeignKey(
                        name: "FK_EmployeeAdvances_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FollowUpActivities",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ActivityBaseSequence]"),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RelatedToId = table.Column<int>(type: "int", nullable: true),
                    RelatedToType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Outcome = table.Column<int>(type: "int", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    AccountsId = table.Column<int>(type: "int", nullable: true),
                    ContactsId = table.Column<int>(type: "int", nullable: true),
                    LeadsId = table.Column<int>(type: "int", nullable: true),
                    FollowUpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NextAction = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FollowUpActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_Accounts_AccountsId",
                        column: x => x.AccountsId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_Contacts_ContactsId",
                        column: x => x.ContactsId,
                        principalSchema: "CRM",
                        principalTable: "Contacts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_Leads_LeadsId",
                        column: x => x.LeadsId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FollowUpActivities_Staff_AssignedToId",
                        column: x => x.AssignedToId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MeetingActivities",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ActivityBaseSequence]"),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RelatedToId = table.Column<int>(type: "int", nullable: true),
                    RelatedToType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Outcome = table.Column<int>(type: "int", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    AccountsId = table.Column<int>(type: "int", nullable: true),
                    ContactsId = table.Column<int>(type: "int", nullable: true),
                    LeadsId = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingActivities_Accounts_AccountsId",
                        column: x => x.AccountsId,
                        principalSchema: "CRM",
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeetingActivities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeetingActivities_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeetingActivities_Contacts_ContactsId",
                        column: x => x.ContactsId,
                        principalSchema: "CRM",
                        principalTable: "Contacts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeetingActivities_Leads_LeadsId",
                        column: x => x.LeadsId,
                        principalSchema: "CRM",
                        principalTable: "Leads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeetingActivities_Staff_AssignedToId",
                        column: x => x.AssignedToId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Punishments",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    PunishmentType = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    DeductionReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DeductionAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PunishmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WorkflowStatusId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StaffId1 = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Punishments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Punishments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Punishments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Punishments_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Punishments_Staff_StaffId1",
                        column: x => x.StaffId1,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StaffAttachments",
                schema: "HR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffAttachments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StaffAttachments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StaffAttachments_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StaffTreasuries",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    TreasuryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffTreasuries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffTreasuries_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StaffTreasuries_Treasuries_TreasuryId",
                        column: x => x.TreasuryId,
                        principalSchema: "Accounting",
                        principalTable: "Treasuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaskStaff",
                schema: "HR",
                columns: table => new
                {
                    TaskManagementId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStaff", x => new { x.TaskManagementId, x.StaffId });
                    table.ForeignKey(
                        name: "FK_TaskStaff_Staff",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskStaff_TaskManagement",
                        column: x => x.TaskManagementId,
                        principalSchema: "HR",
                        principalTable: "TaskManagements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vacations",
                schema: "HR",
                columns: table => new
                {
                    VacationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastDayWork = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Period = table.Column<int>(type: "int", nullable: true),
                    VacationMonth = table.Column<int>(type: "int", nullable: true),
                    WorkflowStatusId = table.Column<int>(type: "int", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastJoinDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Id = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vacations", x => x.VacationId);
                    table.ForeignKey(
                        name: "FK_Vacations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vacations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vacations_Staff_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ManufacturingOrderItems",
                schema: "Manufacturing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManufacturingOrderId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    QuantityRequired = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LossPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderItems_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderItems_ItemUnits_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Inventory",
                        principalTable: "ItemUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderItems_ManufacturingOrders_ManufacturingOrderId",
                        column: x => x.ManufacturingOrderId,
                        principalSchema: "Manufacturing",
                        principalTable: "ManufacturingOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ManufacturingOrderOperations",
                schema: "Manufacturing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManufacturingOrderId = table.Column<int>(type: "int", nullable: false),
                    OperationId = table.Column<int>(type: "int", nullable: false),
                    OperationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    ExpectedHours = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingOrderOperations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperations_ManufacturingOrders_ManufacturingOrderId",
                        column: x => x.ManufacturingOrderId,
                        principalSchema: "Manufacturing",
                        principalTable: "ManufacturingOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperations_ProductionOperationTemplate_OperationId",
                        column: x => x.OperationId,
                        principalTable: "ProductionOperationTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Campaigns",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientCampaignId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DailyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CampaignBudgetBeforeTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CampaignBudgetAfterTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SpentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campaigns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Campaigns_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Campaigns_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Campaigns_ClientContracts_ClientCampaignId",
                        column: x => x.ClientCampaignId,
                        principalSchema: "CRM",
                        principalTable: "ClientContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContractAttachment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientCampaignId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Size = table.Column<long>(type: "bigint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractAttachment_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractAttachment_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractAttachment_ClientContracts_ClientCampaignId",
                        column: x => x.ClientCampaignId,
                        principalSchema: "CRM",
                        principalTable: "ClientContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeetingAttendees",
                schema: "CRM",
                columns: table => new
                {
                    AttendeesId = table.Column<int>(type: "int", nullable: false),
                    MeetingsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingAttendees", x => new { x.AttendeesId, x.MeetingsId });
                    table.ForeignKey(
                        name: "FK_MeetingAttendees_MeetingActivities_MeetingsId",
                        column: x => x.MeetingsId,
                        principalSchema: "CRM",
                        principalTable: "MeetingActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeetingAttendees_Staff_AttendeesId",
                        column: x => x.AttendeesId,
                        principalSchema: "HR",
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemBatches",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    RemainingQuantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsOpeningBalance = table.Column<bool>(type: "bit", nullable: false),
                    ReceiptPermissionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemBatches_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemBatches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemBatches_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemBatches_Stores_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "Inventory",
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssueBatches",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialIssueItemId = table.Column<int>(type: "int", nullable: false),
                    ItemBatchId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssueBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialIssueBatches_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssueBatches_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialIssueBatches_ItemBatches_ItemBatchId",
                        column: x => x.ItemBatchId,
                        principalSchema: "Inventory",
                        principalTable: "ItemBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueBatches_MaterialIssueItems_MaterialIssueItemId",
                        column: x => x.MaterialIssueItemId,
                        principalSchema: "Inventory",
                        principalTable: "MaterialIssueItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTerms",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationId = table.Column<int>(type: "int", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTerms_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentTerms_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PriceQuotationItems",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PriceQuotationId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceQuotationItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceQuotationItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PriceQuotations",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PurchaseRequestId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceQuotations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceQuotations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceQuotations_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalSchema: "Procurement",
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequests",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Purpose = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    AwardedQuotationId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId",
                        column: x => x.AwardedQuotationId,
                        principalSchema: "Procurement",
                        principalTable: "PriceQuotations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_Stores_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "Inventory",
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrders",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PurchaseRequestId = table.Column<int>(type: "int", nullable: true),
                    HasReceiptPermission = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_PurchaseRequests_PurchaseRequestId",
                        column: x => x.PurchaseRequestId,
                        principalSchema: "Procurement",
                        principalTable: "PurchaseRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalSchema: "Procurement",
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequestItems",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PurchaseRequestId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequestItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequestItems_PurchaseRequests_PurchaseRequestId",
                        column: x => x.PurchaseRequestId,
                        principalSchema: "Procurement",
                        principalTable: "PurchaseRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderItems",
                schema: "Procurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalSchema: "Procurement",
                        principalTable: "PurchaseOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptPermissions",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PermissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: true),
                    ManufacturingOrderId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: true),
                    SupplierId = table.Column<int>(type: "int", nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_PurchaseOrders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalSchema: "Procurement",
                        principalTable: "PurchaseOrders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_Stores_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "Inventory",
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptPermissions_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalSchema: "Procurement",
                        principalTable: "Suppliers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ReceiptPayments",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptPermissionId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptPayments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPayments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReceiptPayments_ReceiptPermissions_ReceiptPermissionId",
                        column: x => x.ReceiptPermissionId,
                        principalSchema: "Inventory",
                        principalTable: "ReceiptPermissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptPermissionItems",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceiptPermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptPermissionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptPermissionItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptPermissionItems_ReceiptPermissions_ReceiptPermissionId",
                        column: x => x.ReceiptPermissionId,
                        principalSchema: "Inventory",
                        principalTable: "ReceiptPermissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuotationItems",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuotationItems_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuotationItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuotationItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReturnItems",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WithholdingTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WithholdingTaxId = table.Column<int>(type: "int", nullable: true),
                    TotalWithTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WithholdingTaxPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReturnItems_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReturnItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnItems_Taxes_WithholdingTaxId",
                        column: x => x.WithholdingTaxId,
                        principalSchema: "Sales",
                        principalTable: "Taxes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SalesInvoiceItems",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WithholdingTaxId = table.Column<int>(type: "int", nullable: true),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ItemWithholdingTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceItems_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesInvoiceItems_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesInvoiceItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Inventory",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceItems_Taxes_WithholdingTaxId",
                        column: x => x.WithholdingTaxId,
                        principalSchema: "Sales",
                        principalTable: "Taxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesInvoicePayments",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoicePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SalesInvoices",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuotationId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RevenueTypeId = table.Column<int>(type: "int", nullable: false),
                    TaxId = table.Column<int>(type: "int", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    IsTaxIncluded = table.Column<bool>(type: "bit", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalWithholdingTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalWithTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    HasReturns = table.Column<bool>(type: "bit", nullable: false),
                    ReturnId = table.Column<int>(type: "int", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    MaterialIssuePermissionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesInvoices_AccountTree_RevenueTypeId",
                        column: x => x.RevenueTypeId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesInvoices_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesInvoices_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "Sales",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                        column: x => x.MaterialIssuePermissionId,
                        principalSchema: "Inventory",
                        principalTable: "MaterialIssuePermissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SalesInvoices_Taxes_TaxId",
                        column: x => x.TaxId,
                        principalSchema: "Sales",
                        principalTable: "Taxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "SalesQuotations",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    ValidityPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsTaxIncluded = table.Column<bool>(type: "bit", nullable: false),
                    TaxId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesQuotations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesQuotations_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesQuotations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "Sales",
                        principalTable: "Customers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesQuotations_SalesInvoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Sales",
                        principalTable: "SalesInvoices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesQuotations_Taxes_TaxId",
                        column: x => x.TaxId,
                        principalSchema: "Sales",
                        principalTable: "Taxes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SalesReturns",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    ReceiptPermissionId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesReturns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesReturns_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesReturns_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesReturns_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "Sales",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesReturns_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesReturns_ReceiptPermissions_ReceiptPermissionId",
                        column: x => x.ReceiptPermissionId,
                        principalSchema: "Inventory",
                        principalTable: "ReceiptPermissions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalesReturns_SalesInvoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Sales",
                        principalTable: "SalesInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplyReceipts",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplyReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TreasuryId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: true),
                    ReceivedFrom = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(750)", maxLength: 750, nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    DailyRestrictionId = table.Column<int>(type: "int", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: true),
                    HasInvoice = table.Column<bool>(type: "bit", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_AccountTree_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "Accounting",
                        principalTable: "AccountTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_CostCenterTree_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "Accounting",
                        principalTable: "CostCenterTree",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_DailyRestrictions_DailyRestrictionId",
                        column: x => x.DailyRestrictionId,
                        principalSchema: "Accounting",
                        principalTable: "DailyRestrictions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_SalesInvoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Sales",
                        principalTable: "SalesInvoices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplyReceipts_Treasuries_TreasuryId",
                        column: x => x.TreasuryId,
                        principalSchema: "Accounting",
                        principalTable: "Treasuries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Discriminator", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0196ce06-a35d-764c-8e7f-5296e1c570a9", "0196ce08-5df8-732f-9f84-7024b78b0f4d", "ApplicationRole", false, "SystemAdmin", "SYSTEMADMIN" },
                    { "0196ce06-a360-71e0-b597-893f262003e5", "0196ce08-5df8-732f-9f84-702596f53eb7", "ApplicationRole", false, "TopManagement", "TOPMANAGEMENT" },
                    { "0196ce06-a360-71e0-b597-89401c1a99a6", "0196ce08-5df8-732f-9f84-7026d200cb76", "ApplicationRole", false, "FinanceManager", "FINANCEMANAGER" },
                    { "0196ce06-a360-71e0-b597-8941805b5a7e", "0196ce08-5df8-732f-9f84-70271213664d", "ApplicationRole", false, "TechnicalManager", "TECHNICALMANAGER" },
                    { "0196ce06-a360-71e0-b597-89425e3c917f", "0196ce08-5df8-732f-9f84-7028b1911846", "ApplicationRole", false, "HRManager", "HRMANAGER" },
                    { "0196ce06-a360-71e0-b597-89431c9fe61b", "0196ce08-5df8-732f-9f84-702986ab7a2b", "ApplicationRole", false, "Accountant", "ACCOUNTANT" },
                    { "0196ce06-a360-71e0-b597-89441848d7b0", "0196ce08-5df8-732f-9f84-702a00ae8e82", "ApplicationRole", false, "StoreKeeper", "STOREKEEPER" },
                    { "0196ce06-a360-71e0-b597-89455dd69d97", "0196ce08-5df8-732f-9f84-702b6aab3541", "ApplicationRole", false, "ProcurementOfficer", "PROCUREMENTOFFICER" },
                    { "0196ce06-a360-71e0-b597-89455dd69d98", "0196ce08-5df8-732f-9f84-702b6aab3542", "ApplicationRole", false, "SalesEmployee", "SALESEMPLOYEE" },
                    { "0196ce0b-5aab-766e-9cb1-4e205c0013c7", "0196ce08-5df8-732f-9f84-702d6b892289", "ApplicationRole", false, "Auditor", "AUDITOR" },
                    { "0196ce0b-5aab-766e-9cb1-4e205c0013c8", "0196ce08-5df8-732f-9f84-702d6b892290", "ApplicationRole", false, "Employee", "EMPLOYEE" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountingGuidances_CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AccountingGuidances_UpdatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CreatedById",
                schema: "CRM",
                table: "Accounts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_LeadId",
                schema: "CRM",
                table: "Accounts",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_UpdatedById",
                schema: "CRM",
                table: "Accounts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTree_AccountTypeId",
                schema: "Accounting",
                table: "AccountTree",
                column: "AccountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTree_CostCenterTreeId",
                schema: "Accounting",
                table: "AccountTree",
                column: "CostCenterTreeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTree_CreatedById",
                schema: "Accounting",
                table: "AccountTree",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTree_ParentAccountId",
                schema: "Accounting",
                table: "AccountTree",
                column: "ParentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTree_UpdatedById",
                schema: "Accounting",
                table: "AccountTree",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTypes_CreatedById",
                schema: "Accounting",
                table: "AccountTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTypes_UpdatedById",
                schema: "Accounting",
                table: "AccountTypes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionNotices_AccountId",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionNotices_BankId",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionNotices_CreatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionNotices_DailyRestrictionId",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionNotices_UpdatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_BranchId",
                schema: "HR",
                table: "Attendance",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_CreatedById",
                schema: "HR",
                table: "Attendance",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_StaffId",
                schema: "HR",
                table: "Attendance",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_UpdatedById",
                schema: "HR",
                table: "Attendance",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSalaries_CreatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSalaries_StaffId",
                schema: "HR",
                table: "AttendanceSalaries",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSalaries_UpdatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_AccountId",
                schema: "Accounting",
                table: "Banks",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_CreatedById",
                schema: "Accounting",
                table: "Banks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_UpdatedById",
                schema: "Accounting",
                table: "Banks",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_ItemId",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_ProductId",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_UnitId",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_UpdatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_CreatedById",
                schema: "MasterData",
                table: "Branches",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_UpdatedById",
                schema: "MasterData",
                table: "Branches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_AccountsId",
                schema: "CRM",
                table: "CallActivities",
                column: "AccountsId");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_AssignedToId",
                schema: "CRM",
                table: "CallActivities",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_ContactsId",
                schema: "CRM",
                table: "CallActivities",
                column: "ContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_CreatedById",
                schema: "CRM",
                table: "CallActivities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_LeadsId",
                schema: "CRM",
                table: "CallActivities",
                column: "LeadsId");

            migrationBuilder.CreateIndex(
                name: "IX_CallActivities_UpdatedById",
                schema: "CRM",
                table: "CallActivities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallCenterSettings_CreatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallCenterSettings_DefaultCallQueueId",
                schema: "CRM",
                table: "CallCenterSettings",
                column: "DefaultCallQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_CallCenterSettings_UpdatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_AccountId",
                schema: "CRM",
                table: "CallLogs",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_AgentId",
                schema: "CRM",
                table: "CallLogs",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_ContactsId",
                schema: "CRM",
                table: "CallLogs",
                column: "ContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_CreatedById",
                schema: "CRM",
                table: "CallLogs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_LeadId",
                schema: "CRM",
                table: "CallLogs",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_CallLogs_UpdatedById",
                schema: "CRM",
                table: "CallLogs",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallQueues_CreatedById",
                schema: "CRM",
                table: "CallQueues",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CallQueues_UpdatedById",
                schema: "CRM",
                table: "CallQueues",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_ClientCampaignId",
                schema: "CRM",
                table: "Campaigns",
                column: "ClientCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_CreatedById",
                schema: "CRM",
                table: "Campaigns",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_UpdatedById",
                schema: "CRM",
                table: "Campaigns",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContracts_CreatedById",
                schema: "CRM",
                table: "ClientContracts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContracts_CustomerId",
                schema: "CRM",
                table: "ClientContracts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContracts_ResponsibleId",
                schema: "CRM",
                table: "ClientContracts",
                column: "ResponsibleId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContracts_UpdatedById",
                schema: "CRM",
                table: "ClientContracts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_AccountId",
                schema: "CRM",
                table: "Contacts",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_CreatedById",
                schema: "CRM",
                table: "Contacts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_LeadId",
                schema: "CRM",
                table: "Contacts",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_UpdatedById",
                schema: "CRM",
                table: "Contacts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContractAttachment_ClientCampaignId",
                table: "ContractAttachment",
                column: "ClientCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractAttachment_CreatedById",
                table: "ContractAttachment",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ContractAttachment_UpdatedById",
                table: "ContractAttachment",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenterTree_CreatedById",
                schema: "Accounting",
                table: "CostCenterTree",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenterTree_ParentCostCenterId",
                schema: "Accounting",
                table: "CostCenterTree",
                column: "ParentCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenterTree_UpdatedById",
                schema: "Accounting",
                table: "CostCenterTree",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_AccountId",
                schema: "Sales",
                table: "Customers",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CreatedById",
                schema: "Sales",
                table: "Customers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UpdatedById",
                schema: "Sales",
                table: "Customers",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictionDetails_AccountId",
                schema: "Accounting",
                table: "DailyRestrictionDetails",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictionDetails_CostCenterId",
                schema: "Accounting",
                table: "DailyRestrictionDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictionDetails_DailyRestrictionId",
                schema: "Accounting",
                table: "DailyRestrictionDetails",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictions_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictions_RestrictionTypeId",
                schema: "Accounting",
                table: "DailyRestrictions",
                column: "RestrictionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyRestrictions_UpdatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotices_AccountId",
                schema: "Accounting",
                table: "DebitNotices",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotices_BankId",
                schema: "Accounting",
                table: "DebitNotices",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotices_CreatedById",
                schema: "Accounting",
                table: "DebitNotices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotices_DailyRestrictionId",
                schema: "Accounting",
                table: "DebitNotices",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotices_UpdatedById",
                schema: "Accounting",
                table: "DebitNotices",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequestItems_DisbursementRequestId_ItemId",
                schema: "Inventory",
                table: "DisbursementRequestItems",
                columns: new[] { "DisbursementRequestId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequestItems_ItemId",
                schema: "Inventory",
                table: "DisbursementRequestItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequests_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequests_Number",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequests_UpdatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_AccountId",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_CostCenterId",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_CreatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_DailyRestrictionId",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_TreasuryId",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensePermissions_UpdatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAdvances_StaffId",
                schema: "HR",
                table: "EmployeeAdvances",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSalaries_CreatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSalaries_UpdatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_CreatedById",
                schema: "Accounting",
                table: "FiscalYears",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_UpdatedById",
                schema: "Accounting",
                table: "FiscalYears",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_AccountsId",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "AccountsId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_AssignedToId",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_ContactsId",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "ContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_CreatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_LeadsId",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "LeadsId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpActivities_UpdatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCost_ItemId_Date",
                schema: "Inventory",
                table: "ItemAverageCosts",
                columns: new[] { "ItemId", "AverageDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCosts_AverageDate",
                schema: "Inventory",
                table: "ItemAverageCosts",
                column: "AverageDate");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCosts_CreatedById",
                schema: "Inventory",
                table: "ItemAverageCosts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCosts_ItemId",
                schema: "Inventory",
                table: "ItemAverageCosts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCosts_UpdatedById",
                schema: "Inventory",
                table: "ItemAverageCosts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_CreatedById",
                schema: "Inventory",
                table: "ItemBatches",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_ItemId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "ReceiptPermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_StoreId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_UpdatedById",
                schema: "Inventory",
                table: "ItemBatches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemGroups_CreatedById",
                schema: "Inventory",
                table: "ItemGroups",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemGroups_MainGroupId",
                schema: "Inventory",
                table: "ItemGroups",
                column: "MainGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemGroups_UpdatedById",
                schema: "Inventory",
                table: "ItemGroups",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CreatedById",
                schema: "Inventory",
                table: "Items",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Items_GroupId",
                schema: "Inventory",
                table: "Items",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_Name",
                schema: "Inventory",
                table: "Items",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_UnitId",
                schema: "Inventory",
                table: "Items",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_UpdatedById",
                schema: "Inventory",
                table: "Items",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUnits_CreatedById",
                schema: "Inventory",
                table: "ItemUnits",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUnits_UpdatedById",
                schema: "Inventory",
                table: "ItemUnits",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobDepartments_AccountId",
                schema: "HR",
                table: "JobDepartments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_JobDepartments_CreatedById",
                schema: "HR",
                table: "JobDepartments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobDepartments_UpdatedById",
                schema: "HR",
                table: "JobDepartments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobLevels_CreatedById",
                schema: "HR",
                table: "JobLevels",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobLevels_UpdatedById",
                schema: "HR",
                table: "JobLevels",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobTitles_CreatedById",
                schema: "HR",
                table: "JobTitles",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobTitles_JobDepartmentId",
                schema: "HR",
                table: "JobTitles",
                column: "JobDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobTitles_UpdatedById",
                schema: "HR",
                table: "JobTitles",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobTypes_CreatedById",
                schema: "HR",
                table: "JobTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobTypes_UpdatedById",
                schema: "HR",
                table: "JobTypes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CreatedById",
                schema: "CRM",
                table: "Leads",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_UpdatedById",
                schema: "CRM",
                table: "Leads",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MainGroups_CreatedById",
                schema: "Inventory",
                table: "MainGroups",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MainGroups_UpdatedById",
                schema: "Inventory",
                table: "MainGroups",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderItems_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderItems_ItemId",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderItems_ManufacturingOrderId",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "ManufacturingOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderItems_UnitId",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderItems_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_ManufacturingOrderId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "ManufacturingOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_ManufacturingOrderId_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                columns: new[] { "ManufacturingOrderId", "Sequence" });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_OperationId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "OperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "Sequence");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Status",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Status_StartedAt",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                columns: new[] { "Status", "StartedAt" },
                filter: "[Status] IN ('InProgress', 'Pending')");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrders_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrders_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrders_ProductId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrders_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueBatches_CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueBatches_ItemBatchId",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "ItemBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueBatches_MaterialIssueItemId",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "MaterialIssueItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueBatches_UpdatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItems_ItemId",
                schema: "Inventory",
                table: "MaterialIssueItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItems_MaterialIssuePermissionId",
                schema: "Inventory",
                table: "MaterialIssueItems",
                column: "MaterialIssuePermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssuePermissions_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssuePermissions_DailyRestrictionId",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssuePermissions_DisbursementRequestId",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "DisbursementRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssuePermissions_StoreId",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssuePermissions_UpdatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_AccountsId",
                schema: "CRM",
                table: "MeetingActivities",
                column: "AccountsId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_AssignedToId",
                schema: "CRM",
                table: "MeetingActivities",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_ContactsId",
                schema: "CRM",
                table: "MeetingActivities",
                column: "ContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_CreatedById",
                schema: "CRM",
                table: "MeetingActivities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_LeadsId",
                schema: "CRM",
                table: "MeetingActivities",
                column: "LeadsId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingActivities_UpdatedById",
                schema: "CRM",
                table: "MeetingActivities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingAttendees_MeetingsId",
                schema: "CRM",
                table: "MeetingAttendees",
                column: "MeetingsId");

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_AccountId",
                schema: "CRM",
                table: "Opportunities",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_CreatedById",
                schema: "CRM",
                table: "Opportunities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_LeadId",
                schema: "CRM",
                table: "Opportunities",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_UpdatedById",
                schema: "CRM",
                table: "Opportunities",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_CreatedById",
                schema: "Sales",
                table: "PaymentTerms",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_QuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "QuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_UpdatedById",
                schema: "Sales",
                table: "PaymentTerms",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotationItems_ItemId",
                schema: "Procurement",
                table: "PriceQuotationItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotationItems_PriceQuotationId",
                schema: "Procurement",
                table: "PriceQuotationItems",
                column: "PriceQuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotations_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotations_PurchaseRequestId",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "PurchaseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotations_SupplierId",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceQuotations_UpdatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationTemplate_CreatedById",
                table: "ProductionOperationTemplate",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationTemplate_ProductId",
                table: "ProductionOperationTemplate",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationTemplate_UpdatedById",
                table: "ProductionOperationTemplate",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CreatedById",
                schema: "Manufacturing",
                table: "Products",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Products_GroupId",
                schema: "Manufacturing",
                table: "Products",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ItemId",
                schema: "Manufacturing",
                table: "Products",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductName",
                schema: "Manufacturing",
                table: "Products",
                column: "ProductName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_UnitId",
                schema: "Manufacturing",
                table: "Products",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_UpdatedById",
                schema: "Manufacturing",
                table: "Products",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectAttachments_ProjectId",
                schema: "Sales",
                table: "ProjectAttachments",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CreatedById",
                schema: "Sales",
                table: "Projects",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CustomerId",
                schema: "Sales",
                table: "Projects",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_UpdatedById",
                schema: "Sales",
                table: "Projects",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_CreatedById",
                schema: "HR",
                table: "Punishments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_StaffId",
                schema: "HR",
                table: "Punishments",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_StaffId1",
                schema: "HR",
                table: "Punishments",
                column: "StaffId1");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_UpdatedById",
                schema: "HR",
                table: "Punishments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_ItemId",
                schema: "Procurement",
                table: "PurchaseOrderItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_PurchaseOrderId",
                schema: "Procurement",
                table: "PurchaseOrderItems",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_PurchaseRequestId",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "PurchaseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_SupplierId",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_UpdatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequestItems_ItemId",
                schema: "Procurement",
                table: "PurchaseRequestItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequestItems_PurchaseRequestId",
                schema: "Procurement",
                table: "PurchaseRequestItems",
                column: "PurchaseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "AwardedQuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_StoreId",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_UpdatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_CreatedById",
                schema: "Sales",
                table: "QuotationItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_ItemId",
                schema: "Sales",
                table: "QuotationItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_QuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "QuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_UpdatedById",
                schema: "Sales",
                table: "QuotationItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPayments_CreatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPayments_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "ReceiptPermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPayments_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissionItems_ItemId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissionItems_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                column: "ReceiptPermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_DailyRestrictionId",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_PurchaseOrderId",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_StoreId",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_SupplierId",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptPermissions_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RestrictionTypes_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RestrictionTypes_UpdatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_CreatedById",
                schema: "Sales",
                table: "ReturnItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_ItemId",
                schema: "Sales",
                table: "ReturnItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_ReturnId",
                schema: "Sales",
                table: "ReturnItems",
                column: "ReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_UpdatedById",
                schema: "Sales",
                table: "ReturnItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems",
                column: "WithholdingTaxId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_ItemId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_UpdatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_WithholdingTaxId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "WithholdingTaxId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentDate",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentType",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentType");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_CreatedById",
                schema: "Sales",
                table: "SalesInvoices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_CustomerId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_Date",
                schema: "Sales",
                table: "SalesInvoices",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_InvoiceNumber",
                schema: "Sales",
                table: "SalesInvoices",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "MaterialIssuePermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_QuotationId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "QuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_ReturnId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "ReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_RevenueTypeId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "RevenueTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_Status",
                schema: "Sales",
                table: "SalesInvoices",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_TaxId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_UpdatedById",
                schema: "Sales",
                table: "SalesInvoices",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_CreatedById",
                schema: "Sales",
                table: "SalesQuotations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_CustomerId",
                schema: "Sales",
                table: "SalesQuotations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_InvoiceId",
                schema: "Sales",
                table: "SalesQuotations",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_TaxId",
                schema: "Sales",
                table: "SalesQuotations",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_UpdatedById",
                schema: "Sales",
                table: "SalesQuotations",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_CreatedById",
                schema: "Sales",
                table: "SalesReturns",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_CustomerId",
                schema: "Sales",
                table: "SalesReturns",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_InvoiceId",
                schema: "Sales",
                table: "SalesReturns",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "ReceiptPermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_UpdatedById",
                schema: "Sales",
                table: "SalesReturns",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_BranchId",
                schema: "HR",
                table: "Staff",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_CreatedById",
                schema: "HR",
                table: "Staff",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_JobDepartmentId",
                schema: "HR",
                table: "Staff",
                column: "JobDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_JobLevelId",
                schema: "HR",
                table: "Staff",
                column: "JobLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_JobTitleId",
                schema: "HR",
                table: "Staff",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_JobTypeId",
                schema: "HR",
                table: "Staff",
                column: "JobTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_ProjectId",
                schema: "HR",
                table: "Staff",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_UpdatedById",
                schema: "HR",
                table: "Staff",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_UserLoginId",
                schema: "HR",
                table: "Staff",
                column: "UserLoginId",
                unique: true,
                filter: "[UserLoginId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StaffAttachments_CreatedById",
                schema: "HR",
                table: "StaffAttachments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StaffAttachments_StaffId",
                schema: "HR",
                table: "StaffAttachments",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffAttachments_UpdatedById",
                schema: "HR",
                table: "StaffAttachments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StaffTreasuries_StaffId",
                schema: "Accounting",
                table: "StaffTreasuries",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffTreasuries_TreasuryId",
                schema: "Accounting",
                table: "StaffTreasuries",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_AccountId",
                schema: "Inventory",
                table: "Stores",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_CreatedById",
                schema: "Inventory",
                table: "Stores",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_StoreTypeId",
                schema: "Inventory",
                table: "Stores",
                column: "StoreTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_UpdatedById",
                schema: "Inventory",
                table: "Stores",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StoreTypes_CreatedById",
                schema: "Inventory",
                table: "StoreTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StoreTypes_UpdatedById",
                schema: "Inventory",
                table: "StoreTypes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_AccountId",
                schema: "Procurement",
                table: "Suppliers",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CreatedById",
                schema: "Procurement",
                table: "Suppliers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_UpdatedById",
                schema: "Procurement",
                table: "Suppliers",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_AccountId",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_CostCenterId",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_DailyRestrictionId",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_InvoiceId",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_TreasuryId",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyReceipts_UpdatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAttachments_CreatedById",
                schema: "HR",
                table: "TaskAttachments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAttachments_TaskManagementId",
                schema: "HR",
                table: "TaskAttachments",
                column: "TaskManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAttachments_UpdatedById",
                schema: "HR",
                table: "TaskAttachments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskManagements_CreatedById",
                schema: "HR",
                table: "TaskManagements",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskManagements_UpdatedById",
                schema: "HR",
                table: "TaskManagements",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskStaff_StaffId",
                schema: "HR",
                table: "TaskStaff",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Taxes_AccountId",
                schema: "Sales",
                table: "Taxes",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Taxes_CreatedById",
                schema: "Sales",
                table: "Taxes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Taxes_UpdatedById",
                schema: "Sales",
                table: "Taxes",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_CreatedById",
                schema: "CRM",
                table: "TicketMessages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_IsFromCustomer",
                schema: "CRM",
                table: "TicketMessages",
                column: "IsFromCustomer");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SenderId",
                schema: "CRM",
                table: "TicketMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SentAt",
                schema: "CRM",
                table: "TicketMessages",
                column: "SentAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TicketId",
                schema: "CRM",
                table: "TicketMessages",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TicketId_SentAt_Desc",
                schema: "CRM",
                table: "TicketMessages",
                columns: new[] { "TicketId", "SentAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_UpdatedById",
                schema: "CRM",
                table: "TicketMessages",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AccountId",
                schema: "CRM",
                table: "Tickets",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AccountId_Status",
                schema: "CRM",
                table: "Tickets",
                columns: new[] { "AccountId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ContactId",
                schema: "CRM",
                table: "Tickets",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CreatedById",
                schema: "CRM",
                table: "Tickets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Priority",
                schema: "CRM",
                table: "Tickets",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status",
                schema: "CRM",
                table: "Tickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status_Priority",
                schema: "CRM",
                table: "Tickets",
                columns: new[] { "Status", "Priority" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UpdatedById",
                schema: "CRM",
                table: "Tickets",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Treasuries_AccountId",
                schema: "Accounting",
                table: "Treasuries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Treasuries_BranchId",
                schema: "Accounting",
                table: "Treasuries",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Treasuries_CreatedById",
                schema: "Accounting",
                table: "Treasuries",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Treasuries_UpdatedById",
                schema: "Accounting",
                table: "Treasuries",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryMovements_CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryMovements_TreasuryId",
                schema: "Accounting",
                table: "TreasuryMovements",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryMovements_UpdatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryOperations_TreasuryId",
                schema: "Accounting",
                table: "TreasuryOperations",
                column: "TreasuryId");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryOperations_TreasuryMovementId",
                schema: "Accounting",
                table: "TreasuryOperations",
                column: "TreasuryMovementId");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_CreatedById",
                schema: "HR",
                table: "Vacations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_StaffId",
                schema: "HR",
                table: "Vacations",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_UpdatedById",
                schema: "HR",
                table: "Vacations",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemBatches_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTerms_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PriceQuotationItems_PriceQuotations_PriceQuotationId",
                schema: "Procurement",
                table: "PriceQuotationItems",
                column: "PriceQuotationId",
                principalSchema: "Procurement",
                principalTable: "PriceQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PriceQuotations_PurchaseRequests_PurchaseRequestId",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "PurchaseRequestId",
                principalSchema: "Procurement",
                principalTable: "PurchaseRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationItems_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnItems_SalesReturns_ReturnId",
                schema: "Sales",
                table: "ReturnItems",
                column: "ReturnId",
                principalSchema: "Sales",
                principalTable: "SalesReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceItems_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesReturns_ReturnId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "ReturnId",
                principalSchema: "Sales",
                principalTable: "SalesReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountTree_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTree");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTree_AspNetUsers_UpdatedById",
                schema: "Accounting",
                table: "AccountTree");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTypes_AspNetUsers_UpdatedById",
                schema: "Accounting",
                table: "AccountTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_CostCenterTree_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "CostCenterTree");

            migrationBuilder.DropForeignKey(
                name: "FK_CostCenterTree_AspNetUsers_UpdatedById",
                schema: "Accounting",
                table: "CostCenterTree");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_UpdatedById",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "DisbursementRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_UpdatedById",
                schema: "Procurement",
                table: "PriceQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_UpdatedById",
                schema: "Procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_UpdatedById",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_UpdatedById",
                schema: "Accounting",
                table: "RestrictionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_Stores_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Stores");

            migrationBuilder.DropForeignKey(
                name: "FK_Stores_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "Stores");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreTypes_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "StoreTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreTypes_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "StoreTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_UpdatedById",
                schema: "Procurement",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Taxes");

            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "Taxes");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTree_AccountTypes_AccountTypeId",
                schema: "Accounting",
                table: "AccountTree");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTree_CostCenterTree_CostCenterTreeId",
                schema: "Accounting",
                table: "AccountTree");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AccountTree_AccountId",
                schema: "Sales",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AccountTree_RevenueTypeId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Stores_AccountTree_AccountId",
                schema: "Inventory",
                table: "Stores");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AccountTree_AccountId",
                schema: "Procurement",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_AccountTree_AccountId",
                schema: "Sales",
                table: "Taxes");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_DailyRestrictions_DailyRestrictionId",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissions_DailyRestrictions_DailyRestrictionId",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_Customers_CustomerId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_Customers_CustomerId",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_Customers_CustomerId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_DisbursementRequests_DisbursementRequestId",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_ReceiptPermissions_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_Stores_StoreId",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_Stores_StoreId",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesReturns_ReturnId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropTable(
                name: "AccountingGuidances",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "AdditionNotices",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "AdvanceTypes",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Attendance",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "AttendanceSalaries",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "BillOfMaterials",
                schema: "Manufacturing");

            migrationBuilder.DropTable(
                name: "CallActivities",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "CallCenterSettings",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "CallLogs",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "Campaigns",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "ContractAttachment");

            migrationBuilder.DropTable(
                name: "DailyRestrictionDetails",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "DebitNotices",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "DisbursementRequestItems",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "DispensePermissions",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "EmployeeAdvances",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "EmployeeSalaries",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "FiscalYears",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "FollowUpActivities",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "ItemAverageCosts",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ManufacturingOrderItems",
                schema: "Manufacturing");

            migrationBuilder.DropTable(
                name: "ManufacturingOrderOperations",
                schema: "Manufacturing");

            migrationBuilder.DropTable(
                name: "MaterialIssueBatches",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "MeetingAttendees",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "Notifications",
                schema: "MasterData");

            migrationBuilder.DropTable(
                name: "Opportunities",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "PaymentTerms",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "PriceQuotationItems",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "ProjectAttachments",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "Punishments",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItems",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "PurchaseRequestItems",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "QuotationItems",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "ReceiptPayments",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ReceiptPermissionItems",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ReturnItems",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "SalesInvoiceItems",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "SalesInvoicePayments",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "StaffAttachments",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "StaffTreasuries",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "SupplyReceipts",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "TaskAttachments",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "TaskStaff",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "TicketMessages",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "TreasuryOperations",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "Vacations",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "CallQueues",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "ClientContracts",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "Banks",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "ManufacturingOrders",
                schema: "Manufacturing");

            migrationBuilder.DropTable(
                name: "ProductionOperationTemplate");

            migrationBuilder.DropTable(
                name: "ItemBatches",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "MaterialIssueItems",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "MeetingActivities",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "TaskManagements",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "Tickets",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "TreasuryMovements",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "Manufacturing");

            migrationBuilder.DropTable(
                name: "Staff",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "Contacts",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "Treasuries",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "Items",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "JobLevels",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "JobTitles",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "JobTypes",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "Projects",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "Accounts",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "Branches",
                schema: "MasterData");

            migrationBuilder.DropTable(
                name: "ItemGroups",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ItemUnits",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "JobDepartments",
                schema: "HR");

            migrationBuilder.DropTable(
                name: "Leads",
                schema: "CRM");

            migrationBuilder.DropTable(
                name: "MainGroups",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "AccountTypes",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "CostCenterTree",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "AccountTree",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "DailyRestrictions",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "RestrictionTypes",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "Customers",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "DisbursementRequests",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ReceiptPermissions",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "PurchaseOrders",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "Stores",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "StoreTypes",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "MaterialIssuePermissions",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "SalesQuotations",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "PriceQuotations",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "PurchaseRequests",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "Suppliers",
                schema: "Procurement");

            migrationBuilder.DropTable(
                name: "SalesReturns",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "SalesInvoices",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "Taxes",
                schema: "Sales");

            migrationBuilder.DropSequence(
                name: "ActivityBaseSequence");
        }
    }
}
