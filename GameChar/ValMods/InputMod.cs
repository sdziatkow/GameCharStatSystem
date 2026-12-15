using System;
using GameChar.ValNames;
using GameChar.Vals;
namespace GameChar.ValMods;

public readonly struct InputMod
{
    public readonly ValName OnVal;
    public readonly ValSubType OnSubVal;
    public readonly ModType Affect;
    public readonly double AffectVal;

    public InputMod(ValName onVal, ValSubType onSubVal, ModType affect, double val)
    {
        if (onVal.Group.ValSubSet == ValSubSet.Regenerating && onSubVal == ValSubType.Current)
        {
            throw new ArgumentException(
                "InputMod can not be created - "
                + $"Values that regerate can not have their ValSubSet[{ValSubType.Current}] modded."
            );
        }
        if (!onVal.Group.ValSubSet.SubTypes.Contains(onSubVal))
        {
            throw new ArgumentException(
                "InputMod can not be created - "
                +$"ValName[{onVal}] of ValGroup[{onVal.Group}] does not have a SubVal[{onSubVal}]."
            );
        }
        if (affect == ModType.Mult && (val < -1.0 || val > 1.0)) throw new ArgumentException(
            "InputMod can not be created - "
            + $"A mod of ModType[{affect}] must have a value between -1.0 and 1.0 inclusive."
        );
        if (val == 0.0000) throw new ArgumentException(
            "InputMod can not be created - An input mod's value must not equal zero."
        );
        OnVal = onVal;
        OnSubVal = onSubVal;
        Affect = affect;
        AffectVal = val;
    }
}