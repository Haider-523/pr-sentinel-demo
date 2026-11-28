namespace Calculator;

/// <summary>Demo target for PR Sentinel: a tiny calculator.
/// main is the clean version; the open PR introduces one reproducible
/// defect in Add, which the agent must discover by running the tests.</summary>
public static class Calc
{
    public static int Subtract(int a, int b) => a - b;

    public static int Multiply(int a, int b) => a * b;

    public static int Add(int a, int b) => a + b;
}
