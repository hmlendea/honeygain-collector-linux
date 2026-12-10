namespace HoneyGainCollector.Core.Logging
{
    /// <summary>
    /// Describes the progress of the running collector.
    /// </summary>
    /// <param name="Message">A human-readable description of the current step.</param>
    /// <param name="Fraction">The completion fraction, or <c>null</c> when the step is indeterminate.</param>
    public sealed record CollectorProgress(string Message, double? Fraction);
}