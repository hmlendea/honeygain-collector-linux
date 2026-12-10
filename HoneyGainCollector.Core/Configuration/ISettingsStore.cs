namespace HoneyGainCollector.Core.Configuration
{
    /// <summary>
    /// Loads and persists the settings of the collector.
    /// </summary>
    public interface ISettingsStore
    {
        /// <summary>
        /// Gets the path of the persisted settings file.
        /// </summary>
        public string FilePath { get; }

        /// <summary>
        /// Loads the persisted settings.
        /// </summary>
        /// <returns>The effective settings.</returns>
        public CollectorSettings Load();

        /// <summary>
        /// Persists the settings.
        /// </summary>
        /// <param name="settings">The settings to persist.</param>
        public void Save(CollectorSettings settings);
    }
}