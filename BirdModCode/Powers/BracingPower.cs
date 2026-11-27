using BirdMod.BirdModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BirdMod.BirdModCode.Powers;


public class BracingPower() : BirdModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    // The MegaCrit Special: This power doesn't actually do anything. The Counter power just checks for it, and if it's there,
    // decreases it instead of removing Counter.
}