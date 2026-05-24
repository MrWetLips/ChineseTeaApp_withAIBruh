using ChineseTeaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChineseTeaApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tea> Teas { get; set; }
    public DbSet<TeaCategory> TeaCategories { get; set; }
    public DbSet<BrewingParameters> BrewingParameters { get; set; }
    public DbSet<FlavorTag> FlavorTags { get; set; }
    public DbSet<TeaFlavorTag> TeaFlavorTags { get; set; }
    public DbSet<TeaFact> TeaFacts { get; set; }
    public DbSet<DiaryEntry> DiaryEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Названия таблиц как в PostgreSQL
        modelBuilder.Entity<Tea>().ToTable("teas");
        modelBuilder.Entity<TeaCategory>().ToTable("tea_categories");
        modelBuilder.Entity<BrewingParameters>().ToTable("brewing_parameters");
        modelBuilder.Entity<FlavorTag>().ToTable("flavor_tags");
        modelBuilder.Entity<TeaFlavorTag>().ToTable("tea_flavor_tags");


        // Названия колонок
        modelBuilder.Entity<Tea>(e => {
            e.HasKey(t => t.TeaId);
            e.Property(t => t.TeaId).HasColumnName("tea_id");
            e.Property(t => t.CategoryId).HasColumnName("category_id");
            e.Property(t => t.Name).HasColumnName("name");
            e.Property(t => t.Origin).HasColumnName("origin");
            e.Property(t => t.Description).HasColumnName("description");
            e.Property(t => t.ImageUrl).HasColumnName("image_url");
            e.Property(t => t.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<TeaCategory>(e => {
            e.HasKey(c => c.CategoryId);
            e.Property(c => c.CategoryId).HasColumnName("category_id");
            e.Property(c => c.Name).HasColumnName("name");
        });

        modelBuilder.Entity<BrewingParameters>(e => {
            e.HasKey(b => b.TeaId);
            e.Property(b => b.TeaId).HasColumnName("tea_id");
            e.Property(b => b.Temperature).HasColumnName("temperature");
            e.Property(b => b.BrewTime).HasColumnName("brew_time");
            e.Property(b => b.Infusions).HasColumnName("infusions");
        });

        modelBuilder.Entity<FlavorTag>(e => {
            e.HasKey(f => f.TagId);
            e.Property(f => f.TagId).HasColumnName("tag_id");
            e.Property(f => f.Name).HasColumnName("name");
        });

        // Составной ключ для связующей таблицы
        modelBuilder.Entity<TeaFlavorTag>(e => {
            e.HasKey(tf => new { tf.TeaId, tf.TagId });
            e.Property(tf => tf.TeaId).HasColumnName("tea_id");
            e.Property(tf => tf.TagId).HasColumnName("tag_id");
        });

        // Связи
        modelBuilder.Entity<Tea>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Teas)
            .HasForeignKey(t => t.CategoryId);

        modelBuilder.Entity<Tea>()
            .HasOne(t => t.BrewingParameters)
            .WithOne(b => b.Tea)
            .HasForeignKey<BrewingParameters>(b => b.TeaId);

        modelBuilder.Entity<TeaFlavorTag>()
            .HasOne(tf => tf.Tea)
            .WithMany(t => t.TeaFlavorTags)
            .HasForeignKey(tf => tf.TeaId);

        modelBuilder.Entity<TeaFlavorTag>()
            .HasOne(tf => tf.FlavorTag)
            .WithMany(f => f.TeaFlavorTags)
            .HasForeignKey(tf => tf.TagId);

        modelBuilder.Entity<TeaFact>(e => {
            e.HasKey(f => f.FactId);
            e.Property(f => f.FactId).HasColumnName("fact_id");
            e.Property(f => f.Title).HasColumnName("title");
            e.Property(f => f.Text).HasColumnName("text");
            e.Property(f => f.CreatedAt).HasColumnName("created_at");
            e.ToTable("tea_facts");
        });

        modelBuilder.Entity<DiaryEntry>(e => {
            e.HasKey(d => d.EntryId);
            e.Property(d => d.EntryId).HasColumnName("entry_id");
            e.Property(d => d.UserId).HasColumnName("user_id");
            e.Property(d => d.TeaId).HasColumnName("tea_id");
            e.Property(d => d.TeaName).HasColumnName("tea_name");
            e.Property(d => d.Rating).HasColumnName("rating");
            e.Property(d => d.Temperature).HasColumnName("temperature");
            e.Property(d => d.BrewTime).HasColumnName("brew_time");
            e.Property(d => d.Infusions).HasColumnName("infusions");
            e.Property(d => d.Notes).HasColumnName("notes");
            e.Property(d => d.CreatedAt).HasColumnName("created_at");
            e.ToTable("diary_entries");
        });
    }
}