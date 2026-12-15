using System;
using System.Collections.Generic;
namespace GameChar.ValMods;

public enum ModType
{
    Flat,
    Mult
}

public static class ModTypeExtensions
{
    public static readonly IEnumerable<ModType> All = Enum.GetValues<ModType>();
}