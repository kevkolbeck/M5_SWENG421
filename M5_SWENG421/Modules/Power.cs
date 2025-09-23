using System;

namespace COMPConsoleGUI
{
    public sealed class Power : ModuleBase, IInputModule
    {
        public Power() : base("Power") { }
        public void Compute(double input) => CurrentValue.Value = Math.Pow(CurrentValue.Value, input);
    }
}
