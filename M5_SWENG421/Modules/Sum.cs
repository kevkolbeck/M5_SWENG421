namespace COMPConsoleGUI
{
    public sealed class Sum : ModuleBase, IInputModule
    {
        public Sum() : base("Sum") { }
        public void Compute(double input) => CurrentValue.Value += input;
    }
}
