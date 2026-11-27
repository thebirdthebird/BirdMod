using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BirdMod.BirdModCode.Powers;

public abstract class CounterCallablePower() : BirdModPower
{
    public abstract Task YouGotCalled(PlayerChoiceContext choiceContext, int counterAmt, Creature? owner);
}