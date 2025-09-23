namespace COMPConsoleGUI
{
    public sealed class Subtract : ModuleBase, IInputModule
    {
        public Subtract() : base("Subtract") { }
        public void Compute(double input) => CurrentValue.Value -= input;
    }
}
