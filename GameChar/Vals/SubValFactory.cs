using System.Collections.Generic;
namespace GameChar.Vals;

/// <summary>
/// In charge of creating and mapping all SubVal objects for a SubValSet to use.
/// Dependent on ValSubSet, ValSubType, and SubVal.
/// Dependent on all implementations of interface ISetterEnforcer for instantiating SubVal objects.
/// </summary>
public abstract class SubValFactory()
{
    public Dictionary<ValSubType, SubVal> MakeSubVals(ValSubSet s)
    {
        Dictionary<ValSubType, SubVal> subVals = new Dictionary<ValSubType, SubVal>();
        foreach(ValSubType t in s.SubTypes)
        {
            subVals[t] = MakeSubVal(t);
        }
        return subVals;
    }
    protected abstract SubVal MakeSubVal(ValSubType t);

    /// <summary>
    /// Maps each ValSubType in subVals to a List that consists of all SubVal objects that
    /// are meant to enforce a rule on the SubVal object associated with the key.
    /// </summary>
    public Dictionary<ValSubType, List<IEnforcedVal>> MakeSubValEnforcerMap(
        Dictionary<ValSubType, SubVal> subVals)
    {
        Dictionary<ValSubType, List<IEnforcedVal>> map = new();
        foreach(ValSubType t in subVals.Keys)
        {
            map[t] = new();
            foreach(ValSubType v in subVals.Keys)
            {
                if (
                t != v
                && subVals[t].GetEnforcer().GetType() != subVals[v].GetEnforcer().GetType())
                {
                    map[t].Add(subVals[v]);
                }
            }
        }
        return map;
    }
}