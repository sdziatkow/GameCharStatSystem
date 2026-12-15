namespace GameChar.ValScaling;
public interface IComputationSrcSubject
{
    public bool HasListener(IComputationSrcListener l);
    public void AddComputedValListener(IComputationSrcListener l);
    public void RemoveComputedValListener(IComputationSrcListener l);
}