using System;
using System.Collections.Generic;
namespace GameChar.Vals;

/// <summary>
/// Subject of IScaleSrcListener objects.
/// Associated with a SetterEnforcer to enforce rules on other SubVals of the same SubValSet.
/// </summary>
public class SubVal : IEnforcedVal, IScaleSrcSubject
{
    private event Action ValChange;
    private readonly SetterEnforcer _enforcer;
    private double _val;

    public SubVal(SetterEnforcer e)
    {
        _enforcer = e;
    }

    /// <summary>
    /// This method will:
    ///     Use SetterEnforcer to limit all otherVals using its EnforceRuleOnOtherVals method.
    ///     Set this val to the incoming value after possible modification from SetterEnforcer.
    /// </summary>
    /// <param name="v">
    ///     The incoming value. This is the value that will be used by SetterEnforcer to enforce
    ///     its rule on all other values.
    /// </param>
    /// <param name="otherVals">
    ///     All other IEnforcedVal objects to be limited by SetterEnforcer.
    /// </param>
    public double EnforceAndSet(double v, List<IEnforcedVal> otherVals)
    {
        double newVal = _enforcer.EnforceRuleOnOtherVals(v, otherVals);
        return Set(newVal);
    }
    public double Set(double value)
    {
        if (_val != value)
        {
            _val = value;
            ValChange?.Invoke();
        }
        return _val;
    }
    public double Get() => _val;
    public SetterEnforcer GetEnforcer() => _enforcer;

//SCALE-SRC-SUBJECT----------------------------------------------------------------------------------

    public bool HasListener(IScaleSrcListener l)
    {
        if (ValChange == null) return false;
        return ValChange.GetInvocationList().Contains(l.OnScaleSrcChange);
    }
    public void AddScaleSrcListener(IScaleSrcListener l)
    {
        if (!HasListener(l)) ValChange += l.OnScaleSrcChange;
    }
    public void RemoveScaleSrcListener(IScaleSrcListener l)
    {
        if (HasListener(l)) ValChange -= l.OnScaleSrcChange;
    }
}