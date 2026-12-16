using Heizungskonfigurator.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Heizungskonfigurator.Context;

public class HeizungskonfiguratorContext : DbContext
{
    public HeizungskonfiguratorContext() : base()
    {
    }

    public HeizungskonfiguratorContext(DbContextOptions<HeizungskonfiguratorContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        ConfigureOracle(optionsBuilder, configuration);
    }

    public static void ConfigureOracle(DbContextOptionsBuilder optionsBuilder, IConfiguration configuration)
    {
        // Auch die EF-Tools und der parameterlose Konstruktor verwenden dieselbe Konfiguration.
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__HeizungskonfiguratorOracle")
            ?? Environment.GetEnvironmentVariable("HEIZUNGSKONFIGURATOR_ORACLE")
            ?? configuration.GetConnectionString("HeizungskonfiguratorOracle");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Für den Datenbankzugriff muss ConnectionStrings__HeizungskonfiguratorOracle gesetzt sein.");
        }

        optionsBuilder.UseOracle(connectionString);
    }

    public DbSet<CatalogVersion> CatalogVersions => Set<CatalogVersion>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Rule> Rules => Set<Rule>();
    public DbSet<Condition> Conditions => Set<Condition>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<LeadAnswer> LeadAnswers => Set<LeadAnswer>();
    public DbSet<LeadRuleHit> LeadRuleHits => Set<LeadRuleHit>();
    public DbSet<LeadComponent> LeadComponents => Set<LeadComponent>();
    public DbSet<LeadStatusChange> LeadStatusChanges => Set<LeadStatusChange>();
    public DbSet<NotificationAttempt> NotificationAttempts => Set<NotificationAttempt>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureCatalogVersion(modelBuilder);
        ConfigureQuestion(modelBuilder);
        ConfigureAnswerOption(modelBuilder);
        ConfigureRule(modelBuilder);
        ConfigureCondition(modelBuilder);
        ConfigureComponent(modelBuilder);
        ConfigureLead(modelBuilder);
        ConfigureLeadAnswer(modelBuilder);
        ConfigureLeadRuleHit(modelBuilder);
        ConfigureLeadComponent(modelBuilder);
        ConfigureLeadStatusChange(modelBuilder);
        ConfigureNotificationAttempt(modelBuilder);
        ConfigureUser(modelBuilder);
    }

    private static void ConfigureCatalogVersion(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<CatalogVersion>();
        entity.ToTable("CATALOG_VERSIONS");
        entity.HasKey(x => x.Id).HasName("PK_CATALOG_VERSIONS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.VersionNumber).HasColumnType("NUMBER(10)");
        entity.Property(x => x.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
        entity.Property(x => x.PublishedAt).HasColumnType("TIMESTAMP");
        entity.Property(x => x.Comment).HasMaxLength(2000).IsUnicode(false);
        entity.HasIndex(x => x.VersionNumber).IsUnique().HasDatabaseName("UX_CATALOG_VERSION_NO");
        entity.HasOne(x => x.PublishedByUser)
            .WithMany(x => x.PublishedCatalogVersions)
            .HasForeignKey(x => x.PublishedByUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_CV_PUBLISHED_USER");
    }

    private static void ConfigureQuestion(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Question>();
        entity.ToTable("QUESTIONS");
        entity.HasKey(x => x.Id).HasName("PK_QUESTIONS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.QuestionId).HasColumnType("RAW(16)");
        entity.Property(x => x.Key).HasMaxLength(100).IsUnicode(false).IsRequired();
        entity.Property(x => x.Text).HasMaxLength(1000).IsUnicode(false).IsRequired();
        entity.Property(x => x.AnswerType).HasMaxLength(20).IsUnicode(false).IsRequired();
        entity.Property(x => x.HelpText).HasMaxLength(2000).IsUnicode(false);
        entity.Property(x => x.DefaultValue).HasMaxLength(1000).IsUnicode(false);
        entity.Property(x => x.Unit).HasMaxLength(50).IsUnicode(false);
        entity.Property(x => x.Min).HasPrecision(18, 4);
        entity.Property(x => x.Max).HasPrecision(18, 4);
        entity.HasIndex(x => new { x.CatalogVersionId, x.QuestionId }).IsUnique().HasDatabaseName("UX_QUESTION_STABLE_ID");
        entity.HasIndex(x => new { x.CatalogVersionId, x.Key }).IsUnique().HasDatabaseName("UX_QUESTION_KEY");
        entity.HasOne(x => x.CatalogVersion)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.CatalogVersionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_QUESTION_VERSION");
    }

    private static void ConfigureAnswerOption(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AnswerOption>();
        entity.ToTable("ANSWER_OPTIONS");
        entity.HasKey(x => x.Id).HasName("PK_ANSWER_OPTIONS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Text).HasMaxLength(500).IsUnicode(false).IsRequired();
        entity.HasIndex(x => new { x.QuestionRowId, x.Position }).HasDatabaseName("IX_OPTION_QUESTION_POS");
        entity.HasOne(x => x.Question)
            .WithMany(x => x.AnswerOptions)
            .HasForeignKey(x => x.QuestionRowId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_OPTION_QUESTION");
    }

    private static void ConfigureRule(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Rule>();
        entity.ToTable("RULES");
        entity.HasKey(x => x.Id).HasName("PK_RULES");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.RuleId).HasColumnType("RAW(16)");
        entity.Property(x => x.Name).HasMaxLength(200).IsUnicode(false).IsRequired();
        entity.Property(x => x.ActionType).HasMaxLength(50).IsUnicode(false).IsRequired();
        entity.Property(x => x.TargetQuestionId).HasColumnType("RAW(16)");
        entity.Property(x => x.HintText).HasMaxLength(2000).IsUnicode(false);
        entity.HasIndex(x => new { x.CatalogVersionId, x.RuleId }).IsUnique().HasDatabaseName("UX_RULE_STABLE_ID");
        entity.HasOne(x => x.CatalogVersion)
            .WithMany(x => x.Rules)
            .HasForeignKey(x => x.CatalogVersionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_RULE_VERSION");
        entity.HasOne(x => x.Component)
            .WithMany(x => x.Rules)
            .HasForeignKey(x => x.ComponentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_RULE_COMPONENT");
    }

    private static void ConfigureCondition(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Condition>();
        entity.ToTable("CONDITIONS");
        entity.HasKey(x => x.Id).HasName("PK_CONDITIONS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Key).HasMaxLength(100).IsUnicode(false).IsRequired();
        entity.Property(x => x.Operator).HasMaxLength(20).IsUnicode(false).IsRequired();
        entity.Property(x => x.Value).HasMaxLength(1000).IsUnicode(false).IsRequired();
        entity.HasIndex(x => new { x.RuleRowId, x.GroupNumber }).HasDatabaseName("IX_CONDITION_GROUP");
        entity.HasOne(x => x.Rule)
            .WithMany(x => x.Conditions)
            .HasForeignKey(x => x.RuleRowId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_CONDITION_RULE");
    }

    private static void ConfigureComponent(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Component>();
        entity.ToTable("COMPONENTS");
        entity.HasKey(x => x.Id).HasName("PK_COMPONENTS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.ArticleNumber).HasMaxLength(100).IsUnicode(false).IsRequired();
        entity.Property(x => x.Name).HasMaxLength(500).IsUnicode(false).IsRequired();
        entity.Property(x => x.Text).HasMaxLength(2000).IsUnicode(false);
        entity.Property(x => x.Price).HasPrecision(18, 2);
        entity.HasIndex(x => x.ArticleNumber).IsUnique().HasDatabaseName("UX_COMPONENT_ARTICLE");
    }

    private static void ConfigureLead(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Lead>();
        entity.ToTable("LEADS");
        entity.HasKey(x => x.Id).HasName("PK_LEADS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP");
        entity.Property(x => x.FirstName).HasMaxLength(150).IsUnicode(false).IsRequired();
        entity.Property(x => x.LastName).HasMaxLength(150).IsUnicode(false).IsRequired();
        entity.Property(x => x.Email).HasMaxLength(320).IsUnicode(false).IsRequired();
        entity.Property(x => x.Phone).HasMaxLength(50).IsUnicode(false);
        entity.Property(x => x.Street).HasMaxLength(250).IsUnicode(false);
        entity.Property(x => x.PostalCode).HasMaxLength(20).IsUnicode(false);
        entity.Property(x => x.City).HasMaxLength(150).IsUnicode(false);
        entity.Property(x => x.PrivacyConsentAt).HasColumnType("TIMESTAMP");
        entity.Property(x => x.Remarks).HasMaxLength(4000).IsUnicode(false);
        entity.Property(x => x.HeatingSystem).HasMaxLength(200).IsUnicode(false);
        entity.Property(x => x.CostMin).HasPrecision(18, 2);
        entity.Property(x => x.CostMax).HasPrecision(18, 2);
        entity.Property(x => x.Status).HasMaxLength(50).IsUnicode(false).IsRequired();
        entity.Property(x => x.Priority).HasMaxLength(20).IsUnicode(false).IsRequired();
        entity.Property(x => x.LostReason).HasMaxLength(1000).IsUnicode(false);
        entity.Property(x => x.ExistingCustomerId).HasMaxLength(100).IsUnicode(false);
        entity.HasIndex(x => x.CreatedAt).HasDatabaseName("IX_LEAD_CREATED_AT");
        entity.HasIndex(x => x.Status).HasDatabaseName("IX_LEAD_STATUS");
        entity.HasOne(x => x.CatalogVersion)
            .WithMany(x => x.Leads)
            .HasForeignKey(x => x.CatalogVersionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_LEAD_VERSION");
        entity.HasOne(x => x.AssignedUser)
            .WithMany(x => x.AssignedLeads)
            .HasForeignKey(x => x.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_LEAD_ASSIGNED_USER");
    }

    private static void ConfigureLeadAnswer(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LeadAnswer>();
        entity.ToTable("LEAD_ANSWERS");
        entity.HasKey(x => x.Id).HasName("PK_LEAD_ANSWERS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Value).HasMaxLength(2000).IsUnicode(false);
        entity.HasIndex(x => new { x.LeadId, x.QuestionRowId }).IsUnique().HasDatabaseName("UX_LEAD_ANSWER_QUESTION");
        entity.HasOne(x => x.Lead)
            .WithMany(x => x.Answers)
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_ANSWER_LEAD");
        entity.HasOne(x => x.Question)
            .WithMany(x => x.LeadAnswers)
            .HasForeignKey(x => x.QuestionRowId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ANSWER_QUESTION");
    }

    private static void ConfigureLeadRuleHit(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LeadRuleHit>();
        entity.ToTable("LEAD_RULE_HITS");
        entity.HasKey(x => x.Id).HasName("PK_LEAD_RULE_HITS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.HasIndex(x => new { x.LeadId, x.RuleRowId }).IsUnique().HasDatabaseName("UX_LEAD_RULE_HIT");
        entity.HasOne(x => x.Lead)
            .WithMany(x => x.RuleHits)
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_RULE_HIT_LEAD");
        entity.HasOne(x => x.Rule)
            .WithMany(x => x.LeadRuleHits)
            .HasForeignKey(x => x.RuleRowId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_RULE_HIT_RULE");
    }

    private static void ConfigureLeadComponent(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LeadComponent>();
        entity.ToTable("LEAD_COMPONENTS");
        entity.HasKey(x => x.Id).HasName("PK_LEAD_COMPONENTS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Name).HasMaxLength(500).IsUnicode(false).IsRequired();
        entity.Property(x => x.Price).HasPrecision(18, 2);
        entity.HasOne(x => x.Lead)
            .WithMany(x => x.Components)
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_LEAD_COMPONENT_LEAD");
        entity.HasOne(x => x.Component)
            .WithMany(x => x.LeadComponents)
            .HasForeignKey(x => x.ComponentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_LEAD_COMPONENT_ITEM");
    }

    private static void ConfigureLeadStatusChange(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LeadStatusChange>();
        entity.ToTable("LEAD_STATUS_CHANGES");
        entity.HasKey(x => x.Id).HasName("PK_LEAD_STATUS_CHANGES");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.NewStatus).HasMaxLength(50).IsUnicode(false).IsRequired();
        entity.Property(x => x.ChangedAt).HasColumnType("TIMESTAMP");
        entity.HasOne(x => x.Lead)
            .WithMany(x => x.StatusChanges)
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_STATUS_CHANGE_LEAD");
        entity.HasOne(x => x.ChangedByUser)
            .WithMany(x => x.LeadStatusChanges)
            .HasForeignKey(x => x.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_STATUS_CHANGE_USER");
    }

    private static void ConfigureNotificationAttempt(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<NotificationAttempt>();
        entity.ToTable("NOTIFICATION_ATTEMPTS");
        entity.HasKey(x => x.Id).HasName("PK_NOTIFICATION_ATTEMPTS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Channel).HasMaxLength(30).IsUnicode(false).IsRequired();
        entity.Property(x => x.AttemptedAt).HasColumnType("TIMESTAMP");
        entity.Property(x => x.Error).HasMaxLength(2000).IsUnicode(false);
        entity.HasOne(x => x.Lead)
            .WithMany(x => x.NotificationAttempts)
            .HasForeignKey(x => x.LeadId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_NOTIFICATION_LEAD");
        entity.HasOne(x => x.RecipientUser)
            .WithMany(x => x.NotificationAttempts)
            .HasForeignKey(x => x.RecipientUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_NOTIFICATION_USER");
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();
        entity.ToTable("USERS");
        entity.HasKey(x => x.Id).HasName("PK_USERS");
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Name).HasMaxLength(200).IsUnicode(false).IsRequired();
        entity.Property(x => x.Email).HasMaxLength(320).IsUnicode(false).IsRequired();
        entity.Property(x => x.PasswordHash).HasMaxLength(500).IsUnicode(false).IsRequired();
        entity.Property(x => x.Role).HasMaxLength(40).IsUnicode(false).IsRequired();
        entity.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UX_USER_EMAIL");
    }
}
