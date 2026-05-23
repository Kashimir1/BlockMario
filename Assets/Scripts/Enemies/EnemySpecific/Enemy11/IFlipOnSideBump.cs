public interface IFlipOnSideBump
{
    bool IsFlipped { get; }
    void FlipFromSide(Player player);
}