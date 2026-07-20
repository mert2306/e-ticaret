using Microsoft.Extensions.DependencyInjection;

namespace Enes_eTicaret.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        
        services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, Services.EmailService>();
        
        services.AddScoped<Abstract.IUserService, Concrete.UserService>();
        services.AddScoped<Abstract.ITeklifService, Concrete.TeklifService>();
        services.AddScoped<Abstract.ICustomerService, Concrete.CustomerService>();
        services.AddScoped<Abstract.IFinanceService, Concrete.FinanceService>();
        services.AddScoped<Abstract.IUrunService, Concrete.UrunService>();
        services.AddScoped<Abstract.IUrunKategoriService, Concrete.UrunKategoriService>();
        services.AddScoped<Abstract.IUrunMarkaService, Concrete.UrunMarkaService>();
        
        services.AddHttpContextAccessor();
        services.AddScoped<Abstract.ICartSessionService, Concrete.CartSessionService>();
        services.AddScoped<Abstract.ISepetService, Concrete.SepetService>();
        services.AddScoped<Abstract.IFavoriService, Concrete.FavoriService>();
        services.AddScoped<Abstract.IOrderService, Concrete.OrderService>();
        
        return services;
    }
}
