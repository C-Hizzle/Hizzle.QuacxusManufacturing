using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using HizzleShipMod.Cards;
using HizzleShipMod.Artifacts;

namespace HizzleShipMod;

internal sealed class IcarusShip : IRegisterable
{
    private static readonly List<Type> ArtifactTypes = [
        typeof(IcarusCannons),
        typeof(SpecializedRadiators),
    ];

    private static readonly List<Type> CardTypes = [
        typeof (HeatDispersal),
        typeof (DisposableHeaksink),
    ];

    private static readonly List<Type> RegisterableTypes = [
        .. ArtifactTypes,
        .. CardTypes,
    ];

    internal static IShipEntry ShipEntry { get; private set; } = null!;
    internal static IDeckEntry ShipDeck { get; private set; } = null!;

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        ShipDeck = helper.Content.Decks.RegisterDeck("Icarus", new()
        {
            Definition = new() { color = new("e23e3e"), titleColor = Colors.black },
            DefaultCardArt = StableSpr.cards_colorless,
            BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Frame/Icarus_Frame.png")).Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Icarus", "Name"]).Localize,
        });

        ShipEntry = helper.Content.Ships.RegisterShip("Icarus", new()
        {
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Icarus", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Icarus", "desc"]).Localize,
            Ship = new()
            {
                ship = new()
                {
                    hull = 12,
                    hullMax = 12, //maybe 14 if 12 is not enough?
                    shieldMaxBase = 4,
                    parts = [
                        new()
                        {
                            type = PType.wing,
                            skin = helper.Content.Ships.RegisterPart("Icarus_WingLeft", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_WingLeft.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cannon,
                            skin = helper.Content.Ships.RegisterPart("Icarus_CannonLeft", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_Cannon.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.missiles,
                            skin = helper.Content.Ships.RegisterPart("Icarus_Bay", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_Bay.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cockpit,
                            skin = helper.Content.Ships.RegisterPart("Icarus_Cockpit", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_Cockpit.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cannon,
                            skin = helper.Content.Ships.RegisterPart("Icarus_CannonRight", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_Cannon.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.wing,
                            skin = helper.Content.Ships.RegisterPart("Icarus_WingRight", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_WingRight.png")).Sprite
                            }).UniqueName,
                        },
                     ],
                },
                artifacts = [
                    new ShieldPrep(),
                    new IcarusCannons(),
                    new SpecializedRadiators(),
                ],
                cards = [
                    new CannonColorless(),
                    new CannonColorless(),
                    new DodgeColorless(),
                    new BasicShieldColorless(),
                    new DisposableHeaksink(),
                ],
            },
            UnderChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Icarus/Icarus_Chassis.png")).Sprite,
            ExclusiveArtifactTypes = ArtifactTypes.ToHashSet(),
        });

        foreach (var type in RegisterableTypes)
            AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
    }
}