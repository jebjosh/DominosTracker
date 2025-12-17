using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DominosTracker.Controls;

/// <summary>
/// A customizable progress tracker control inspired by Domino's Pizza Tracker.
/// Supports dynamic steps, automatic resizing, and customizable colors.
/// </summary>
public partial class TrackerProgressBar : UserControl
{
    #region Dependency Properties

    /// <summary>
    /// The collection of steps to display in the tracker.
    /// </summary>
    public static readonly DependencyProperty StepsProperty =
        DependencyProperty.Register(
            nameof(Steps),
            typeof(ObservableCollection<TrackerStep>),
            typeof(TrackerProgressBar),
            new PropertyMetadata(new ObservableCollection<TrackerStep>()));

    public ObservableCollection<TrackerStep> Steps
    {
        get => (ObservableCollection<TrackerStep>)GetValue(StepsProperty);
        set => SetValue(StepsProperty, value);
    }

    /// <summary>
    /// The index of the currently active step (0-based).
    /// Setting this automatically updates IsCompleted and IsActive on all steps.
    /// </summary>
    public static readonly DependencyProperty CurrentStepIndexProperty =
        DependencyProperty.Register(
            nameof(CurrentStepIndex),
            typeof(int),
            typeof(TrackerProgressBar),
            new PropertyMetadata(0, OnCurrentStepIndexChanged));

    public int CurrentStepIndex
    {
        get => (int)GetValue(CurrentStepIndexProperty);
        set => SetValue(CurrentStepIndexProperty, value);
    }

    /// <summary>
    /// Brush for completed steps.
    /// </summary>
    public static readonly DependencyProperty CompletedBrushProperty =
        DependencyProperty.Register(
            nameof(CompletedBrush),
            typeof(Brush),
            typeof(TrackerProgressBar),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(100, 180, 220))));

    public Brush CompletedBrush
    {
        get => (Brush)GetValue(CompletedBrushProperty);
        set => SetValue(CompletedBrushProperty, value);
    }

    /// <summary>
    /// Brush for the currently active step.
    /// </summary>
    public static readonly DependencyProperty ActiveBrushProperty =
        DependencyProperty.Register(
            nameof(ActiveBrush),
            typeof(Brush),
            typeof(TrackerProgressBar),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(220, 50, 50))));

    public Brush ActiveBrush
    {
        get => (Brush)GetValue(ActiveBrushProperty);
        set => SetValue(ActiveBrushProperty, value);
    }

    /// <summary>
    /// Brush for pending (not yet reached) steps.
    /// </summary>
    public static readonly DependencyProperty PendingBrushProperty =
        DependencyProperty.Register(
            nameof(PendingBrush),
            typeof(Brush),
            typeof(TrackerProgressBar),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(40, 80, 100))));

    public Brush PendingBrush
    {
        get => (Brush)GetValue(PendingBrushProperty);
        set => SetValue(PendingBrushProperty, value);
    }

    /// <summary>
    /// Background brush for the entire track.
    /// </summary>
    public static readonly DependencyProperty TrackBackgroundProperty =
        DependencyProperty.Register(
            nameof(TrackBackground),
            typeof(Brush),
            typeof(TrackerProgressBar),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(40, 80, 100))));

    public Brush TrackBackground
    {
        get => (Brush)GetValue(TrackBackgroundProperty);
        set => SetValue(TrackBackgroundProperty, value);
    }

    /// <summary>
    /// Corner radius for the pill-shaped ends.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(double),
            typeof(TrackerProgressBar),
            new PropertyMetadata(25.0));

    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Height of each step indicator.
    /// </summary>
    public static readonly DependencyProperty StepHeightProperty =
        DependencyProperty.Register(
            nameof(StepHeight),
            typeof(double),
            typeof(TrackerProgressBar),
            new PropertyMetadata(50.0));

    public double StepHeight
    {
        get => (double)GetValue(StepHeightProperty);
        set => SetValue(StepHeightProperty, value);
    }

    /// <summary>
    /// Font size for step numbers.
    /// </summary>
    public static readonly DependencyProperty StepNumberFontSizeProperty =
        DependencyProperty.Register(
            nameof(StepNumberFontSize),
            typeof(double),
            typeof(TrackerProgressBar),
            new PropertyMetadata(24.0));

    public double StepNumberFontSize
    {
        get => (double)GetValue(StepNumberFontSizeProperty);
        set => SetValue(StepNumberFontSizeProperty, value);
    }

    /// <summary>
    /// Font size for step labels.
    /// </summary>
    public static readonly DependencyProperty LabelFontSizeProperty =
        DependencyProperty.Register(
            nameof(LabelFontSize),
            typeof(double),
            typeof(TrackerProgressBar),
            new PropertyMetadata(10.0));

    public double LabelFontSize
    {
        get => (double)GetValue(LabelFontSizeProperty);
        set => SetValue(LabelFontSizeProperty, value);
    }

    /// <summary>
    /// Skew angle for the active step (creates the diagonal effect).
    /// </summary>
    public static readonly DependencyProperty SkewAngleProperty =
        DependencyProperty.Register(
            nameof(SkewAngle),
            typeof(double),
            typeof(TrackerProgressBar),
            new PropertyMetadata(-15.0));

    public double SkewAngle
    {
        get => (double)GetValue(SkewAngleProperty);
        set => SetValue(SkewAngleProperty, value);
    }

    #endregion

    #region Events

    /// <summary>
    /// Raised when the current step changes.
    /// </summary>
    public event EventHandler<StepChangedEventArgs>? StepChanged;

    #endregion

    public TrackerProgressBar()
    {
        InitializeComponent();
        Steps = new ObservableCollection<TrackerStep>();
    }

    #region Public Methods

    /// <summary>
    /// Sets up the tracker with a list of step labels.
    /// </summary>
    /// <param name="stepLabels">Labels for each step.</param>
    /// <param name="initialStepIndex">The initial active step (0-based).</param>
    public void Initialize(IEnumerable<string> stepLabels, int initialStepIndex = 0)
    {
        Steps.Clear();
        int index = 1;
        foreach (var label in stepLabels)
        {
            Steps.Add(new TrackerStep(index++, label));
        }
        CurrentStepIndex = initialStepIndex;
        UpdateStepStates();
    }

    /// <summary>
    /// Sets up the tracker with TrackerStep objects for more control.
    /// </summary>
    /// <param name="steps">The steps to display.</param>
    /// <param name="initialStepIndex">The initial active step (0-based).</param>
    public void Initialize(IEnumerable<TrackerStep> steps, int initialStepIndex = 0)
    {
        Steps.Clear();
        foreach (var step in steps)
        {
            Steps.Add(step);
        }
        CurrentStepIndex = initialStepIndex;
        UpdateStepStates();
    }

    /// <summary>
    /// Advances to the next step.
    /// </summary>
    /// <returns>True if advanced, false if already at last step.</returns>
    public bool NextStep()
    {
        if (CurrentStepIndex < Steps.Count - 1)
        {
            CurrentStepIndex++;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Goes back to the previous step.
    /// </summary>
    /// <returns>True if moved back, false if already at first step.</returns>
    public bool PreviousStep()
    {
        if (CurrentStepIndex > 0)
        {
            CurrentStepIndex--;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Marks all steps as completed.
    /// </summary>
    public void CompleteAll()
    {
        foreach (var step in Steps)
        {
            step.IsCompleted = true;
            step.IsActive = false;
        }
        CurrentStepIndex = Steps.Count;
        RefreshSteps();
    }

    /// <summary>
    /// Resets all steps to initial state.
    /// </summary>
    public void Reset()
    {
        CurrentStepIndex = 0;
        UpdateStepStates();
    }

    #endregion

    #region Private Methods

    private static void OnCurrentStepIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TrackerProgressBar tracker)
        {
            tracker.UpdateStepStates();
            tracker.StepChanged?.Invoke(tracker, new StepChangedEventArgs(
                (int)e.OldValue,
                (int)e.NewValue,
                tracker.Steps.Count > 0 && (int)e.NewValue < tracker.Steps.Count
                    ? tracker.Steps[(int)e.NewValue]
                    : null));
        }
    }

    private void UpdateStepStates()
    {
        for (int i = 0; i < Steps.Count; i++)
        {
            Steps[i].IsCompleted = i < CurrentStepIndex;
            Steps[i].IsActive = i == CurrentStepIndex;
        }
        RefreshSteps();
    }

    private void RefreshSteps()
    {
        // Force UI refresh by creating a new collection
        var temp = new ObservableCollection<TrackerStep>(Steps);
        Steps.Clear();
        foreach (var step in temp)
        {
            Steps.Add(step);
        }
    }

    #endregion
}

/// <summary>
/// Event args for when the current step changes.
/// </summary>
public class StepChangedEventArgs : EventArgs
{
    public int OldStepIndex { get; }
    public int NewStepIndex { get; }
    public TrackerStep? CurrentStep { get; }

    public StepChangedEventArgs(int oldIndex, int newIndex, TrackerStep? currentStep)
    {
        OldStepIndex = oldIndex;
        NewStepIndex = newIndex;
        CurrentStep = currentStep;
    }
}
