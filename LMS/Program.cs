using LMS.Data;
using LMS.Models;
using LMS.Services.Categories;
using LMS.Services.Auth;
using LMS.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using LMS.Services.Courses;
using LMS.Services.Instructors;

namespace LMS;

public class Program
{
    public static async Task Main(string[] args)
    {


        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<ICategoryService, CategoryService>();

        builder.Services.AddScoped<ICourseService, CourseService>();
        
        builder.Services.AddScoped<IAuthService, AuthService>();

        builder.Services.AddScoped<IInstructorDirectoryService,InstructorDirectoryService>();

        builder.Services.AddScoped<IAdminProvisioningService, AdminProvisioningService>();

        builder.Services.AddIdentity<ApplicationUser, IdentityRole<long>>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 12;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.AllowedForNewUsers = true;
        })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();


        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };

            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });


        builder.Services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
        });


        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (args.Length > 0 && args[0] == "--provision-admin")
        {
            if (args.Length != 2 || string.IsNullOrWhiteSpace(args[1]))
            {
                Console.Error.WriteLine(
                    "Usage: dotnet run -- --provision-admin <registered-email>");
                Environment.ExitCode = 2;
                return;
            }

            Environment.ExitCode =
                await RunAdminProvisioningAsync(app.Services, args[1]);
            return;
        }

        if (args.Length > 0 && args[0] == "--provision-instructor")
        {
            if (args.Length != 2 || string.IsNullOrWhiteSpace(args[1]))
            {
                Console.Error.WriteLine(
                    "Usage: dotnet run -- --provision-instructor <registered-email>");
                Environment.ExitCode = 2;
                return;
            }

            Environment.ExitCode =
                await RunInstructorProvisioningAsync(app.Services, args[1]);
            return;
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ApiExceptionMiddleware>();

        app.UseHttpsRedirection();

        app.UseAuthentication();


        app.UseAuthorization();

        

        app.MapControllers();

        app.Run();
    }

   

    private static async Task<int> RunAdminProvisioningAsync(
    IServiceProvider services,
    string email)
    {
        Console.Write(
            $"Promote '{email}' to Admin? Type YES to continue: ");

        if (!string.Equals(Console.ReadLine(), "YES", StringComparison.Ordinal))
        {
            Console.WriteLine("Admin provisioning cancelled.");
            return 0;
        }

        await using var scope = services.CreateAsyncScope();

        var provisioner = scope.ServiceProvider
            .GetRequiredService<IAdminProvisioningService>();

        var result = await provisioner.PromoteExistingUserToAdminAsync(email);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine(error.Description);
            }

            return 1;
        }

        Console.WriteLine($"Admin role is now assigned to '{email}'.");
        return 0;
    }

    private static async Task<int> RunInstructorProvisioningAsync(
    IServiceProvider services,
    string email)
    {
        Console.Write(
            $"Promote '{email}' to Instructor? Type YES to continue: ");

        if (!string.Equals(Console.ReadLine(), "YES", StringComparison.Ordinal))
        {
            Console.WriteLine("Instructor provisioning cancelled.");
            return 0;
        }

        await using var scope = services.CreateAsyncScope();

        var provisioner = scope.ServiceProvider
            .GetRequiredService<IAdminProvisioningService>();

        var result = await provisioner.PromoteExistingUserToInstructorAsync(email);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine(error.Description);
            }

            return 1;
        }

        Console.WriteLine($"Instructor role is now assigned to '{email}'.");
        return 0;
    }
}

