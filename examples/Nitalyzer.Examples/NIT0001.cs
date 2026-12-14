namespace Nitalyzer.Examples;

#pragma warning disable CA1823, CA2211, CS0169, CS0649

public sealed class NIT0001
{
    // True positives and false negatives both go in this section. Each line after
    // a diagnostic marker is expected to produce NIT0001 in the linked test source.
    // NIT0001: diagnostic, message: Static field 'PublicMutableValue' is a global mutable field; make it const or static readonly or use instance state
    public static int PublicMutableValue = 0;

    // NIT0001: diagnostic, message: Static field 'PublicMutableReference' is a global mutable field; make it const or static readonly or use instance state
    public static string PublicMutableReference = string.Empty;

    // NIT0001: diagnostic, message: Static field 'PrivateMutableValue' is a global mutable field; make it static readonly or use instance state
    private static CustomValue PrivateMutableValue;

    // NIT0001: diagnostic, message: Static field 'PrivateMutableReference' is a global mutable field; make it static readonly or use instance state
    private static object PrivateMutableReference = new();

    // NIT0001: diagnostic, message: Static field 'InternalMutableValue' is a global mutable field; make it const or static readonly or use instance state
    internal static decimal InternalMutableValue;

    // NIT0001: diagnostic, message: Static field 'InternalMutableReference' is a global mutable field; make it const or static readonly or use instance state
    internal static string InternalMutableReference = string.Empty;

    // True negatives and false positives both go in this section. These
    // declarations must not produce NIT0001.
    public const int ConstantField = 1;
    public static readonly int ReadonlyField = 1;
    public int InstanceField;
    public int Property { get; set; }

    public void Method()
    {
        var local = 0;
        InstanceField = local;
    }

    struct CustomValue
    {
    }
}
