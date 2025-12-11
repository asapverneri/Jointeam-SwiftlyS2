using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Commands;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.Plugins;

namespace Jointeam;

[PluginMetadata(Id = "Jointeam", Version = "1.0.1", Name = "Jointeam", Author = "verneri", Description = "Join teams easily via commands")]
public partial class Jointeam(ISwiftlyCore core) : BasePlugin(core) {

    private PluginConfig _config = null!;

    public override void Load(bool hotReload)
    {

        const string ConfigFileName = "config.jsonc";
        const string ConfigSection = "Jointeam";
        Core.Configuration
            .InitializeJsonWithModel<PluginConfig>(ConfigFileName, ConfigSection)
            .Configure(cfg => cfg.AddJsonFile(
                Core.Configuration.GetConfigPath(ConfigFileName),
                optional: false,
                reloadOnChange: true));

        ServiceCollection services = new();
        services.AddSwiftly(Core)
            .AddOptionsWithValidateOnStart<PluginConfig>()
            .BindConfiguration(ConfigSection);
        var provider = services.BuildServiceProvider();
        _config = provider.GetRequiredService<IOptions<PluginConfig>>().Value;

        Core.GameEvent.HookPost<EventPlayerConnectFull>(OnPlayerConnectFull);

        Core.Command.RegisterCommand($"{_config.SpecCommand}", OnSpecCommand);
        Core.Command.RegisterCommand($"{_config.Ctcommand}", OnCTCommand);
        Core.Command.RegisterCommand($"{_config.TerroristCommand}", OnTCommand);
    }

    public override void Unload() {

        Core.Command.UnregisterCommand($"{_config.SpecCommand}");
        Core.Command.UnregisterCommand($"{_config.Ctcommand}");
        Core.Command.UnregisterCommand($"{_config.TerroristCommand}");
    }

    public void OnSpecCommand(ICommandContext context)
    {
        var player = context.Sender;
        if (player == null)
            return;

        if (player.Controller.TeamNum == 1)
        {
            context.Reply(Core.Localizer["already.inteam", Team.Spectator]);
            return;
        }

        if (player.Controller.PawnIsAlive)
        {
            player.Pawn?.CommitSuicide(false, true);
            player.ChangeTeam(Team.Spectator);
            context.Reply(Core.Localizer["moved.spec", Team.Spectator]);
        }
        else
        {
            player.ChangeTeam(Team.Spectator);
            context.Reply(Core.Localizer["moved.spec", Team.Spectator]);
        }

    }

    public void OnCTCommand(ICommandContext context)
    {
        var player = context.Sender;
        if (player == null)
            return;

        if (player.Controller.TeamNum == 3)
        {
            context.Reply(Core.Localizer["already.inteam", Team.CT]);
            return;
        }

        if (player.Controller.PawnIsAlive)
        {
            player.Pawn?.CommitSuicide(false, true);
            player.ChangeTeam(Team.CT);
            context.Reply(Core.Localizer["moved.ct", Team.CT]);
        }
        else
        {
            player.ChangeTeam(Team.CT);
            context.Reply(Core.Localizer["moved.ct", Team.CT]);
        }

    }

    public void OnTCommand(ICommandContext context)
    {
        var player = context.Sender;
        if (player == null)
            return;

        if (player.Controller.TeamNum == 2)
        {
            context.Reply(Core.Localizer["already.inteam", Team.T]);
            return;
        }

        if (player.Controller.PawnIsAlive)
        {
            player.Pawn?.CommitSuicide(false, true);
            player.ChangeTeam(Team.T);
            context.Reply(Core.Localizer["moved.t", Team.T]);
        }
        else
        {
            player.ChangeTeam(Team.T);
            context.Reply(Core.Localizer["moved.t", Team.T]);
        }

    }
    public HookResult OnPlayerConnectFull(EventPlayerConnectFull @event)
    {
        if(!_config.AutoJoin)
            return HookResult.Continue;
        if (@event == null)
            return HookResult.Continue;
        var player = @event.Accessor.GetPlayer("userid");
        if (player == null || !player.IsValid)
            return HookResult.Continue;

        Core.Scheduler.DelayBySeconds(2, () => {

            int teamnro = _config.AutoJoinTeam;
            player.ChangeTeam((Team)teamnro);
            if (_config.RespawnAfterJoin)
            {
                player.Respawn();
            }
        });

        return HookResult.Continue;
    }


} 