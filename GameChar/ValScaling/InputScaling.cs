using System;
using GameChar.ValNames;
using GameChar.Vals;
namespace GameChar.ValScaling;

/// <summary>
///     For validating and passing scaling data into a GCDat object.
/// </summary>
public class InputScaling
{
    public readonly ValName ForValName;
    public readonly ValSubType ForSubVal;
    public readonly ValName SrcName;
    public readonly ValSubType SrcSubVal;
    public readonly double Mult;

    public InputScaling(
        ValName forValName,
        ValSubType forSubVal,
        ValName srcName,
        ValSubType srcSubVal,
        double mult
    )
    {
        if (forValName == srcName) throw new ArgumentException(
            "Input Scaling can not be created - A value can not scale with itself."
        );
        if (!forValName.Group.ValSubSet.SubTypes.Contains(forSubVal)) throw new ArgumentException(
            "Input Scaling can not be created - "
            + $"ValName[{forValName}] of ValGroup[{forValName.Group}] "
            + $"does not have sub-value: {forSubVal}."
        );
        if (!srcName.Group.ValSubSet.SubTypes.Contains(srcSubVal)) throw new ArgumentException(
            "Input Scaling can not be created - The scaling's sorce "
            + $"ValName[{srcName}] of ValGroup[{srcName.Group}] "
            + $"does not have sub-value: {srcSubVal}."
        );
        if (mult == 0.0000) throw new ArgumentException(
            "InputScaling can not be created - An input scaling's Mult must not equal zero."
        );
        ForValName = forValName;
        ForSubVal = forSubVal;
        SrcName = srcName;
        SrcSubVal = srcSubVal;
        Mult = mult;
    }
}