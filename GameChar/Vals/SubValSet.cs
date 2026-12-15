using System;
using System.Collections.Generic;
namespace GameChar.Vals;

/// <summary>
/// Owner of all SubVal Objects.
/// Dependent on SubValFactory for creating and mapping SubVal Objects.
/// Enforces that a SubVal object exists when being accessed.
/// Delegates to a SubVal object's setter and getter methods.
/// </summary>
public class SubValSet
{
    public readonly ValSubSet SubSet;
    private readonly Dictionary<ValSubType, SubVal> _subVals;
    private readonly Dictionary<ValSubType, List<IEnforcedVal>> _enforcerMap;
    public SubValSet(ValSubSet s, SubValFactory f)
    {
        SubSet = s;
        _subVals = f.MakeSubVals(SubSet);
        _enforcerMap = f.MakeSubValEnforcerMap(_subVals);
    }

    public bool HasSubType(ValSubType t) => SubSet.SubTypes.Contains(t);
    public virtual void Set(ValSubType t, double v) => AttemptGet(t).EnforceAndSet(v, _enforcerMap[t]);
    public double Get(ValSubType t) => AttemptGet(t).Get();
    public IScaleSrcSubject GetScalingSource(ValSubType t) => AttemptGet(t);
    protected SubVal AttemptGet(ValSubType t)
    {
        try {return _subVals[t];}
        catch {
            throw new NotSupportedException(
                $"ValSubSet {SubSet} does not support operations relating to ValSubType {t}."
            );
        }
    }
}