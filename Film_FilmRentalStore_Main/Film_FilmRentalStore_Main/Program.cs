

using System.Text;
using AutoMapper;
using Film_FilmRentalStore.Repositories.FilmR;
using Film_FilmRentalStore_Main.MappingProfile;
using Film_FilmRentalStore_Main.Middleware;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.ActorR;
using Film_FilmRentalStore_Main.Repositories.CustomerR;
using Film_FilmRentalStore_Main.Repositories.InventoryR;
using Film_FilmRentalStore_Main.Repositories.PaymentR;
using Film_FilmRentalStore_Main.Repositories.RentalR;
using Film_FilmRentalStore_Main.Repositories.StoreR;
using Film_FilmRentalStore_Main.Repositories.StaffR;
//using Film_FilmRentalStore_Main.Repositories.FilmR;
using Film_FilmRentalStore_Main.Repositories.UserR;
using Film_FilmRentalStore_Main.Validation;
using Film_FilmRentalStore_Main.Validation;
using FluentValidation;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace Film_FilmRentalStore_Main
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;

            // Add services to the container.
            builder.Services.AddSession();
            builder.Services.AddRazorPages();
            builder.Services.AddHttpClient();
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddScoped<Film_FilmRentalStore_Main.Middleware.TokenGenerator>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var jwtSettings = builder.Configuration.GetSection("Jwt");
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
                };
            });
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var connectionString = builder.Configuration.GetConnectionString("MyDBConnection");
  
            builder.Services.AddValidatorsFromAssemblyContaining<StaffValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<ActorDTOValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<FilmDTOValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<UserDTOValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<InventoryDTOValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<StoreValidator>();

            builder.Services.AddScoped<IActorRepository, ActorRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
            builder.Services.AddScoped<IStoreRepository, StoreRepository>();
            builder.Services.AddScoped<IStaffRepository, StaffRepository>();
            builder.Services.AddValidatorsFromAssemblyContaining<PaymentDTOValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<RentalDTOValidator>();

            builder.Services.AddScoped<IRentalRepository, RentalRepository>();
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IFilmRepository, FilmRepository>();
            builder.Services.AddValidatorsFromAssemblyContaining<FilmDTOValidator>();



            builder.Services.AddDbContext<FilmRentalStoreDatabaseContext>(options => options.UseSqlServer(connectionString));
            //repo
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

            builder.Services.AddSwaggerGen(c =>

            {

                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme

                {

                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",

                    Name = "Authorization",

                    In = ParameterLocation.Header,

                    Type = SecuritySchemeType.ApiKey,

                    Scheme = "Bearer"

                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement

        {

            {

                new OpenApiSecurityScheme

                {

                    Reference = new OpenApiReference

                    {

                        Type = ReferenceType.SecurityScheme,

                        Id = "Bearer"

                    }

                },

                new string[] { }
            

            }
            //services for repositories
            

        });

            });

            // create mapper configuration and passing it to the mapper profile
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile1());
            });

            //create Imapper instance and pass the mapperconfig to it
            IMapper mapper = mapperConfig.CreateMapper();

            //register the mapper instance to the service container
            builder.Services.AddSingleton(mapper);

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles();
            app.UseMiddleware<ErrorHandlingMiddleware>();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRouting();
            app.UseSession();
            app.MapControllers();
            app.MapRazorPages();

            app.Run();
        }
    }
}
