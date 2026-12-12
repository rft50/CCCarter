using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;
using Carter.Actions;
using static CardBrowse;

namespace Carter.Cards;

public class GlitzAndGlam : Card, IRegisterable
{

    public int value = 0;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.CarterDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "GlitzAndGlam", "name"]).Localize,
            Art = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Card/glitz_and_glam.png")).Sprite
        });
    }
    
    public override List<CardAction> GetActions(State s, Combat c)
    {
        return [
            new AAttack {
                damage = GetDmg(s, GetEffectValue())
            },
            new AStatus {
                statusAmount = GetEffectValue(),
                targetPlayer = true,
                status = Status.shield
            }
        ];
    }
    public int OnDrawAdd()
    {
        return 1;
    }
    public int OnPlaySet()
    {
        return upgrade == Upgrade.B ? value - 1 : 0;
    }

    public int GetEffectValue()
    {
        return value + (upgrade == Upgrade.A ? 1 : 0);
    }
    public override void OnExitCombat(State s, Combat c)
    {
        value = 0;
    }
    public override void OnDraw(State s, Combat c)
    {
        value += OnDrawAdd();
    }
    public override void AfterWasPlayed(State state, Combat c)
    {
        value = OnPlaySet();
    }
    public override CardData GetData(State state)
    {
        return new CardData
        {
            cost = 1,
            description = upgrade == Upgrade.B ? ModEntry.Instance.Localizations.Localize(["card", "GlitzAndGlam", "descB"], new { dmg = GetDmg(state, GetEffectValue()), sld = GetEffectValue(), drw = OnDrawAdd() }) :
                ModEntry.Instance.Localizations.Localize(["card", "GlitzAndGlam", "desc"], new { dmg = GetDmg(state, GetEffectValue()), sld = GetEffectValue(), drw = OnDrawAdd(), bse = upgrade == Upgrade.A ? 1 : 0 })
        };
    }

}