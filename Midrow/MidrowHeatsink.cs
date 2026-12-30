using System.Collections.Generic;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Midrow;

internal sealed class MidrowHeatsink : StuffBase
{
    private static Spr MidSink, MidSinkIcon;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        MidSink = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Midrow/MidrowHeatsink.png")).Sprite;
        MidSinkIcon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Icons/Heatsink_Icon.png")).Sprite;
    }
    public override List<Tooltip> GetTooltips()
    {
        return [new GlossaryTooltip("{HizzleShipMod.Instance.Package.Manifest.UniqueName}::Midrow::MidrowHeatsink")
            {
                Icon = MidSinkIcon,
                TitleColor = Colors.midrow,
                Title = ModEntry.Instance.Localizations.Localize(["midrow", "MidrowHeatsink", "name"]),
                Description = ModEntry.Instance.Localizations.Localize(["midrow", "MidrowHeatsink", "desc"])
            }];
    }

    public override double GetWiggleAmount()
    {
        return 1.0;
    }
    public override double GetWiggleRate()
    {
        return 1.0;
    }
    public override Spr? GetIcon()
    {
        return MidSinkIcon;
    }
    public override void Render(G g, Vec v)
    {
        DrawWithHilight(g, MidSink, v + GetOffset(g), Mutil.Rand((double)x + 0.1) > 0.5, Mutil.Rand((double)x + 0.2) > 0.5);
        Glow.Draw(v + GetOffset(g) + new Vec(4, 15), 25.0, new Color("ffbe65"));
        Glow.Draw(v + GetOffset(g) + new Vec(12, 15), 25.0, new Color("ffbe65"));
    }
}