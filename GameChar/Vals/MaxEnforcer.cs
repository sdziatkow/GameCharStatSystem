using System;
using System.Collections.Generic;
namespace GameChar.Vals;


public class MaxEnforcer : SetterEnforcer
{

    /// <summary>
    /// Rule: otherVal can not be greater than enforcerVal.
    /// </summary>
    public override double EnforceRuleOnSingleVal(double enforcerVal, double otherVal)
    {
        return Math.Min(enforcerVal, otherVal);
    }

    /// <summary>
    /// Rule: otherVals can not be greater than enforcerVal.
    /// </summary>
    protected override double OtherValRule(double enforcerVal, List<IEnforcedVal> otherVals)
    {
        foreach(IEnforcedVal v in otherVals)
        {
            if (v.Get() > enforcerVal) v.Set(enforcerVal);
        }
        return enforcerVal;
    }
}