using System.Collections.Generic;
namespace GameChar.ValNames;

/// <summary>
/// Associated with exactly one ValGroup object.
/// </summary>
public abstract class ValName
{
    private static readonly List<ValName> _all = new();
    private static readonly Dictionary<ValGroup, List<ValName>> _allByGroup
        = new Dictionary<ValGroup, List<ValName>>();
    private static int _nextID = 200;
    private readonly string _name;
    public readonly ValGroup Group;
    private readonly int ID;
    protected ValName(string name, ValGroup g)
    {
        ID = _nextID++;
        _name = name;
        Group = g;
        _all.Add(this);
        if (!_allByGroup.ContainsKey(Group)) _allByGroup[Group] = new List<ValName>();
        _allByGroup[Group].Add(this);
    }
    public override string ToString() => _name;
    public override int GetHashCode() => ID.GetHashCode();
    public override bool Equals(object obj)
    {
        if (obj is not ValName o) return false;
        return ID == o.ID;
    }
    public static IEnumerable<ValName> All() => _all;
    public static IEnumerable<ValName> All(ValGroup g) => _allByGroup[g];

    public static readonly Attr Vigor = new(nameof(Vigor));
    public static readonly Attr Endurance = new(nameof(Endurance));
    public static readonly Attr Intelligence = new(nameof(Intelligence));
    public static readonly Attr Strength = new(nameof(Strength));
    public static readonly Attr Willpower = new(nameof(Willpower));
    public static readonly Attr Guile = new(nameof(Guile));
    public static readonly Attr Agility = new(nameof(Agility));
    public static readonly Attr Dexterity = new(nameof(Dexterity));

    public static readonly Vital Health = new(nameof(Health));
    public static readonly Vital Stamina = new(nameof(Stamina));
    public static readonly Vital Mana = new(nameof(Mana));

    public static readonly Stat PhysDef = new(nameof(PhysDef));
    public static readonly Stat MagDef = new(nameof(MagDef));
    public static readonly Stat Crit = new(nameof(Crit));
    public static readonly Stat Speed = new(nameof(Speed));
}