namespace DominosTracker.Controls;

/// <summary>
/// Represents a single step in the tracker progress bar.
/// </summary>
public class TrackerStep
{
    /// <summary>
    /// The step number (1-based index displayed to user).
    /// </summary>
    public int StepNumber { get; set; }

    /// <summary>
    /// The label displayed below the step (e.g., "ORDER PLACED", "PREP", "BAKE").
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Optional description or timestamp shown when this step is active.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Whether this step has been completed.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Whether this step is currently active (in progress).
    /// </summary>
    public bool IsActive { get; set; }

    public TrackerStep() { }

    public TrackerStep(int stepNumber, string label, string? description = null)
    {
        StepNumber = stepNumber;
        Label = label;
        Description = description;
    }
}
