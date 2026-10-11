namespace FixTrack.Enums
{
    public enum JobStatus
    {
        New,
        [System.ComponentModel.DataAnnotations.Display(Name = "In progress")]
        InProgress,
        [System.ComponentModel.DataAnnotations.Display(Name = "Ready for collection")]
        ReadyForCollection,
        Collected,
        Cancelled
    }
}
