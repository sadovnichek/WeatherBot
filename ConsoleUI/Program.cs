using BotInfrastructure;
using BotInfrastructure.Database;
using System.Globalization;
using WeatherBotDomain.Commands;
using WeatherBotDomain.OpenMeteo;
using WeatherBotDomain.Services;
using Microsoft.Extensions.DependencyInjection;
using WeatherBotDomain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BotInfrastructure.Extensions;
using BotInfrastructure.Abstractions;
using Microsoft.Extensions.Hosting;

namespace ConsoleUI
{
    public class Program
    {
        public static async Task Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            var builder = Host.CreateApplicationBuilder();

            builder.Services
                .AddSingleton<IWeatherService, WeatherService>()
                .AddSingleton<IPrecipitationService, PrecipitationService>()
                .AddSingleton<IWeatherApiClient, WeatherApiClient>()
                .AddSingleton<IWeatherApiController, OpenMeteoController>()
                .AddSingleton<ICityResolverService, CityResolverService>()
                .AddSingleton<ICommand, StartCommand>()
                .AddSingleton<ICommand, TodayCommand>()
                .AddSingleton<ICommand, TomorrowCommand>()
                .AddSingleton<ICommand, HourlyCommand>()
                .AddSingleton<ICommand, DaytimeCommand>()
                .AddSingleton<ICommand, WeeklyCommand>()
                .AddSingleton<ICommand, SetDefaultCityCommand>()
                .AddSingleton<SetTimeCommand>()
                .AddSingleton<HelpCommand>()
                .AddSingleton<RemoveTimeCommand>()
                .AddSingleton<ICommandHandler, CommandHandler>()
                .AddSingleton<IUserService, UserService>()
                .AddSingleton<ICoordinateResolver, CoordinateResolver>()
                .AddSingleton<IJobController, JobController>()
                .AddSingleton<IBot, DummyBot>()
                .AddSingleton<DummyBot>()
                .AddLogging(builder => builder.AddConsole())
                .AddSingleton(s =>
                {
                    var handler = new HttpClientHandler();
                    return new HttpClient(handler)
                    {
                        BaseAddress = new Uri("https://api.open-meteo.com/v1/forecast")
                    };
                })
                .AddDbContext<AppDbContext>(options =>
                {
                    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WeatherBotStorage", "wb.db");
                    options.UseSqlite($"Data Source = {path}");
                })
                .AddHostedService<JobRunner>()
                .BuildServiceProvider();

            var app = builder.Build();
            var handler = app.Services.GetRequiredService<ICommandHandler>();
            handler.RegisterCommand(app.Services.GetRequiredService<HelpCommand>());
            handler.RegisterCommand(app.Services.GetRequiredService<SetTimeCommand>());
            handler.RegisterCommand(app.Services.GetRequiredService<RemoveTimeCommand>());
            
            handler.TryGetCommand("/removeTime", out var command);
            var userInfo = new UserInfo() { ChatId = 0, LastMessageTimeUtc = DateTime.UtcNow.ToUnixEpoch() };

            var reply = await command.Execute(userInfo, ["tomorrow"]); // add the same record with different time?

            while (reply != null)
            {
                var text = reply.BuildMessage();
                Console.WriteLine(text);
                reply = reply.Next;
            }

            await app.RunAsync();
        }
    }
}