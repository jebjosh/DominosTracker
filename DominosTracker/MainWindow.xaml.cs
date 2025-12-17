using System.Windows;
using DominosTracker.Controls;

namespace DominosTracker;

public partial class MainWindow : Window
{
    private readonly string[] _statusMessages = 
    {
        "ORDER PLACED",
        "PREP IN PROGRESS",
        "YOUR ORDER IS IN THE OVEN!",
        "QUALITY CHECK",
        "READY FOR PICKUP"
    };

    public MainWindow()
    {
        InitializeComponent();
        InitializeTrackers();
    }

    private void InitializeTrackers()
    {
        // Example 1: Pizza tracker with 5 steps (like Domino's)
        var pizzaSteps = new[]
        {
            "ORDER PLACED",
            "PREP",
            "BAKE",
            "QUALITY CHECK",
            "READY FOR PICKUP"
        };
        PizzaTracker.Initialize(pizzaSteps, initialStepIndex: 2); // Start at "BAKE"
        PizzaTracker.StepChanged += OnPizzaTrackerStepChanged;

        // Example 2: Simple 3-step process
        var simpleSteps = new[]
        {
            "START",
            "PROCESSING",
            "COMPLETE"
        };
        SimpleTracker.Initialize(simpleSteps, initialStepIndex: 1);

        // Example 3: Complex workflow with 7 steps
        var workflowSteps = new[]
        {
            "DRAFT",
            "REVIEW",
            "APPROVE",
            "DEVELOP",
            "TEST",
            "STAGE",
            "DEPLOY"
        };
        WorkflowTracker.Initialize(workflowSteps, initialStepIndex: 3);

        UpdateStatus();
    }

    private void OnPizzaTrackerStepChanged(object? sender, StepChangedEventArgs e)
    {
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        int index = PizzaTracker.CurrentStepIndex;
        if (index >= 0 && index < _statusMessages.Length)
        {
            StatusText.Text = _statusMessages[index];
            DescriptionText.Text = $"Step {index + 1} of {PizzaTracker.Steps.Count}";
        }
        else if (index >= _statusMessages.Length)
        {
            StatusText.Text = "ALL STEPS COMPLETED!";
            DescriptionText.Text = "Your order is ready!";
        }
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        PizzaTracker.NextStep();
        SimpleTracker.NextStep();
        WorkflowTracker.NextStep();
    }

    private void Previous_Click(object sender, RoutedEventArgs e)
    {
        PizzaTracker.PreviousStep();
        SimpleTracker.PreviousStep();
        WorkflowTracker.PreviousStep();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        PizzaTracker.Reset();
        SimpleTracker.Reset();
        WorkflowTracker.Reset();
    }

    private void CompleteAll_Click(object sender, RoutedEventArgs e)
    {
        PizzaTracker.CompleteAll();
        SimpleTracker.CompleteAll();
        WorkflowTracker.CompleteAll();
    }
}
