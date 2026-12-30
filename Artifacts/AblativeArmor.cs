using System.Collections.Generic;
using System.Reflection;
using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Artifacts;

public class AblativeArmor : Artifact, IRegisterable
{
    public static Spr AblateOn, AblateOff;
    public bool activated = false;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        AblateOn = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/AblativeArmor.png")).Sprite;
        AblateOff = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/AblativeArmor_off.png")).Sprite;
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.Common],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "AblativeArmor", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "AblativeArmor", "desc"]).Localize,
            Sprite = AblateOn,
        });
    }

    public override void OnCombatStart(State state, Combat combat)
    {
        activated = false;
    }
    public override void AfterPlayerOverheat(State state, Combat combat)
    {
        if (!activated)
        {
            combat.QueueImmediate(new AHeal
            {
                targetPlayer = true,
                healAmount = 1,
                artifactPulse = Key()
            });
            activated = true;
        }
    }

    public override Spr GetSprite()
    {
        if (activated)
        {
            return AblateOff;
        }
        else
        {
            return AblateOn;
        }
    }
}