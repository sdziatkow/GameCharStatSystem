using System.Collections.Generic;
namespace GameChar.Vals;

public abstract class SetterEnforcer
{
    /// <summary>
    /// Applys a rule to otherVal using the enforcerVal.
    /// </summary>
    /// <param name="enforcerVal">The value used to enforce the rule.</param>
    /// <param name="otherVal">The value to apply the rule to.</param>
    /// <returns>otherVal with the the rule applied to it.</returns>
    public virtual double EnforceRuleOnSingleVal(double enforcerVal, double otherVal) => otherVal;

    /// <summary>
    /// Applys a rule to otherVals using the enforcerVal.
    /// </summary>
    /// <param name="enforcerVal">The value that is used to enforce the rule.</param>
    /// <param name="otherVals">A list of all IEnforcedVal objects to apply the rule to.</param>
    /// <returns>The enforcerVal; the value used to enforce the rule. (MAY BE MODIFIED)</returns>
    public double EnforceRuleOnOtherVals(double enforcerVal, List<IEnforcedVal> otherVals)
    {
        if (otherVals == null) return enforcerVal;
        return OtherValRule(enforcerVal, otherVals);
    }
    protected abstract double OtherValRule(double incomingVal, List<IEnforcedVal> otherVals);


}