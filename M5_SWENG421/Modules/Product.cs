namespace COMPConsoleGUI
{
    public sealed class Product : ModuleBase, IInputModule
    {
        public Product() : base("Product") { }
        public void Compute(double input) => CurrentValue.Value *= input;
    }
}
