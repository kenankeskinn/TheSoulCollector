namespace TheSoulCollector.Gameplay
{
    public interface ICheckpointState
    {
        void Capture();
        void Restore();
    }
}
