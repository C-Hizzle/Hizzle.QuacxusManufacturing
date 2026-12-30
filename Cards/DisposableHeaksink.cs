using System.Collections.Generic;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;
using HizzleShipMod.Midrow;

namespace HizzleShipMod.Cards;

internal sealed class DisposableHeaksink : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = IcarusShip.ShipDeck.Deck,
                rarity = Rarity.common,
                dontOffer = true,
            },
            Art = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cards/HeatSink.png")).Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "DisposableHeatsink", "name"]).Localize,
        });
    }

    public override List<CardAction> GetActions(State s, Combat c)
    {
        return new List<CardAction>
        {
            new AStatus
            {
                targetPlayer = true,
                status = Status.heat,
                statusAmount = -3
            },
            new ASpawn
            {
                thing = new MidrowHeatsink
                {
                    yAnimation = 0.0,
                    targetPlayer = false,
                }
            }
        };
    }

    public override CardData GetData(State state)
    {
        return new() { cost = 0, retain = true, temporary = true, exhaust = true };
    }
}