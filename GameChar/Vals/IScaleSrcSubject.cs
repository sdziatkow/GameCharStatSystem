namespace GameChar.Vals;

public interface IScaleSrcSubject
{
    public bool HasListener(IScaleSrcListener l);
    public void AddScaleSrcListener(IScaleSrcListener l);
    public void RemoveScaleSrcListener(IScaleSrcListener l);
    public double Get();
}