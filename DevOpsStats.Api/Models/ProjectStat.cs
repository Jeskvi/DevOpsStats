namespace DevOpsStats.Api.Models
{
    /// <summary>
    ///  provides a data model for storing statistics about Azure DevOps projects, including counts of features and bugs at specific timestamps.
    /// </summary>
    public class ProjectStat
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public int FeatureCount { get; set; }
        public int BugCount { get; set; }
    }
}