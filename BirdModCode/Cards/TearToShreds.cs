using BaseLib.Utils;
using BirdMod.BirdModCode.Cards;
using BirdMod.BirdModCode.Extensions;
using BirdMod.BirdModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BirdMod.BirdModCode.Cards;

public class TearToShreds() : BirdModCard(1,
    CardType.Attack, CardRarity.Ancient,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4, ValueProp.Move),
        new HitCountVar(4),
        // new PowerVar<DarkShacklesPower>(9m)
        new PowerVar<CounterAllPower>(10m)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => IsInCombat 
        ?
        [
            HoverTipFactory.FromPower<StrengthPower>()
        ] :
    [
        new HoverTip(new LocString("cards", "BIRDMOD-TEAR_TO_SHREDS.flavor")),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    public override async Task SuperPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play, Creature oc)
    {
        if (play != null)
            if (play.Target == null)
                return;
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .WithHitFx("vfx/vfx_attack_slash")
            .HelpTheCmd(oc, play, this, Owner)
            .WithHitCount(DynamicVars.HitCount.IntValue)
            .Execute(choiceContext);
        await PowerCmd.Apply<CounterAllPower>(choiceContext, oc, base.DynamicVars["CounterAllPower"].BaseValue, oc, this);
        // await PowerCmd.Apply<TearToShredsPower>(choiceContext, play?.Target  == null ? oc.CombatState.GetOpponentsOf(oc) : [play.Target], this.DynamicVars["DarkShacklesPower"].BaseValue, oc, (CardModel)this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        // base.DynamicVars.HitCount.UpgradeValueBy(3m);
        // base.DynamicVars["DarkShacklesPower"].UpgradeValueBy(6m);
        base.DynamicVars["CounterAllPower"].UpgradeValueBy(6m);
    }
}