
namespace COMPConsoleGUI

{
    public sealed class Initialize : ModuleBase, IInputModule
    {
        public Initialize() : base("Initialize") { }
        public void Compute(double input) => CurrentValue.Value = input;
    }
}
