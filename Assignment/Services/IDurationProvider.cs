namespace Assignment.Services
{
    /// <summary>Supplies the execution time (in seconds) of a newly created worker.</summary>
    public interface IDurationProvider
    {
        int NextDuration();
    }
}
