using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Author>().HasData(
        new Author { AuthorId = 1, Name = "J. K. Rowling" },
        new Author { AuthorId = 2, Name = "George R. R. Martin" },
        new Author { AuthorId = 3, Name = "Stephen King" }
    );
}

    
}