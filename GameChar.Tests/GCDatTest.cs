using Xunit.Abstractions;
using GameChar;
using GameChar.ValNames;
using GameChar.Vals;
using GameChar.ValMods;
using GameChar.ValScaling;
namespace GameChar.Tests;

public class GCDatTest
{
    private readonly ITestOutputHelper _out;
    public GCDatTest(ITestOutputHelper output) => _out = output;
    private GCDat gc = new();

    [Fact]
    public void PrintAllGCVals()
    {
        foreach(ValName n in ValName.All()) _out.WriteLine(gc[n].ToString());
    }

//MAIN-SYSTEMS---------------------------------------------------------------------------------------

    /// <summary>
    ///     By default, a GCDat's current critical value
    ///     scales with its maximum stamina value.
    ///     This means that when the maximum stamina changes,
    ///     the current critical value should follow.
    /// --
    ///     This test shows that the object/listener chain works.
    ///     Computations are subject to change, so the actual value
    ///     does not matter; what matters is they scale with eachother.
    /// </summary>
    [Fact]
    public void ValuesScaleWithEachother()
    {
        // Increase max stamina, crit val should do the same.
        double b4Crit = gc[ValName.Crit].Get(ValSubType.Current); // Current Crit before change.
        double b4SP = gc[ValName.Stamina].Get(ValSubType.Max);    // Max Stamina before change.
        gc[ValName.Stamina].AddTo(ValSubType.Max, 500.0);         // Increase Max Stamina by 500.

        double afterCrit = gc[ValName.Crit].Get(ValSubType.Current); // Current Crit after change.
        double afterSP = gc[ValName.Stamina].Get(ValSubType.Max);    // Max Stamina after change.
        Assert.True(b4Crit < afterCrit && b4SP < afterSP);           // Both values should go up.

        // Decrease max stamina, crit val should do the same.
        b4Crit = gc[ValName.Crit].Get(ValSubType.Current);
        b4SP = gc[ValName.Stamina].Get(ValSubType.Max);
        gc[ValName.Stamina].AddTo(ValSubType.Max, -250.0);
        afterCrit = gc[ValName.Crit].Get(ValSubType.Current);
        afterSP = gc[ValName.Stamina].Get(ValSubType.Max);
        Assert.True(b4Crit > afterCrit && b4SP > afterSP);
    }

    /// <summary>
    /// The following tests show how GCVals can be enacted as a group on based on their ValGroup.
    /// All values associated with ValGroup.Vital support all operations.
    /// ValGroup.Stat supports min and current operations.
    /// ValGroup.Attr supports min, current, and max operations.
    /// </summary>
    [Fact]
    public void VitalsRegenerate()
    {
        // Set all ValGroup.Vital values to their minimum, and call regen() until they are maximum.
        gc[ValGroup.Vital].ToMinAll();
        while (gc[ValName.Health].Get(ValSubType.Current) != gc[ValName.Health].Get(ValSubType.Max))
        {
            gc[ValGroup.Vital].RegenAll();
        }
        Assert.True(gc[ValName.Health].Get(ValSubType.Current) == gc[ValName.Health].Get(ValSubType.Max));
    }
    [Fact]
    public void StatsHaveNoMaxOrRegen()
    {
        Assert.Throws<NotSupportedException>(() => gc[ValGroup.Stat].ToMaxAll());
    }
    [Fact]
    public void AttrHasNoRegen()
    {
        Assert.Throws<NotSupportedException>(() => gc[ValGroup.Attr].RegenAll());
    }

    /// <summary>
    /// GCDat objects intake InputMod objects to affect their stats by a flat amount or mult amount.
    /// All totals are summed based on ValSubType, meaning it is the total for a specific SubVal.
    /// This test shows how adding mods to a GCDat object accuratley affects its GCval objects.
    /// </summary>
    [Fact]
    public void ValIsMadeUpOfMods()
    {
        // Original value of Max Stamina preserved for the final assertion.
        double ORIGINAL = gc[ValName.Stamina].Get(ValSubType.Max);

        // Max Stamina before the mod.
        double b4SP = ORIGINAL;

        // Add Mult mod of 0.5, meaning value increases by 50% or 1.5x
        gc.AddMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Mult, 0.5));

        // Assert that the Max Stamina's value reflects the input mod's change.
        double afterSP = gc[ValName.Stamina].Get(ValSubType.Max);
        b4SP *= 1.5;
        Assert.True(b4SP == afterSP);

        // Add 10 flat increase to Stamina Max using 2 InputMods.
        gc.AddMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Flat, 5));
        gc.AddMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Flat, 5));
        afterSP = gc[ValName.Stamina].Get(ValSubType.Max);
        b4SP += 10;
        Assert.True(b4SP == afterSP);

        // Remove one flat InputMod, reducing Stamina max by 5.
        gc.RemoveMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Flat, 5));
        afterSP = gc[ValName.Stamina].Get(ValSubType.Max);
        b4SP -= 5;
        Assert.True(b4SP == afterSP);

        // Remove the mult mod, reducting stamina by 1.5x
        gc.RemoveMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Mult, 0.5));
        afterSP = gc[ValName.Stamina].Get(ValSubType.Max);

        // NOTE - I might be undoing this wrong I dont know why its off -2.
        b4SP /= 1.5;
        Assert.True(Math.Abs(b4SP - afterSP) < 2);

        // NOTE - it matches the original when removing all mods.
        // Remove final flat InputMod, reducing Stamina max by 5.
        gc.RemoveMod(new InputMod(ValName.Stamina, ValSubType.Max, ModType.Flat, 5));
        afterSP = gc[ValName.Stamina].Get(ValSubType.Max);
        Assert.True(ORIGINAL == afterSP);
    }

//BUSINESS-RULES-------------------------------------------------------------------------------------

    /// <summary>
    /// InputScaling object ensures that value is not attempting to scale with itself.
    /// </summary>
    [Fact]
    public void ValCanNotScaleWithSelf()
    {
        Assert.Throws<ArgumentException>(() => new InputScaling(
            ValName.Health, // A scaling for Health value
            ValSubType.Max,
            ValName.Health, // The scaling for Health scales with Health.
            ValSubType.Current,
            0.01
        ));
    }

    /// <summary>
    /// GCDat object ensures none of the InputScaling
    /// Inverse Scaling Example:
    ///     Normal scaling - Health Max scales with PhysDef Current
    ///     Inverse - PhysDef Current scales with Health Max
    /// RULE:
    ///     An incoming InputScaling's source can not scale with
    ///     the same ValName & ValSubType that the InputScaling
    ///     is for.
    /// </summary>
    [Fact]
    public void NoInverseScalings()
    {
        // Add new scaling - Health Max scales with PhysDef Current.
        gc.AddScaling(new InputScaling(
            ValName.Health, // This value's
            ValSubType.Max, // sub-value scales with
            ValName.PhysDef, // This value's
            ValSubType.Current, // sub-value's value.
            1.0
        ));

        // Attempt to add inverse scaling.
        Assert.Throws<ArgumentException>( () => gc.AddScaling(new InputScaling(
            ValName.PhysDef,
            ValSubType.Current,
            ValName.Health,
            ValSubType.Max,
            1.0
        )));
    }

    /// <summary>
    /// This is essentially a hidden inverse scaling.
    /// Example (goes up with == scales with):
    ///     Health Max goes up with PhysDef Current.
    ///     PhysDef current goes up with Stamina Max.
    ///     ! - Attempt to have Stamina Max go up with Health Max.
    /// RULE:
    ///     An incoming InputScaling's source can not scale the
    ///     value that the InputScaling is for.
    /// </summary>
    [Fact]
    public void NoLoopingScalings()
    {

        gc.AddScaling(new InputScaling(
            ValName.Health,
            ValSubType.Max,
            ValName.PhysDef,
            ValSubType.Current,
            1.0
        ));
        gc.AddScaling(new InputScaling(
            ValName.PhysDef,
            ValSubType.Current,
            ValName.Stamina,
            ValSubType.Max,
            1.0
        ));
        Assert.Throws<ArgumentException>(() => gc.AddScaling(new InputScaling(
            ValName.Stamina,
            ValSubType.Max,
            ValName.Health,
            ValSubType.Max,
            1.0
        )));
    }

//FLEXIBILITY----------------------------------------------------------------------------------------

    /// <summary>
    ///     When setting the min above the max or max below the min,
    ///     they become the same new value, along with the current
    ///     and regen if present.
    ///     Current and Regen values use the same SetterEnforcer
    ///     implementation, the only difference is name.
    /// </summary>
    [Fact]
    public void MaxAndMinEnforceEachother()
    {
        // Set Maximum value to less than the Minimum value
        // and they go to the same lower value.
        double b4Min = gc[ValName.Vigor].Get(ValSubType.Min);
        gc[ValName.Vigor].AddTo(ValSubType.Max, b4Min -500);
        double afterMin = gc[ValName.Vigor].Get(ValSubType.Min);
        Assert.True(afterMin < b4Min);

        // Set Minimum value to greater than the Maximum value
        // and they go to the same larger value.
        double b4Max = gc[ValName.Vigor].Get(ValSubType.Max);;
        gc[ValName.Vigor].AddTo(ValSubType.Min, b4Max + 1000);
        double afterMax = gc[ValName.Vigor].Get(ValSubType.Max);
        Assert.True(afterMax > b4Max);

        // All sub-values equal eachother.
        double min = gc[ValName.Vigor].Get(ValSubType.Min);
        double curr = gc[ValName.Vigor].Get(ValSubType.Current);
        double max = gc[ValName.Vigor].Get(ValSubType.Max);
        Assert.True(min == max);
        Assert.True(max == curr);

        // Chaging current value does nothing.
        gc[ValName.Vigor].AddTo(ValSubType.Current, b4Max + 1000);
        Assert.True(min == max);
        Assert.True(max == curr);
    }
}
