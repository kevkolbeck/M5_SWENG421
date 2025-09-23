using System;

namespace COMPConsoleGUI
{
    public sealed class Log : ModuleBase, INoInputModule
    {
        public Log() : base("Log") { }
        public void Compute()
        {
            if (CurrentValue.Value <= 0)
                throw new InvalidOperationException("Log undefined for <= 0.");
            CurrentValue.Value = Math.Log(CurrentValue.Value);
        }
    }
}
