using BibliotecaApp.Application.Interfaces;
using BibliotecaApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<ILoanService, LoanService>();
        return services;
    }
}
