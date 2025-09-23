using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Terminal.Gui;

namespace COMPConsoleGUI
{
    class Program
    {
        private static readonly List<IModule> modules = new();

        static void Main()
        {
            LoadModules();

            Application.Init();
            var top = Application.Top;

            var win = new Window("COMP System")
            {
                X = 0,
                Y = 1,
                Width = Dim.Fill(),
                Height = Dim.Fill()
            };
            top.Add(win);

            // Module ComboBox
            var moduleLabel = new Label("Module:") { X = 1, Y = 1 };
            var moduleBox = new ComboBox()
            {
                X = 10,
                Y = 1,
                Width = 25,
                Height = 6,
                ReadOnly = true
            };
            moduleBox.SetSource(modules.Select(m => m.Name).ToList());
            win.Add(moduleLabel, moduleBox);

            // Input field
            var inputLabel = new Label("Input:") { X = 1, Y = 3 };
            var inputBox = new TextField("") { X = 10, Y = 3, Width = 25 };
            win.Add(inputLabel, inputBox);

            // Run button
            var runButton = new Button("Run") { X = 10, Y = 5 };
            win.Add(runButton);

            // Current value display
            var valueLabel = new Label($"Current Value: {CurrentValue.Value}")
            {
                X = 1,
                Y = 8,
                Width = 50
            };
            win.Add(valueLabel);

            // Button logic
            runButton.Clicked += () =>
            {
                if (moduleBox.SelectedItem < 0 || moduleBox.SelectedItem >= modules.Count)
                    return;

                var module = modules[moduleBox.SelectedItem];
                try
                {
                    if (module is IInputModule im)
                    {
                        if (double.TryParse(inputBox.Text.ToString(), out double arg))
                        {
                            im.Compute(arg);
                        }
                        else
                        {
                            MessageBox.ErrorQuery("Error", "Please enter a valid number.", "OK");
                            return;
                        }
                    }
                    else if (module is INoInputModule nm)
                    {
                        nm.Compute();
                    }

                    valueLabel.Text = $"Current Value: {CurrentValue.Value}";
                }
                catch (Exception ex)
                {
                    MessageBox.ErrorQuery("Error", ex.Message, "OK");
                }
            };

            Application.Run();
        }

        private static void LoadModules()
        {
            var names = File.Exists("modules.txt")
                ? File.ReadAllLines("modules.txt")
                      .Select(x => x.Trim())
                      .Where(x => !string.IsNullOrWhiteSpace(x))
                      .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                      .ToList()
                : new List<string> { "Initialize", "Sum", "Subtract", "Product", "Power", "Log" };

            foreach (var name in names)
            {
                if (ModuleFactory.TryCreate(name, out var m))
                    modules.Add(m);
            }
        }
    }
}
