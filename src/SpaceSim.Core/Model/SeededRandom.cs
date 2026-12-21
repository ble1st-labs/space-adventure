namespace SpaceSim.Core.Model;

/// <summary>
/// Deterministischer, seedbarer Zufallsgenerator mit exakt der Sequenz von <c>new System.Random(seed)</c>
/// (Knuths subtraktiver Generator, wie ihn .NET aus Kompatibilität beibehält). Gleicher Startwert ⇒ gleiche Folge.
/// </summary>
public sealed class SeededRandom
{
    const int Big = int.MaxValue;
    readonly int[] _seedArray = new int[56];
    int _inext;
    int _inextp;

    /// <summary>Neuer Generator mit Startwert <paramref name="seed"/>.</summary>
    public SeededRandom(int seed)
    {
        int subtraction = seed == int.MinValue ? int.MaxValue : Math.Abs(seed);
        int mj = 161803398 - subtraction;   // Magische Zahl aus dem Goldenen Schnitt
        _seedArray[55] = mj;
        int mk = 1;
        int ii = 0;
        for (int i = 1; i < 55; i++)
        {
            if ((ii += 21) >= 55) ii -= 55;
            _seedArray[ii] = mk;
            mk = mj - mk;
            if (mk < 0) mk += Big;
            mj = _seedArray[ii];
        }
        for (int k = 1; k < 5; k++)
        {
            for (int i = 1; i < 56; i++)
            {
                int n = i + 30;
                if (n >= 55) n -= 55;
                _seedArray[i] -= _seedArray[1 + n];
                if (_seedArray[i] < 0) _seedArray[i] += Big;
            }
        }
        _inext = 0;
        _inextp = 21;
    }

    int InternalSample()
    {
        int locINext = _inext;
        if (++locINext >= 56) locINext = 1;
        int locINextp = _inextp;
        if (++locINextp >= 56) locINextp = 1;
        int retVal = _seedArray[locINext] - _seedArray[locINextp];
        if (retVal == Big) retVal--;
        if (retVal < 0) retVal += Big;
        _seedArray[locINext] = retVal;
        _inext = locINext;
        _inextp = locINextp;
        return retVal;
    }

    double Sample() => InternalSample() * (1.0 / Big);

    double GetSampleForLargeRange()
    {
        int result = InternalSample();
        if (InternalSample() % 2 == 0) result = -result;
        double d = result;
        d += Big - 1;
        d /= 2u * Big - 1;
        return d;
    }

    /// <summary>Ganze Zahl in [0, <paramref name="maxExclusive"/>).</summary>
    public int Next(int maxExclusive) => (int)(Sample() * maxExclusive);

    /// <summary>Ganze Zahl in [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>).</summary>
    public int Next(int minInclusive, int maxExclusive)
    {
        long range = (long)maxExclusive - minInclusive;
        return range <= int.MaxValue
            ? (int)(Sample() * range) + minInclusive
            : (int)((long)(GetSampleForLargeRange() * range) + minInclusive);
    }

    /// <summary>Kommazahl in [0, 1).</summary>
    public double NextDouble() => Sample();

    /// <summary>Kommazahl (float) in [0, 1).</summary>
    public float NextSingle() => (float)Sample();
}
