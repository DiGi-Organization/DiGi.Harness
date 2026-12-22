namespace DiGi.Harness.Enums
{
    /// <summary>
    /// What the test of a user's model found. The numbers are those of <c>UserModelTestResult</c>, which the user service stores.
    /// </summary>
    public enum ModelTestOutcome
    {
        /// <summary>
        /// The test could not tell (the service's limit, or a configuration that cannot be used); nothing is stored.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// The model answered and called a tool.
        /// </summary>
        Works = 1,

        /// <summary>
        /// The model answers but cannot use tools.
        /// </summary>
        ChatOnly = 2,

        /// <summary>
        /// The instructions and tool descriptions do not fit into the model's context.
        /// </summary>
        ContextTooSmall = 3,

        /// <summary>
        /// The service refused the key.
        /// </summary>
        KeyRefused = 4,

        /// <summary>
        /// No usable answer.
        /// </summary>
        NoAnswer = 5,
    }
}
