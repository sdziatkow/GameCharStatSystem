using GameChar.Vals;
namespace GameChar.ValScaling;
public interface IComputationSrcListener
{
    public void OnComputedValChange(ValSubType t);
}