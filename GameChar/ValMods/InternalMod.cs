using GameChar.Vals;
namespace GameChar.ValMods;


/// <summary>
/// When added to a GCVal object, the GCVal object will compute a sum of this InternalMod object's
/// AffectVal along with all of its other InternalMod objects that affect the same ValSubType.
/// </summary>
public readonly struct InternalMod(ValSubType onSubType, ModType affect, double val)
{
    public readonly ValSubType OnSubType = onSubType;
    public readonly ModType Affect = affect;
    public readonly double AffectVal = val;
}