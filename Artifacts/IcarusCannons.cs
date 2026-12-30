using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace HizzleShipMod.Artifacts;

public class IcarusCannons : Artifact, IRegisterable
{
    public int count;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.EventOnly],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "IcarusCannons", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "IcarusCannons", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/IcarusCannons.png")).Sprite
        });
    }

    public override void OnPlayerAttack(State state, Combat combat)
    {
        count++;
        if (count == 2)
        {
            combat.QueueImmediate(new AStatus
            {
                targetPlayer = true,
                status = Status.heat,
                statusAmount = 1,
                artifactPulse = Key()
            });
            count = 0;
        }
    }
    public override void OnCombatStart(State state, Combat combat)
    {
        combat.Queue(new AAddCard
        {
            card = new HeatDispersal(),
            destination = CardDestination.Hand
        });
    }
    public override List<Tooltip>? GetExtraTooltips()
    {
        return new List<Tooltip>
        {
            new TTCard
            {
                card = new HeatDispersal()
            }
        };
    }
}