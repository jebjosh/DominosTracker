# Domino's Style Tracker Progress Bar - WPF Custom UserControl

A reusable, resizable WPF UserControl that mimics the Domino's Pizza Tracker style with dynamic step support.

![Tracker Preview](screenshot.png)

## Features

- **Dynamic Steps**: Pass any number of steps via a list
- **Auto-Resizing**: Uses `UniformGrid` to automatically distribute steps evenly
- **Customizable Colors**: Separate brushes for completed, active, and pending states
- **Skewed Active Step**: The iconic Domino's diagonal effect on the active step
- **Dependency Properties**: Full MVVM support with bindable properties
- **Events**: `StepChanged` event for tracking progress changes

## Project Structure

```
DominosTracker/
├── DominosTracker.sln
└── DominosTracker/
    ├── DominosTracker.csproj
    ├── App.xaml / App.xaml.cs
    ├── MainWindow.xaml / MainWindow.xaml.cs
    ├── Controls/
    │   ├── TrackerStep.cs           # Model for each step
    │   ├── TrackerProgressBar.xaml  # The UserControl XAML
    │   └── TrackerProgressBar.xaml.cs # Code-behind with DPs
    └── Converters/
        └── TrackerConverters.cs     # Value converters for styling
```

## How It Works

### 1. TrackerStep Model (`Controls/TrackerStep.cs`)

This is a simple POCO that represents each step:

```csharp
public class TrackerStep
{
    public int StepNumber { get; set; }      // Displayed number (1, 2, 3...)
    public string Label { get; set; }         // Label below step ("PREP", "BAKE")
    public string? Description { get; set; }  // Optional description
    public bool IsCompleted { get; set; }     // Has this step been passed?
    public bool IsActive { get; set; }        // Is this the current step?
}
```

### 2. TrackerProgressBar Control (`Controls/TrackerProgressBar.xaml.cs`)

The main control uses **Dependency Properties** for full WPF/MVVM compatibility:

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Steps` | `ObservableCollection<TrackerStep>` | Empty | The steps to display |
| `CurrentStepIndex` | `int` | 0 | The active step (0-based) |
| `CompletedBrush` | `Brush` | Light Blue | Color for completed steps |
| `ActiveBrush` | `Brush` | Red | Color for active step |
| `PendingBrush` | `Brush` | Dark Blue | Color for pending steps |
| `TrackBackground` | `Brush` | Dark Blue | Background of the track |
| `CornerRadius` | `double` | 25 | Radius for pill shape ends |
| `StepHeight` | `double` | 50 | Height of step indicators |
| `StepNumberFontSize` | `double` | 24 | Font size for numbers |
| `LabelFontSize` | `double` | 10 | Font size for labels |
| `SkewAngle` | `double` | -15 | Skew angle for active step |

### 3. Key XAML Structure

The control uses an `ItemsControl` with `UniformGrid` for automatic sizing:

```xml
<ItemsControl ItemsSource="{Binding Steps, ElementName=TrackerControl}">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <!-- UniformGrid automatically sizes each step equally -->
            <UniformGrid Rows="1" />
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
    <!-- ... ItemTemplate for each step ... -->
</ItemsControl>
```

### 4. Converters (`Converters/TrackerConverters.cs`)

Several `IMultiValueConverter` implementations handle the visual states:

- **StepStateToBrushConverter**: Returns the appropriate brush based on IsCompleted/IsActive
- **StepStateToForegroundConverter**: Returns white for active/completed, dimmed for pending
- **IndexToCornerRadiusConverter**: Applies rounded corners only to first/last steps
- **BoolToFontWeightConverter**: Bold for active steps

## Usage Examples

### Basic Usage (Code-Behind)

```csharp
// In your Window constructor or Loaded event:
var steps = new[] { "ORDER PLACED", "PREP", "BAKE", "QUALITY CHECK", "READY" };
MyTracker.Initialize(steps, initialStepIndex: 2);

// Navigate
MyTracker.NextStep();
MyTracker.PreviousStep();
MyTracker.Reset();
MyTracker.CompleteAll();
```

### XAML Declaration

```xml
<controls:TrackerProgressBar x:Name="MyTracker"
                             Height="100"
                             StepHeight="50"
                             CornerRadius="25"
                             CompletedBrush="#5ba3c0"
                             ActiveBrush="#dc3232"
                             PendingBrush="#2a5a70"
                             TrackBackground="#2a5a70"/>
```

### With Custom TrackerStep Objects

```csharp
var steps = new List<TrackerStep>
{
    new TrackerStep(1, "DRAFT", "Document created"),
    new TrackerStep(2, "REVIEW", "Under review"),
    new TrackerStep(3, "APPROVED", "Manager approved"),
    new TrackerStep(4, "PUBLISHED", "Live on site")
};
MyTracker.Initialize(steps, initialStepIndex: 1);
```

### Handling Step Changes

```csharp
MyTracker.StepChanged += (sender, e) =>
{
    Console.WriteLine($"Moved from step {e.OldStepIndex} to {e.NewStepIndex}");
    Console.WriteLine($"Current step: {e.CurrentStep?.Label}");
};
```

### MVVM Binding

```xml
<controls:TrackerProgressBar 
    Steps="{Binding WorkflowSteps}"
    CurrentStepIndex="{Binding CurrentStep, Mode=TwoWay}"
    CompletedBrush="{Binding CompletedColor}"
    ActiveBrush="{Binding ActiveColor}"/>
```

## How Auto-Resizing Works

1. **UniformGrid Panel**: The `ItemsPanel` uses `UniformGrid` with `Rows="1"`, which automatically divides the available width equally among all steps.

2. **Stretch Alignment**: The parent Border and ItemsControl use `HorizontalAlignment="Stretch"` to fill the container.

3. **No Fixed Widths**: Individual steps don't have fixed widths—they expand/contract based on the container size.

4. **Corner Radius Calculation**: The `IndexToCornerRadiusConverter` checks if a step is first/last and applies rounded corners only where needed.

## Building the Project

1. Open `DominosTracker.sln` in Visual Studio 2022
2. Ensure you have .NET 6 SDK installed
3. Build and run (F5)

Or via command line:
```bash
dotnet build
dotnet run --project DominosTracker
```

## Customization Tips

### Different Color Schemes

```xml
<!-- Purple theme -->
<controls:TrackerProgressBar 
    CompletedBrush="#7E57C2"
    ActiveBrush="#E91E63"
    PendingBrush="#4A148C"
    TrackBackground="#4A148C"/>

<!-- Green theme -->
<controls:TrackerProgressBar 
    CompletedBrush="#4CAF50"
    ActiveBrush="#FF9800"
    PendingBrush="#37474F"
    TrackBackground="#37474F"/>
```

### Smaller/Larger Trackers

```xml
<!-- Compact -->
<controls:TrackerProgressBar 
    StepHeight="30"
    CornerRadius="15"
    StepNumberFontSize="16"
    LabelFontSize="8"/>

<!-- Large -->
<controls:TrackerProgressBar 
    StepHeight="70"
    CornerRadius="35"
    StepNumberFontSize="32"
    LabelFontSize="14"/>
```

## Requirements

- .NET 6.0 or later
- Windows (WPF is Windows-only)
- Visual Studio 2022 (recommended) or VS Code with C# extension

## License

MIT License - feel free to use in your projects!
