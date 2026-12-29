using System.Collections.Generic;
using System.Reflection;
using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Artifacts;

public class SpecializedRadiators : Artifact, IRegisterable
{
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
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "SpecializedRadiators", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "SpecializedRadiators", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/SpecializedRadiators.png")).Sprite
        });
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