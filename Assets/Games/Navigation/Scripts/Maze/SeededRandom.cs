/// <summary>
/// Our own small random number generator (SplitMix64) instead of System.Random, so a seed
/// gives the same numbers in every Unity version and on every platform.
/// </summary>
public class SeededRandom
{
    ulong state;

    /// <param name="stream">Different streams of the same seed give unrelated numbers (the layout uses one per try, the torches use their own).</param>
    public SeededRandom(int seed, int stream)
    {
        // Mix both numbers well, so neighbouring seeds and streams give unrelated numbers
        state = Scramble(Scramble((ulong)(uint)seed) ^ Scramble((ulong)stream + 1));
    }

    /// <summary>A number from 0 up to, not including, <paramref name="limit"/>.</summary>
    public int Next(int limit)
    {
        return (int)(NextValue() % (ulong)limit);
    }

    ulong NextValue()
    {
        state += 0x9E3779B97F4A7C15UL;
        return Scramble(state);
    }

    static ulong Scramble(ulong value)
    {
        value += 0x9E3779B97F4A7C15UL;
        value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
        value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
        return value ^ (value >> 31);
    }
}
