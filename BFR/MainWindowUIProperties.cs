using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;

using BFR.DataModels;
using BFR.Operations;

namespace BFR
{
    public partial class MainWindow : Window
    {
        private readonly AvaloniaProperty<string> workingDirectoryProperty =
            AvaloniaProperty.Register<MainWindow, string>(nameof(WorkingDirectory));
        public string WorkingDirectory { get => GetValue(workingDirectoryProperty); set => SetValue(workingDirectoryProperty, value); }

        public AvaloniaList<FileModel> AllFiles { get; } = new AvaloniaList<FileModel>();
        public AvaloniaList<FileModel> Files { get; } = new AvaloniaList<FileModel>();
        public AvaloniaList<Operation> Operations { get; } = new AvaloniaList<Operation>();
        public int SelectedOperation { get; set; }
        
        public int SelectedOperationType { get; set; } = 0;
        public OperationType[] OperationTypes { get; } = new[]
        {
            OperationType.Make<Overwrite>()
        };

        // Filters
        public string FilterExtension { get; set; } = "";
        public string FilterPattern { get; set; } = "";
        public bool FilterFullName { get; set; } = false;
        public bool FilterRegex { get; set; } = false;
    }
}
