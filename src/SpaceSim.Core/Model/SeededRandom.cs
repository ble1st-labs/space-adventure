namespace SpaceSim.Core.Model;

/// <summary>Deterministischer, seedbarer Zufallsgenerator (SplitMix64) für reproduzierbare Abläufe in Simulation, Werkzeugen und Tests.</summary>
public sealed class SeededRandom
{
    ulong _s;

    /// <summary>Neuer Generator mit Startwert <paramref name="seed"/> (gleicher Startwert ⇒ gleiche Folge).</summary>
    public SeededRandom(int seed) => _s = (ulong)unchecked((uint)seed) * 0x9E3779B97F4A7C15UL + 0x123456789ABCDEFUL;

    ulong NextU64()
    {
        _s += 0x9E3779B97F4A7C15UL;
        ulong z = _s;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    /// <summary>Ganze Zahl in [0, <paramref name="maxExclusive"/>).</summary>
    public int Next(int maxExclusive) => (int)(NextU64() % (ulong)maxExclusive);

    /// <summary>Ganze Zahl in [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>).</summary>
    public int Next(int minInclusive, int maxExclusive) => minInclusive + (int)(NextU64() % (ulong)(maxExclusive - minInclusive));

    /// <summary>Kommazahl in [0, 1).</summary>
    public double NextDouble() => (NextU64() >> 11) * (1.0 / (1UL << 53));

    /// <summary>Kommazahl (float) in [0, 1).</summary>
    public float NextSingle() => (NextU64() >> 40) * (1f / (1UL << 24));
}
