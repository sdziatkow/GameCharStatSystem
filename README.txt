Context: Fantasy RPG
Representative of the values that compose an
ARENA Game Character.
At the most abstract level, a Game Character is
is an object that is composed of bounded values, and
receives input to modify its values.
=======================================================
SEE UML FIRST - This README describes each class.
=======================================================
--
Search the page by Class name prefixed with "|>" for
a description.
--
Classes may appear multiple times for different
contexts.
--
Vertical bars separate different contexts.
Classes may not appear - they are probably simple
classes commented in the file.
--
=======================================================
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Perspective: Composition
--
|>GCDat
=======================================================
    A class composed of GCValSet objects.
    All GCValSet objects are composed of GCVal
    objects. Each GCValSet is associated with
    exactly one ValGroup.
    A GCDat has access to all of its GCVal
    objects through its GCValSets.
    A GCDat acts as the outer-most layer for
    interacting with its GCVal objects.
    It is responsible for receiving input objects
    (InputMod, InputScaling) and applying the
    intended affect to its GCVal objects.
--
|>GCVal
=======================================================
    A class composed of one SubValSet object.
	A SubValSet is composed of one or more SubVal
	objects.
    A GCVal object stores InternalMod and
    InternalScaling objects which make up its values.
    Each InternalMod and InternalScaling is
    associated with the ValSubType that it
    affects.
    It is responsible for using its InternalMods and
    InternalScalings to compute the total value of
    of its SubValSet's SubVal objects.
--
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Perspective: Family, Association
|>ValType(Family)
=======================================================
    A class treated as an enum that is used to
    differentiate between and enforce rules for
    groups of SetterEnforcer objects.
    --
    Current Members:
        Bounded
            - Supports operations for values having
              a minimum, current, regenerating,
              or maximum sub-value within their
              ValSubSet.
--
|>ValSubSet
=======================================================
    A class treated as an enum that is used to
    differentiate between and enforce rules for
    SubValSet objects. Each member is
	associated with one or more ValSubTypes,
	and exactly one ValType.
    --
    Current Members:
        [of ValType.Bounded
        MinBounded[min, current]
        MaxBounded[current, max]
        Limited[min, current, max]
        Regenerating[min, regen, current, max]
        ]
--
|>ValSubType
=======================================================
    A class treated as an enum that is used to
    differentiate between and enforce rules for
    SubVal objects.
    --
    Current Members:
        Min
        Max
        Current
        Regen
--
|>ValGroup(Family)
=======================================================
    A class treated as an enum that is used to
    differentiate between and enforce rules for
    groups of GCVal objects. Each member is
	associated with exactly one ValSubSet.
    --
    Current Members:
        Attr - ValSubSet.Limited
        Vital - ValSubSet.Regenerating
        Stat - ValSubSet.MinBounded
--
|>ValName
=======================================================
    A class treated as an enum that is used to
    differentiate between and enforce rules for
    groups of GCVal objects.
    --
    Currently a a set of members for each ValGroup.
    See GameChar/ValNames/ValName.cs for all members.
--
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Perspective: Validation, Subject/Listener Chain
--
|>InputScaling(Validation)
=======================================================
    A class for holding values and validating input
    into a GCDat object's GCVal objects.
    It is passed to GCDat object; the GCDat object
    then makes and adds an InternalScaling to one of
    its GCVals.
--
|>InternalScaling(Subject & IscaleSrcListener Listener)
========================================================
    InternalScaling implements IComputedValSubject
    and IScaleSrcListener.

    An InternalScaling object listens on an
    IScaleSrcSubject object; when its value changes,
    InternalScaling computes a new value.

    All objects listening on the ComputedValChange
    are notified.
    --
    All InternalScaling objects are created by GCDat
    objects from an InputScaling. A GCDat object
    injects the InternalScaling object into one of
    its GCVal objects.
    A GCVal object listens to its InternalScaling's
    value as an IComputedValListener.

    //EXAMPLE:
    A GCVal object recieves an InternalScaling
    object.

    The InternalScaling object listens to an
    IScaleSrcSubject

    When the IScaleSrcSubject invokes ValChange:
    the InternalScaling object computes a new value
    it invokes ComputedValChange.

    The GCVal object updates its own values whenever
    one of its InternalScalings computes a new value.
--
|>GCVal(Subject Owner & IComputedValListener Listener)
=======================================================
    A GCVal object receives an InternalScaling object
    from the GCDat object that owns it.

    GCVal listens on its InternalScaling object's
    scaling value. When a scaling value changes,
    the GCVal object re-computes its affected values.

    A GCVal object groups its InternalScaling objects
    by the sub-type the scaling affects. It treats
    them as a whole, applying the total value of
    all scaling values to the affected sub-value.
--
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Covered Classes: InputMod, InternalMod, ModType
Perspective: Object Injection, Validation
--
|>InputMod(Object Injection & Validation)
=======================================================
    Same idea as InputScaling.
    A class for holding values and validating input
    into a GCDat object's GCVal objects.
    It is passed to GCDat object; the GCDat object
    then makes and adds an InternalMod to one of
    its GCVals.
--
|>InternalMod(Object Injection)
=======================================================
    Similar idea to InternalScaling, but without
    listeners.
    These objects store a ValSubType indicating which
    val sub-type it affects. It stores a ModType
    indicating how the affect is applied.
    A GCVal object groups it InternalMod objects
    by which sub-value the mod affects. It treats
    them as a whole, applying the total value of
    all mods to the affected sub-value.
    A GCVal object updates its value when an
    InternalMod is added or removed.
--
|>ModType(NOT SUBJECT TO CHANGE)
=======================================================
    A mod can be applied in two ways, Flat or Mult.
    Flat mods are added to the total of a GCVal's
    sub-value.
    Mult mods are multiplied to the total of a GCVal's
    sub-value BEFORE Flat mods are added.
--
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Covered Classes: SubValSet, SubValSetFactort, 
				 SubValFactory, BoundedSubValFactory
Perspective: Factory, Composition
--
|>SubValSet(Composition)
=======================================================
    Delegates to a SubValFactory object to create a
    set of its SubVal objects.
    Validates retrieval of its SubVal objects.
    Delegates to its SubVal objects for
    SubVal-related operations.
--
|>SubValSetFactory(Factory)
=======================================================
    Creates a SubValSet object by injecting an
    abstract SubValFactory object into it. The
    concrete SubValFactory is chosen based on
    the given ValSubSet's ValType reference.
--
|>SubValFactory(Abstract Factory)
=======================================================
    Creates a set of SubVal objects from a ValSubSet
    enum object.

    Maps SubVal objects to each-other. Each SubVal's
    ValSubType is mapped to a set of all
    other SubVals in the same SubValSet who:
        Do not share the same SetterEnforcer
        implementation.
--
|>BoundedSubValFactory(Concrete Factory)
=======================================================
    Create many SubVal objects over-time and inject
    its appropriate SetterEnforcer implementation
    at construction.
    The SetterEnforcer implementations exist in
    groups that are indirectly tied to ValType by
    business rules.
--
|||||||||||||||||||||||||||||||||||||||||||||||||||||||
--
Covered Classes: SubVal, IEnforcedVal, SetterEnforcer
Perspective: Behavior
--
|>SubVal(Behavior) - implements IEnforcedVal
=======================================================
    When a SubValSet object delegates to a
    SubVal.EnforceAndSet(double, List<IEnforcedVal>),
    it passes a List of all of its other SubVals that
    have a different SetterEnforcer implementation.
    --
    When a SubVal sets its value, it takes the
    incoming value, and delegates to its
    SetterEnforcer object's
    EnforceRuleOnOtherVals(double, List<IEnforcedVal)
    This way, a SubVal can enforce its rules on the
    other SubVals that make up its SubValSet.
--
|>IEnforcedVal(Behavior)
=======================================================
    A simple interface class implemented by SubVal
    to expose its Get() and Set() functions, and its
    SetterEnforcer object.
    SetterEnforcer depends on IEnforcedVal objects
    for input.
--
|>SetterEnforcer(Behavior)
=======================================================
    An interface for defining rules that limit
    double values.
    --
    Two methods:
        double EnforceRuleOnOtherVals()
        Parameters: double enforcerVal
                    List<IEnforcedVal> otherVals
        Intended use:
        Should be called with an incoming value
        within a setter-like function.
        The enforcerVal is used to enforce a
        rule on all given IEnforcedVal objects.

        The enforcerVal may be modified
        depending on the rule's definition.
        The enforcerVal's final value is
        returned.
        --
        double EnforceRuleOnSingleVal()
        Parameters: double enforcerVal
                    double otherVal
        For simple one value enforcement.
        The enforcerVal is used to enforce a rule
        on the otherVal.
    --
--