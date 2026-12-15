using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using GameChar.ValNames;
using GameChar.Vals;
namespace GameChar.ValScaling;


/// <summary>
/// Observer of IScaleSrcSubject object's ValueChange.
/// When their value changes, this _computedVal is re-computed with their new value.
/// IComputationSrcSubject of the GCVal object that created this.
/// When this _computedVal changes, it raises an event, and the GCVal sums this _computedVal along
/// with all of its other InternalScaling objects that affect the same ValSubType.
/// </summary>
public class InternalScaling : IComputationSrcSubject, IScaleSrcListener
{
    public event Action<ValSubType> ComputedValChange;
    public readonly ValName ForValName;
    public readonly ValSubType ForSubVal;
    public readonly ValName SrcName;
    public readonly ValSubType SrcSubVal;
    private readonly IScaleSrcSubject Src;
    private double _mult;
    private double _computedVal;
    public InternalScaling(
        IScaleSrcSubject src,
        ValName forValName,
        ValSubType forSubVal,
        ValName srcName,
        ValSubType srcSubVal,
        double mult
    )
    {
        ArgumentNullException.ThrowIfNull(src);
        ForValName = forValName;
        ForSubVal = forSubVal;
        SrcName = srcName;
        SrcSubVal = srcSubVal;
        Src = src;
        Src.AddScaleSrcListener(this);
        SetMult(mult);
    }
    public void SetMult(double mult)
    {
        _mult = mult;
        ComputeVal();
    }
    public void ComputeVal()
    {
        double newVal = ScalingComputations.ApplyScaling(ForValName.Group, ForSubVal, Src, _mult);
        if (_computedVal == newVal) return;
        _computedVal = newVal;
        ComputedValChange?.Invoke(ForSubVal);
    }
    public double GetMult() => _mult;
    public double GetComputedVal() => _computedVal;
    public void OnScaleSrcChange() => ComputeVal();
    private void StopListeningToSrc() => Src.RemoveScaleSrcListener(this);

    public bool HasListener(IComputationSrcListener l)
    {
        if (ComputedValChange == null) return false;
        return ComputedValChange.GetInvocationList().Contains(l.OnComputedValChange);
    }
    public void AddComputedValListener(IComputationSrcListener l)
    {
        if (!HasListener(l)) ComputedValChange += l.OnComputedValChange;
    }
    public void RemoveComputedValListener(IComputationSrcListener l)
    {
        if (HasListener(l))
        {
            ComputedValChange -= l.OnComputedValChange;
            if (ComputedValChange == null) StopListeningToSrc();
        }
    }
    public override string ToString()
    {
        return (
            $"This GCVal[{ForValName.Group}:{ForValName}]'s {ForSubVal} value scales with "
            + $"GCVal[{SrcName.Group}:{SrcName}]'s {SrcSubVal} value by: {GetMult()} | "
            + $"Current computed value: {_computedVal} |"
        );
    }

    /// <summary>
    ///     Defines all calculations used by InternalScaling objects to compute their values.
    ///     Grouped by the ValGroup and ValSubType of the GCVal that owns the InternalScaling.
    /// </summary>
    private static class ScalingComputations
    {
        private static readonly double weight = 100.0;
        private static readonly FrozenDictionary<(ValGroup, ValSubType), Func<double, double, double>>
            Computations = new Dictionary<(ValGroup, ValSubType), Func<double, double, double>>
        {
                {(ValGroup.Vital, ValSubType.Max),
                static (double val, double scale) =>
                    (val * scale) + (scale * weight) + (val * Math.Sign(scale))
                },
        }.ToFrozenDictionary();

        /// <param name="g">ValGroup of the GCVal listening on this object.</param>
        /// <param name="t">ValSubType of the affected value.</param>
        /// <param name="s">Source of the scaling, its value used with the mult</param>
        /// <param name="mult">The mult used with in the source's value in computation.</param>
        /// <returns>New computed scaling value.</returns>
        public static double ApplyScaling(ValGroup g, ValSubType t, IScaleSrcSubject s, double mult)
        {
            try
            {
                return Computations[(g, t)](s.Get(), mult);
            }
            catch (KeyNotFoundException)
            {
                return s.Get() * mult;
            }
        }
    }
}