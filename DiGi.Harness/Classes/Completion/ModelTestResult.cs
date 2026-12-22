using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// The result of testing a user's model.
    /// </summary>
    public class ModelTestResult : IHarnessObject, Core.Interfaces.IResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelTestResult"/> class.
        /// </summary>
        /// <param name="modelTestOutcome">What the test found.</param>
        /// <param name="errorCategory">The kind of the failure; <see cref="ErrorCategory.Undefined"/> when the service answered.</param>
        /// <param name="errorMessage">The failure, with the key removed, or null.</param>
        public ModelTestResult(ModelTestOutcome modelTestOutcome, ErrorCategory errorCategory, string? errorMessage)
        {
            ModelTestOutcome = modelTestOutcome;
            ErrorCategory = errorCategory;
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// Gets what the test found.
        /// </summary>
        public ModelTestOutcome ModelTestOutcome { get; }

        /// <summary>
        /// Gets the kind of the failure.
        /// </summary>
        public ErrorCategory ErrorCategory { get; }

        /// <summary>
        /// Gets the failure, with the key removed, or null.
        /// </summary>
        public string? ErrorMessage { get; }
    }
}
