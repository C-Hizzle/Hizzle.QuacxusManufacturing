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
    }
}