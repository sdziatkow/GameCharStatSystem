using System.Collections.Generic;
namespace GameChar.Vals;


public class LimitedEnforcer : SetterEnforcer
{
    /// <summary>
    /// Inverse Rule: all otherVals must enforce their rule on enforcerVal with their value.
    /// </summary>
    protected override double OtherValRule(double enforcerVal, List<IEnforcedVal> otherVals)
    {
        foreach(IEnforcedVal v in otherVals)
        {
            enforcerVal = v.GetEnforcer().EnforceRuleOnSingleVal(v.Get(), enforcerVal);
        }
        return enforcerVal;
    }
}