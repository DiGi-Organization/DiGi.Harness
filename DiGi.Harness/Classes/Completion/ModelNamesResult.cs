using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using System.Collections.Generic;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// The result of asking a service which models a key may use.
    /// </summary>
    public class ModelNamesResult : IHarnessObject, Core.Interfaces.IResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelNamesResult"/> class.
        /// </summary>
        /// <param name="modelNames">The model identifiers, or null on a failure.</param>
        /// <param name="errorCategory">The kind of the failure; <see cref="ErrorCategory.Undefined"/> when the list was read.</param>
        public ModelNamesResult(IReadOnlyList<string>? modelNames, ErrorCategory errorCategory)
        {
            ModelNames = modelNames;
            ErrorCategory = errorCategory;
        }

        /// <summary>
        /// Gets the model identifiers, or null on a failure.
        /// </summary>
        public IReadOnlyList<string>? ModelNames { get; }

        /// <summary>
        /// Gets the kind of the failure.
        /// </summary>
        public ErrorCategory ErrorCategory { get; }
    }
}
