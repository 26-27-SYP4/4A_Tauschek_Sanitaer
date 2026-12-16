using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeizungskonfiguratorDb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "COMPONENTS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ArticleNumber = table.Column<string>(type: "VARCHAR2(100)", unicode: false, maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "VARCHAR2(500)", unicode: false, maxLength: 500, nullable: false),
                    Text = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true),
                    Price = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_COMPONENTS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "USERS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Name = table.Column<string>(type: "VARCHAR2(200)", unicode: false, maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "VARCHAR2(320)", unicode: false, maxLength: 320, nullable: false),
                    PasswordHash = table.Column<string>(type: "VARCHAR2(500)", unicode: false, maxLength: 500, nullable: false),
                    Role = table.Column<string>(type: "VARCHAR2(40)", unicode: false, maxLength: 40, nullable: false),
                    NotificationsEnabled = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USERS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CATALOG_VERSIONS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    VersionNumber = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    Status = table.Column<string>(type: "VARCHAR2(20)", unicode: false, maxLength: 20, nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "TIMESTAMP", nullable: true),
                    PublishedByUserId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    Comment = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATALOG_VERSIONS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CV_PUBLISHED_USER",
                        column: x => x.PublishedByUserId,
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LEADS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CatalogVersionId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    FirstName = table.Column<string>(type: "VARCHAR2(150)", unicode: false, maxLength: 150, nullable: false),
                    LastName = table.Column<string>(type: "VARCHAR2(150)", unicode: false, maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "VARCHAR2(320)", unicode: false, maxLength: 320, nullable: false),
                    Phone = table.Column<string>(type: "VARCHAR2(50)", unicode: false, maxLength: 50, nullable: true),
                    Street = table.Column<string>(type: "VARCHAR2(250)", unicode: false, maxLength: 250, nullable: true),
                    PostalCode = table.Column<string>(type: "VARCHAR2(20)", unicode: false, maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "VARCHAR2(150)", unicode: false, maxLength: 150, nullable: true),
                    PrivacyConsentAt = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    Remarks = table.Column<string>(type: "VARCHAR2(4000)", unicode: false, maxLength: 4000, nullable: true),
                    HeatingSystem = table.Column<string>(type: "VARCHAR2(200)", unicode: false, maxLength: 200, nullable: true),
                    NeedsConsultation = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    CostMin = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true),
                    CostMax = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "VARCHAR2(50)", unicode: false, maxLength: 50, nullable: false),
                    Priority = table.Column<string>(type: "VARCHAR2(20)", unicode: false, maxLength: 20, nullable: false),
                    LostReason = table.Column<string>(type: "VARCHAR2(1000)", unicode: false, maxLength: 1000, nullable: true),
                    AssignedUserId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    ExistingCustomerId = table.Column<string>(type: "VARCHAR2(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEADS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LEAD_ASSIGNED_USER",
                        column: x => x.AssignedUserId,
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LEAD_VERSION",
                        column: x => x.CatalogVersionId,
                        principalTable: "CATALOG_VERSIONS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QUESTIONS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CatalogVersionId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    QuestionId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Key = table.Column<string>(type: "VARCHAR2(100)", unicode: false, maxLength: 100, nullable: false),
                    Text = table.Column<string>(type: "VARCHAR2(1000)", unicode: false, maxLength: 1000, nullable: false),
                    AnswerType = table.Column<string>(type: "VARCHAR2(20)", unicode: false, maxLength: 20, nullable: false),
                    HelpText = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true),
                    AllowUnknown = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    DefaultValue = table.Column<string>(type: "VARCHAR2(1000)", unicode: false, maxLength: 1000, nullable: true),
                    Unit = table.Column<string>(type: "VARCHAR2(50)", unicode: false, maxLength: 50, nullable: true),
                    Min = table.Column<decimal>(type: "DECIMAL(18,4)", precision: 18, scale: 4, nullable: true),
                    Max = table.Column<decimal>(type: "DECIMAL(18,4)", precision: 18, scale: 4, nullable: true),
                    Position = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    IsActive = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QUESTIONS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QUESTION_VERSION",
                        column: x => x.CatalogVersionId,
                        principalTable: "CATALOG_VERSIONS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RULES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CatalogVersionId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RuleId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    Name = table.Column<string>(type: "VARCHAR2(200)", unicode: false, maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    ActionType = table.Column<string>(type: "VARCHAR2(50)", unicode: false, maxLength: 50, nullable: false),
                    ComponentId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    FixedQuantity = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TargetQuestionId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    HintText = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RULES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RULE_COMPONENT",
                        column: x => x.ComponentId,
                        principalTable: "COMPONENTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RULE_VERSION",
                        column: x => x.CatalogVersionId,
                        principalTable: "CATALOG_VERSIONS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LEAD_COMPONENTS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    LeadId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ComponentId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Name = table.Column<string>(type: "VARCHAR2(500)", unicode: false, maxLength: 500, nullable: false),
                    Quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Price = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEAD_COMPONENTS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LEAD_COMPONENT_ITEM",
                        column: x => x.ComponentId,
                        principalTable: "COMPONENTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LEAD_COMPONENT_LEAD",
                        column: x => x.LeadId,
                        principalTable: "LEADS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LEAD_STATUS_CHANGES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    LeadId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    NewStatus = table.Column<string>(type: "VARCHAR2(50)", unicode: false, maxLength: 50, nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEAD_STATUS_CHANGES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_STATUS_CHANGE_LEAD",
                        column: x => x.LeadId,
                        principalTable: "LEADS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_STATUS_CHANGE_USER",
                        column: x => x.ChangedByUserId,
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICATION_ATTEMPTS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    LeadId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RecipientUserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Channel = table.Column<string>(type: "VARCHAR2(30)", unicode: false, maxLength: 30, nullable: false),
                    AttemptedAt = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    Succeeded = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    Error = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICATION_ATTEMPTS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NOTIFICATION_LEAD",
                        column: x => x.LeadId,
                        principalTable: "LEADS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NOTIFICATION_USER",
                        column: x => x.RecipientUserId,
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ANSWER_OPTIONS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    QuestionRowId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Text = table.Column<string>(type: "VARCHAR2(500)", unicode: false, maxLength: 500, nullable: false),
                    Position = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ANSWER_OPTIONS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OPTION_QUESTION",
                        column: x => x.QuestionRowId,
                        principalTable: "QUESTIONS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LEAD_ANSWERS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    LeadId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    QuestionRowId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Value = table.Column<string>(type: "VARCHAR2(2000)", unicode: false, maxLength: 2000, nullable: true),
                    IsUnknown = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEAD_ANSWERS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ANSWER_LEAD",
                        column: x => x.LeadId,
                        principalTable: "LEADS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ANSWER_QUESTION",
                        column: x => x.QuestionRowId,
                        principalTable: "QUESTIONS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CONDITIONS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    RuleRowId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    GroupNumber = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Key = table.Column<string>(type: "VARCHAR2(100)", unicode: false, maxLength: 100, nullable: false),
                    Operator = table.Column<string>(type: "VARCHAR2(20)", unicode: false, maxLength: 20, nullable: false),
                    Value = table.Column<string>(type: "VARCHAR2(1000)", unicode: false, maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONDITIONS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CONDITION_RULE",
                        column: x => x.RuleRowId,
                        principalTable: "RULES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LEAD_RULE_HITS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    LeadId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RuleRowId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LEAD_RULE_HITS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RULE_HIT_LEAD",
                        column: x => x.LeadId,
                        principalTable: "LEADS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RULE_HIT_RULE",
                        column: x => x.RuleRowId,
                        principalTable: "RULES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OPTION_QUESTION_POS",
                table: "ANSWER_OPTIONS",
                columns: new[] { "QuestionRowId", "Position" });

            migrationBuilder.CreateIndex(
                name: "IX_CATALOG_VERSIONS_PublishedByUserId",
                table: "CATALOG_VERSIONS",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "UX_CATALOG_VERSION_NO",
                table: "CATALOG_VERSIONS",
                column: "VersionNumber",
                unique: true,
                filter: "\"VersionNumber\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_COMPONENT_ARTICLE",
                table: "COMPONENTS",
                column: "ArticleNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CONDITION_GROUP",
                table: "CONDITIONS",
                columns: new[] { "RuleRowId", "GroupNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_ANSWERS_QuestionRowId",
                table: "LEAD_ANSWERS",
                column: "QuestionRowId");

            migrationBuilder.CreateIndex(
                name: "UX_LEAD_ANSWER_QUESTION",
                table: "LEAD_ANSWERS",
                columns: new[] { "LeadId", "QuestionRowId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_COMPONENTS_ComponentId",
                table: "LEAD_COMPONENTS",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_COMPONENTS_LeadId",
                table: "LEAD_COMPONENTS",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_RULE_HITS_RuleRowId",
                table: "LEAD_RULE_HITS",
                column: "RuleRowId");

            migrationBuilder.CreateIndex(
                name: "UX_LEAD_RULE_HIT",
                table: "LEAD_RULE_HITS",
                columns: new[] { "LeadId", "RuleRowId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_STATUS_CHANGES_ChangedByUserId",
                table: "LEAD_STATUS_CHANGES",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_STATUS_CHANGES_LeadId",
                table: "LEAD_STATUS_CHANGES",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_CREATED_AT",
                table: "LEADS",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LEAD_STATUS",
                table: "LEADS",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LEADS_AssignedUserId",
                table: "LEADS",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LEADS_CatalogVersionId",
                table: "LEADS",
                column: "CatalogVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICATION_ATTEMPTS_LeadId",
                table: "NOTIFICATION_ATTEMPTS",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICATION_ATTEMPTS_RecipientUserId",
                table: "NOTIFICATION_ATTEMPTS",
                column: "RecipientUserId");

            migrationBuilder.CreateIndex(
                name: "UX_QUESTION_KEY",
                table: "QUESTIONS",
                columns: new[] { "CatalogVersionId", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_QUESTION_STABLE_ID",
                table: "QUESTIONS",
                columns: new[] { "CatalogVersionId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RULES_ComponentId",
                table: "RULES",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "UX_RULE_STABLE_ID",
                table: "RULES",
                columns: new[] { "CatalogVersionId", "RuleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_USER_EMAIL",
                table: "USERS",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ANSWER_OPTIONS");

            migrationBuilder.DropTable(
                name: "CONDITIONS");

            migrationBuilder.DropTable(
                name: "LEAD_ANSWERS");

            migrationBuilder.DropTable(
                name: "LEAD_COMPONENTS");

            migrationBuilder.DropTable(
                name: "LEAD_RULE_HITS");

            migrationBuilder.DropTable(
                name: "LEAD_STATUS_CHANGES");

            migrationBuilder.DropTable(
                name: "NOTIFICATION_ATTEMPTS");

            migrationBuilder.DropTable(
                name: "QUESTIONS");

            migrationBuilder.DropTable(
                name: "RULES");

            migrationBuilder.DropTable(
                name: "LEADS");

            migrationBuilder.DropTable(
                name: "COMPONENTS");

            migrationBuilder.DropTable(
                name: "CATALOG_VERSIONS");

            migrationBuilder.DropTable(
                name: "USERS");
        }
    }
}
