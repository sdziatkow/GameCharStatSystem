using System;
using System.Collections;
using System.Collections.Generic;
using GameChar.ValNames;
using GameChar.Vals;
namespace GameChar;

/// <summary>
///  For creating, storing, iterating over, and performing operations on groups of GCVals that
///  are associated with a common ValGroup.
/// </summary>
public class GCValSet : IBoundedValSet, IEnumerable<GCVal>
{
    protected event Action ToMinEvent;
    protected event Action ToMaxEvent;
    protected event Action RegenEvent;
    protected event Action<ValSubType, double> AddToEvent;
    protected readonly Dictionary<ValName, GCVal> _allVals;
    public readonly ValGroup Group;
    public GCValSet(ValGroup g)
    {
        Group = g;
        _allVals = new Dictionary<ValName, GCVal>();
        foreach(ValName n in ValName.All(g))
        {
            GCVal val = new GCVal(n);
            AddToEvent += val.AddTo;
            ToMinEvent += val.ToMin;
            RegenEvent += val.Regen;
            ToMaxEvent += val.ToMax;
            _allVals[n] = val;
        }
    }
    public void ToMinAll() => ToMinEvent?.Invoke();
    public void ToMaxAll() => ToMaxEvent?.Invoke();
    public void RegenAll() => RegenEvent?.Invoke();
    public void AddToAll(ValSubType t, double amnt) => AddToEvent?.Invoke(t, amnt);

    public GCVal this[ValName n] => _allVals[n];
    public IEnumerator<GCVal> GetEnumerator() => _allVals.Values.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}