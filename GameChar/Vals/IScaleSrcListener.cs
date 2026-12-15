namespace GameChar.Vals;

/// <summary>
///  For observers that listen on a value for scaling purposes.
/// </summary>
public interface IScaleSrcListener
{
    public void OnScaleSrcChange();
}