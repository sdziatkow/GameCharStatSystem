using System;
using System.Collections.Generic;
using System.Collections.Frozen;
using GameChar.ValNames;
using GameChar.Vals;
using GameChar.ValScaling;
using GameChar.ValMods;
namespace GameChar;

/// <summary>
/// Owner of all GCValSet objects - can be used to affect a set of GCVals by ValGroup or ValSubSet.
/// Direct access to all GCVal objects through GCValSet objects.
/// Enforces business rules on InputMod and InputScaling objects.
/// </summary>
public class GCDat
{
    private readonly Dictionary<ValGroup, GCValSet> _allValsByGroup;
    private readonly Dictionary<ValSubSet, GCValSet> _allValsBySubSet;
    public GCDat()
    {
        _allValsByGroup = new();
        _allValsBySubSet = new();
        foreach(ValName n in ValName.All())
        {
            _allValsByGroup[n.Group] = new GCValSet(n.Group);
            _allValsBySubSet[n.Group.ValSubSet] = _allValsByGroup[n.Group];
        }

        // Set ValGroups to their default values.
        const double AttrMax = 100.0;
        const double AttrCurrent = 5;
        const double VitalMax = 1.0;
        this[ValGroup.Attr].AddToAll(ValSubType.Max, AttrMax);
        this[ValGroup.Attr].AddToAll(ValSubType.Current, AttrCurrent);
        this[ValGroup.Vital].AddToAll(ValSubType.Max, VitalMax);
        DefaultScalings.InitScalings(this);

        // Set all Vitals to their max value.
        this[ValGroup.Vital].ToMaxAll();
    }

//ACCESS-IBoundedVal/GCVAL-BY-ValGroup-ValSubSet-ValName---------------------------------------------

    // Expose publicly as a bounded val - can not allow access to GCVal.AddScaling etc.
    public IBoundedValSet this[ValSubSet t] => _allValsBySubSet[t];
    public IBoundedValSet this[ValGroup g] => _allValsByGroup[g];
    public IBoundedVal this[ValName n] => _allValsByGroup[n.Group][n];

    // Expose privatley as GCVal - need access to add scalings etc.
    private GCVal GetVal(ValName n) => _allValsByGroup[n.Group][n];

//INPUT-MODS-----------------------------------------------------------------------------------------

    public void AddMod(InputMod input)
    {
        InternalMod mod = new InternalMod(input.OnSubVal, input.Affect, input.AffectVal);
        GetVal(input.OnVal).AddMod(mod);
    }
    public void RemoveMod(InputMod input)
    {
        InternalMod mod = new InternalMod(input.OnSubVal, input.Affect, input.AffectVal);
        GetVal(input.OnVal).RemoveMod(mod);
    }

//INPUT-SCALINGS-------------------------------------------------------------------------------------

    public void AddScaling(InputScaling input)
    {
        // Validate the InputScaling.
        if (HasInverseScaling(input) || WillCauseScalingLoop(input)) return;
        IScaleSrcSubject scalingSrc = GetVal(input.SrcName).GetScalingSource(input.SrcSubVal);
        InternalScaling scaling = new InternalScaling(
            scalingSrc,
            input.ForValName,
            input.ForSubVal,
            input.SrcName,
            input.SrcSubVal,
            input.Mult
        );
        GetVal(scaling.ForValName).AddScaling(scaling);
    }
    public void RemoveScaling(
        ValName forValName,
        ValSubType forSubVal,
        ValName srcName,
        ValSubType srcSubVal)
    {
        GetVal(forValName).RemoveScaling(forSubVal, srcName, srcSubVal);
    }

    private bool HasInverseScaling(InputScaling input)
    {
        GCVal targetSource = GetVal(input.SrcName);
        if (targetSource.ScalesWith(input.SrcSubVal, input.ForValName, input.ForSubVal))
        {
            throw new ArgumentException(
                "InputScaling can not be applied due to the Inverse Scaling Rule. "
                + $"Intended affect - {input.ForValName} {input.ForSubVal} scales with "
                + $"{input.SrcName} {input.SrcSubVal}. "
                + $"Error - {input.SrcName} {input.SrcSubVal} already scales with "
                + $"{input.ForValName} {input.ForSubVal}"
            );
        }
        return false;
    }
    private bool WillCauseScalingLoop(InputScaling input)
    {
        GCVal targetSource = GetVal(input.SrcName);
        foreach((ValName n, ValSubType t) in targetSource.ScalesWithSet())
        {
            GCVal targetScalesWith = GetVal(n);
            if (targetScalesWith.ScalesWith(t, input.ForValName, input.ForSubVal))
            {
                throw new ArgumentException(
                    "InputScaling can not be applied due to the Looping Scaling rule. "
                    + $"Intended affect - {input.ForValName} {input.ForSubVal} scales with "
                    + $"{input.SrcName} {input.SrcSubVal}. "
                    + $"Error - {input.SrcName} {input.SrcSubVal} scales with {n} {t}, "
                    + $"which scales with {input.ForValName} {input.ForSubVal}"
                );
            }
        }
        return false;
    }

//DEFAULT-SCALINGS-----------------------------------------------------------------------------------
    private static class DefaultScalings
    {
        /// <summary>
        /// All Default Input scalings to be applied upon GCDat instantiation.
        /// </summary>
        private static readonly FrozenSet<InputScaling> InputScalings
            = new HashSet<InputScaling>
        {
            new(Vital.Health, ValSubType.Max, Attr.Vigor, ValSubType.Current, 0.827),
            new(Vital.Stamina, ValSubType.Max, Attr.Endurance, ValSubType.Current, 0.847),
            new(Vital.Mana, ValSubType.Max, Attr.Intelligence, ValSubType.Current, 0.867),
            new(Vital.Health, ValSubType.Regen, Attr.Vigor, ValSubType.Current, 0.0987),
            new(Vital.Stamina, ValSubType.Regen, Attr.Endurance, ValSubType.Current, 0.0987),
            new(Vital.Mana, ValSubType.Regen, Attr.Intelligence, ValSubType.Current, 0.0987),

            new(Stat.Crit, ValSubType.Current, Attr.Dexterity, ValSubType.Current, 0.05),
            new(Stat.Crit, ValSubType.Current, Attr.Guile, ValSubType.Current, 0.03),
            new(Stat.Crit, ValSubType.Current, Attr.Agility, ValSubType.Current, 0.02),
            new(Stat.Crit, ValSubType.Current, Vital.Stamina, ValSubType.Max, 0.01),

            new(Stat.Speed, ValSubType.Current, Attr.Agility, ValSubType.Current, 0.5),
            new(Stat.Speed, ValSubType.Current, Attr.Dexterity, ValSubType.Current, 0.3),
            new(Stat.Speed, ValSubType.Current, Attr.Guile, ValSubType.Current, 0.2),
            new(Stat.Speed, ValSubType.Current, Vital.Stamina, ValSubType.Current, 0.1),
        }.ToFrozenSet();

        public static void InitScalings(GCDat gc)
        {
            foreach(InputScaling s in InputScalings) gc.AddScaling(s);
        }
    }
}