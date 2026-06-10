using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RandomPicker.Core.Abstractions;
using RandomPicker.Core.Configuration;
using RandomPicker.Core.Presentation;
using RandomPicker.Core.Services;
using RandomPicker.Core.Strategies;
using RandomPicker.Core.Strategies.Animation;
using RandomPicker.Core.Strategies.Selection;
using RandomPicker.Infrastructure.Persistence;
using RandomPicker.Infrastructure.Providers;

namespace RandomPicker.App;

static class Program
{
    private static readonly IReadOnlySet<string> KnownSelectionStrategies =
        new HashSet<string> { "Random", "RoundRobin" };

    private static readonly IReadOnlySet<string> KnownAnimationStrategies =
        new HashSet<string> { "SlotMachine", "Race" };

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((ctx, services) =>
            {
                services.Configure<AppSettings>(ctx.Configuration.GetSection("App"));

                services.AddSingleton<IRandomProvider, SystemRandomProvider>();
                services.AddSingleton<IClock, SystemClock>();
                services.AddSingleton<IItemRepository, JsonItemRepository>();

                // Keyed strategy registrations — each is a singleton
                services.AddKeyedSingleton<ISelectionStrategy, RandomSelectionStrategy>("Random");
                services.AddKeyedSingleton<ISelectionStrategy, RoundRobinSelectionStrategy>("RoundRobin");

                services.AddKeyedSingleton<IAnimationStrategy, SlotMachineAnimationStrategy>("SlotMachine");
                services.AddKeyedSingleton<IAnimationStrategy, RaceAnimationStrategy>("Race");

                // StrategySelector builds a dictionary of all keyed singletons and tracks the active one.
                // The initial selection comes from appsettings.json, but the user can change it at runtime.
                services.AddSingleton<IStrategySelector<ISelectionStrategy>>(sp =>
                {
                    var initial = sp.GetRequiredService<IOptions<AppSettings>>().Value.SelectionStrategy;
                    return new StrategySelector<ISelectionStrategy>(
                        new Dictionary<string, ISelectionStrategy>
                        {
                            ["Random"]     = sp.GetRequiredKeyedService<ISelectionStrategy>("Random"),
                            ["RoundRobin"] = sp.GetRequiredKeyedService<ISelectionStrategy>("RoundRobin"),
                        }, initial);
                });

                services.AddSingleton<IStrategySelector<IAnimationStrategy>>(sp =>
                {
                    var initial = sp.GetRequiredService<IOptions<AppSettings>>().Value.AnimationStrategy;
                    return new StrategySelector<IAnimationStrategy>(
                        new Dictionary<string, IAnimationStrategy>
                        {
                            ["SlotMachine"] = sp.GetRequiredKeyedService<IAnimationStrategy>("SlotMachine"),
                            ["Race"]        = sp.GetRequiredKeyedService<IAnimationStrategy>("Race"),
                        }, initial);
                });

                services.AddSingleton<IPickerService, PickerService>();
                services.AddSingleton<PickerPresenter>();
                services.AddSingleton<MainForm>();
            })
            .Build();

        var settings = host.Services.GetRequiredService<IOptions<AppSettings>>().Value;
        var validation = AppSettingsValidator.Validate(settings, KnownSelectionStrategies, KnownAnimationStrategies);
        if (validation.IsFailure)
        {
            MessageBox.Show(validation.Error, "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(host.Services.GetRequiredService<MainForm>());
    }
}
