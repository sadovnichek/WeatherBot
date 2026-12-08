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
                .AddSingleton<ICommand, SetTimeCommand>()
                .AddSingleton<IHelpCommand, HelpCommand>()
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
            await app.RunAsync();

            var bot = app.Services.GetRequiredService<DummyBot>();

            //var handler = app.Services.GetRequiredService<ICommandHandler>();
            //handler.TryGetCommand("/setTime", out var command);
            //var userInfo = new UserInfo() { ChatId = 0, LastMessageTimeUtc = DateTime.UtcNow.ToUnixEpoch() };

            //var reply = await command.Execute(userInfo, ["today", "21:05"]); // add the same record?
            // // setTime today args? 7:30
            // // setTime tomorrow 19:30
            // // setTime weekly 19:30
            //while (reply != null)
            //{
            //    var text = reply.BuildMessage();
            //    Console.WriteLine(text);
            //    reply = reply.Next;
            //}
        }
    }
}