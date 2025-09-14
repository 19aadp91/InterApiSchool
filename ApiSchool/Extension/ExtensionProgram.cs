using DataBases.Models;
using Domain.Services.Loguin.BusinessLogic;
using Domain.Services.Usuarios.BusinessLogic;
using Infrastructure.Utils.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace ApiSchool.Extension
{
    public static class ExtensionProgram
    {
        public static IServiceCollection ConfiguringControllers(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            return services;
        }

        public static IServiceCollection ConfiguringCors(this IServiceCollection services)
        {
            services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
            {
                builder.WithOrigins("*")
                .WithMethods("*")
                .WithHeaders("*");
            }));
            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddDbContext<SchooldbContext>(options => options.UseMySql("server=localhost;database=schooldb;user id=root;password=12345", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.3.0-mysql")));
            services.AddScoped<IUnitOfWork<SchooldbContext>, UnitOfWork<SchooldbContext>>();
            services.AddScoped<IUsuariosServices, UsuariosServices>();
            services.AddScoped<ILogInServices, LogInServices>();

            return services;
        }
    }
}
