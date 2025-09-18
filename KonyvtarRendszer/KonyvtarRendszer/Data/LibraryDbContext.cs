using KonyvtarRendszer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Org.BouncyCastle.Crypto.EC;
using System.Security.Cryptography.X509Certificates;

namespace KonyvtarRendszer.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        public DbSet<Member> Members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>(b =>
            {
                b.ToTable("books");
                b.HasKey(b => b.Id);
                b.HasIndex(b => b.ISBN).IsUnique().HasDatabaseName("IX_Books_ISBN");

                b.Property(b => b.Id).ValueGeneratedOnAdd();
                b.Property(b => b.Title).IsRequired().HasMaxLength(200).HasColumnType("varchar(200)");
                b.Property(b => b.Author).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
                b.Property(b => b.ISBN).HasMaxLength(13).HasColumnType("varchar(13)");
                b.Property(b => b.PublishYear).HasColumnType("int(4)");
                b.Property(b => b.Genre).HasMaxLength(50).HasColumnType("varchar(50)");
                        
                b.Property(b => b.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

                b.Property(b => b.IsAvailable).HasDefaultValue(true);
            });

            modelBuilder.Entity<Member>(m =>
            {
                m.ToTable("members");
                m.HasKey(m => m.Id);
                m.HasIndex(m => m.Name).HasDatabaseName("IX_Members_Name");
                m.HasIndex(m => m.Email).IsUnique().HasDatabaseName("IX_Members_Email");

                m.Property(m => m.Id).ValueGeneratedOnAdd();
                m.Property(m => m.Name).IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
                m.Property(m => m.Email).IsRequired();
                m.Property(m => m.PhoneNumber).HasMaxLength(15).HasColumnType("varchar(15)");

                m.Property(m => m.RegistrationDate).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

                m.Property(m => m.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<Borrowing>(o =>
            {
                o.ToTable("borrowings");
                o.HasKey(o => o.Id);

                o.Property(o => o.Id).ValueGeneratedOnAdd();
                o.Property(o => o.BorrowDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

                o.HasOne(o => o.Book).WithMany().HasForeignKey(o => o.BookId).OnDelete(DeleteBehavior.Restrict);
                o.HasOne(o => o.Member).WithMany(o => o.Borrowings).HasForeignKey(o => o.MemberId).OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
