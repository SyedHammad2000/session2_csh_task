// // using Microsoft.EntityFrameworkCore;
// // using Microsoft.EntityFrameworkCore.Design;

// // public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
// // {
// //     public AppDbContext CreateDbContext(string[] args)
// //     {
// //         var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

// //         var connectionString =
// //             "server=127.0.0.1;port=3306;database=BookDb;user=dev;password=1234";

// //         optionsBuilder.UseMySql(
// //             connectionString,
// //             ServerVersion.AutoDetect(connectionString));

// //         return new AppDbContext(optionsBuilder.Options);
// //     }
// // }
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Design;

// public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
// {
//     public AppDbContext CreateDbContext(string[] args)
//     {
//         var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

//         var connectionString =
//             "Host=127.0.0.1;Port=5432;Database=BookDb;Username=postgres;Password=1234";

//         optionsBuilder.UseNpgsql(connectionString);

//         return new AppDbContext(optionsBuilder.Options);
//     }
// }

