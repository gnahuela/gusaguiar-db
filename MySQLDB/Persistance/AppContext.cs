using Microsoft.EntityFrameworkCore;
using MySQLDB.Entities;

namespace MySQLDB.Persistance
{
    public class CDotsContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<TrackLog> TrackLogs { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductItem> ProductItems { get; set; }

        public DbSet<UserProduct> UserProducts { get; set; }

        public DbSet<UserProductItem> UserProductItems { get; set; }

        public DbSet<UserEmail> UserEmails { get; set; }

        public DbSet<TrackEmail> TrackEmails { get; set; }

        public DbSet<Subscription> Subscriptions { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<CommentVote> CommentVotes { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<SocialExperimentEmail> SocialExperimentEmails { get; set; }

        public DbSet<OracleReading> OracleReadings { get; set; }

        public DbSet<EmailStep> EmailSteps { get; set; }

        public DbSet<ForumTopic> ForumTopics { get; set; }

        public DbSet<ForumTopicImage> ForumTopicImages { get; set; }

        public DbSet<ForumTopicKeyword> ForumTopicKeywords { get; set; }

        public DbSet<ForumTopicVote> ForumTopicVotes { get; set; }

        #region Es

        public DbSet<EsProduct> EsProducts { get; set; }

        public DbSet<EsProductItem> EsProductItems { get; set; }

        #endregion

        public CDotsContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("Server=localhost;Database=gusaguiar;Uid=admin;Pwd=CDots8013.;");

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(l => l.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(l => l.Username)
                .IsUnique();

            modelBuilder.Entity<UserProductItem>()
                .HasIndex(upi => new { upi.UserId, upi.ProductItemId })
                .IsUnique();

            modelBuilder.Entity<UserProduct>()
                .HasIndex(upi => new { upi.UserId, upi.ProductId })
                .IsUnique();

            modelBuilder.Entity<UserEmail>()
                .HasIndex(upi => new { upi.UserId, upi.Step, upi.Code })
                .IsUnique();

            modelBuilder.Entity<CommentVote>()
                .HasIndex(cv => new { cv.UserId, cv.CommentId })
                .IsUnique();

            // Índice recomendado en Comment
            modelBuilder.Entity<Comment>()
                .HasIndex(c => new { c.ThreadId, c.IsDeleted })
                .HasDatabaseName("idx_comment_thread_deleted");

            // ProductItem: orden y recursos flexibles en JSON
            modelBuilder.Entity<ProductItem>(entity =>
            {
                entity.Property(e => e.SortOrder)
                    .HasDefaultValue(0);

                entity.Property(e => e.AssetsJson)
                    .HasColumnType("json");
            });

            // ForumTopic
            modelBuilder.Entity<ForumTopic>(entity =>
            {
                entity.Property(e => e.Category).HasDefaultValue("General");
                entity.Property(e => e.ContextType).HasDefaultValue("general");
                entity.Property(e => e.Upvotes).HasDefaultValue(1);
                entity.Property(e => e.Downvotes).HasDefaultValue(0);
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
                entity.Property(e => e.IsHidden).HasDefaultValue(false);

                entity.HasIndex(e => new { e.Category, e.IsDeleted, e.IsHidden })
                    .HasDatabaseName("idx_forum_category");

                entity.HasIndex(e => new { e.ContextType, e.ContextId, e.IsDeleted })
                    .HasDatabaseName("idx_forum_context");

                // Si usas EF Core 7 o superior, puedes agregar .IsDescending() al final
                entity.HasIndex(e => e.CreatedAt)
                    .IsDescending()
                    .HasDatabaseName("idx_forum_created");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ForumTopicImage
            modelBuilder.Entity<ForumTopicImage>(entity =>
            {
                entity.Property(e => e.SortOrder).HasDefaultValue((byte)0);

                entity.HasOne(e => e.ForumTopic)
                    .WithMany(t => t.Images)
                    .HasForeignKey(e => e.ForumTopicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ForumTopicKeyword
            modelBuilder.Entity<ForumTopicKeyword>(entity =>
            {
                entity.HasIndex(e => e.Keyword)
                    .HasDatabaseName("idx_forum_keyword");

                entity.HasOne(e => e.ForumTopic)
                    .WithMany(t => t.Keywords)
                    .HasForeignKey(e => e.ForumTopicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ForumTopicVote
            modelBuilder.Entity<ForumTopicVote>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.ForumTopicId })
                    .IsUnique()
                    .HasDatabaseName("uq_user_topic_vote");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ForumTopic)
                    .WithMany(t => t.Votes)
                    .HasForeignKey(e => e.ForumTopicId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable(t => t.HasCheckConstraint("chk_forum_vote_type", "`VoteType` IN (-1, 1)"));
            });

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var entity = modelBuilder.Entity(entityType.ClrType);

                var dateProperties = entityType.ClrType
                    .GetProperties()
                    .Where(p => p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?));

                foreach (var prop in dateProperties)
                {
                    entity
                        .Property(prop.Name)
                        .HasColumnType("DATETIME");

                    if (prop.Name == "CreatedAt")
                    {
                        entity
                            .Property(prop.Name)
                            .HasDefaultValueSql("CURRENT_TIMESTAMP");
                    }
                }
            }

            new EntitiesSeeder(this, modelBuilder).SeedData();
        }
    }
}