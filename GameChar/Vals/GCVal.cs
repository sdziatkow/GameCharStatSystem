using System;
using System.Linq;
using System.Collections.Generic;
using GameChar.ValNames;
using GameChar.ValMods;
using GameChar.ValScaling;
namespace GameChar.Vals;


/// <summary>
/// Owner of all InternalMod and InternalScaling objects.
/// Owner of exactly one SubValSet object.
/// In charge of computing the sum of all InternalMod and InternalScaling values by ValSubType.
/// In charge of applying computed sums to the SubValSet's appropriate SubVal objects.
/// Delegates to the SubValSet object for various operations relating to ValType.Bounded.
/// </summary>
public class GCVal : IBoundedVal, IComputationSrcListener
{
    private readonly SubValSet _subVals;
    private readonly Dictionary<ValSubType, Dictionary<ModType, List<InternalMod>>> _modVals;
    private readonly Dictionary<ValSubType, Dictionary<ModType, double>> _modTotals;
    private readonly Dictionary<ValSubType, Dictionary<(ValName, ValSubType), InternalScaling>> _scalings;
    private readonly HashSet<(ValName, ValSubType)> _scalesWithSet;
    private readonly Dictionary<ValSubType, double> _computedScaleVals;
    public readonly ValName Name;

//CONSTRUCTION---------------------------------------------------------------------------------------

    public GCVal(ValName name)
    {
        Name = name;
        _subVals = new SubValSetFactory().MakeSubValSet(Name.Group.ValSubSet);
        _modVals = new();
        _modTotals = new();
        InitModVals();
        _scalings = new();
        _computedScaleVals = new();
        InitScalingVals();
        _scalesWithSet = new();
    }

    // Initialize data structures that store InternalMod objects.
    private void InitModVals()
    {
        foreach(ValSubType t in Name.Group.ValSubSet.SubTypes)
        {
            _modVals[t]= new Dictionary<ModType, List<InternalMod>>();
            _modTotals[t] = new Dictionary<ModType, double>();
            foreach(ModType m in ModTypeExtensions.All)
            {
                _modVals[t][m] = new List<InternalMod>();
                _modTotals[t][m] = 0.0;
            }
        }
    }

    // Initialize data structures that store InternalScaling objects.
    private void InitScalingVals()
    {
        foreach(ValSubType t in Name.Group.ValSubSet.SubTypes)
        {
            _scalings[t] = new Dictionary<(ValName, ValSubType), InternalScaling>();
            _computedScaleVals[t] = 0.0;
        }
    }

//IBoundedVal----------------------------------------------------------------------------------------

    public bool HasSubType(ValSubType t) => _subVals.HasSubType(t);
    private void Set(ValSubType t)
    {
        _subVals.Set(t,
        (_computedScaleVals[t] * (_modTotals[t][ModType.Mult] + 1)) + _modTotals[t][ModType.Flat]
        );
    }
    public void AddTo(ValSubType t, double amnt) => _subVals.Set(t, Get(t) + amnt);
    public void ToMin() => _subVals.Set(ValSubType.Current, Get(ValSubType.Min));
    public void ToMax() => _subVals.Set(ValSubType.Current, Get(ValSubType.Max));
    public void Regen() => AddTo(ValSubType.Current, Get(ValSubType.Regen));
    public double Get(ValSubType t) => _subVals.Get(t);
    public IScaleSrcSubject GetScalingSource(ValSubType t) => _subVals.GetScalingSource(t);

//MODS-----------------------------------------------------------------------------------------------

    private static double SumList(List<InternalMod> v) => v.Sum(m => m.AffectVal);
    public void AddMod(InternalMod mod)
    {
        _modVals[mod.OnSubType][mod.Affect].Add(mod);
        _modTotals[mod.OnSubType][mod.Affect] = SumList(_modVals[mod.OnSubType][mod.Affect]);
        Set(mod.OnSubType);
    }
    public bool RemoveMod(InternalMod mod)
    {
        bool removed = _modVals[mod.OnSubType][mod.Affect].Remove(mod);
        if (!removed) return false;
        _modTotals[mod.OnSubType][mod.Affect] = SumList(_modVals[mod.OnSubType][mod.Affect]);
        Set(mod.OnSubType);
        return true;
    }

//FLAGS----------------------------------------------------------------------------------------------

    // True if this GCVal's SubVal of given ValSubType scales with given ValName's ValSubType.
    public bool ScalesWith(ValSubType forVal, ValName n, ValSubType t)
    {
        return _scalings[forVal].ContainsKey((n, t));
    }

    // True if any of this GCVal's SubVals scale with the given ValName's ValSubType.
    public bool ScalesWith(ValName n, ValSubType t)
    {
        foreach(ValSubType forVal in Name.Group.ValSubSet.SubTypes)
        {
            if (ScalesWith(forVal, n, t)) return true;
        }
        return false;
    }

    // True if any of this GCVal's SubVals scales with any of the given ValName's SubVals.
    public bool ScalesWith(ValName n)
    {
        foreach(ValSubType forVal in Name.Group.ValSubSet.SubTypes)
        {
            foreach(ValSubType otherVal in Name.Group.ValSubSet.SubTypes)
            {
                if (ScalesWith(forVal, n, otherVal)) return true;
            }
        }
        return false;
    }

    // A set of all (ValName, ValSubType) that ANY of this GCVal's SubVals scale with.
    public IEnumerable<(ValName, ValSubType)> ScalesWithSet() => _scalesWithSet;

//SCALINGS-------------------------------------------------------------------------------------------

    /// <summary>
    /// Runs when an InternalScaling's ComputedValChange is invoked.
    /// </summary>
    /// <param name="forSubVal">The SubVal to recompute.</param>
    public void OnComputedValChange(ValSubType forSubVal)
    {
        _computedScaleVals[forSubVal] = (
            _scalings[forSubVal]
            .Values.Sum(static v => v.GetComputedVal())
        );
        Set(forSubVal);
    }

    // Store the internal scaling and run OnComputedValChange to recompute.
    public void AddScaling(InternalScaling scaling)
    {
        scaling.AddComputedValListener(this);
        _scalings[scaling.ForSubVal][(scaling.SrcName, scaling.SrcSubVal)] = scaling;
        OnComputedValChange(scaling.ForSubVal);
        _scalesWithSet.Add((scaling.SrcName, scaling.SrcSubVal));
    }

    // Attempt to remove the scaling.
    public bool RemoveScaling(ValSubType forSubVal, ValName srcName, ValSubType srcSubVal)
    {
        try
        {
            InternalScaling scaling = _scalings[forSubVal][(srcName, srcSubVal)];
            scaling.RemoveComputedValListener(this);
            bool isRemoved = _scalings[forSubVal].Remove((srcName, srcSubVal));
            if (isRemoved) OnComputedValChange(scaling.ForSubVal);
            _scalesWithSet.Remove((scaling.SrcName, scaling.SrcSubVal));
            return isRemoved;
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
    }

//TO-STRING------------------------------------------------------------------------------------------

    private double round(double val) => 0.00 + Math.Round(val, 2, MidpointRounding.ToNegativeInfinity);
    public override string ToString()
    {
        string outStr = $"[{Name.Group}|{Name}";
        if (HasSubType(ValSubType.Regen)) outStr += $"<Regen:{round(Get(ValSubType.Regen))}>";
        outStr += $"] {round(Get(ValSubType.Current))}";
        if (HasSubType(ValSubType.Max)) outStr += $" / {round(Get(ValSubType.Max))}";
        return outStr;
    }
}