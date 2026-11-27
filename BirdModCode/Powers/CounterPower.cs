using BirdMod.BirdModCode.Powers;
using BirdMod.BirdModCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace BirdMod.BirdModCode.Powers;

public class CounterPower() : BirdModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    // public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override async Task BeforeDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != this.Owner || dealer == null || !props.IsPoweredAttack() && !(cardSource is Omnislice))
            return;
        this.Flash();
        await CreatureCmd.Damage(choiceContext, dealer, (Decimal)this.Amount,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim, this.Owner, (CardModel)null!, (CardPlay)null!);
        /*
        var feather = this.Owner.Player?.GetRelic<TribalFeather>();
        if (feather != null)
        {
            // i created a function in the relic just to brute force this interaction
            await feather.Called(choiceContext);
        }
        var ritual = this.Owner.Player?.GetRelic<RitualFeather>();
        if (ritual != null)
        {
            await ritual.Called(choiceContext);
        }
        */
        var callablePowers = Applier?.Powers.OfType<CounterCallablePower>().ToList();
        if (callablePowers != null) foreach(var p in callablePowers) { await p.YouGotCalled(choiceContext, this.Amount, this.Owner); }
        if (Owner.HasPower<BracingPower>())
        {
            await PowerCmd.Decrement(Owner.GetPower<BracingPower>()!);
        }
        else
        {
            await PowerCmd.Remove((PowerModel)this);
        }
    }
}