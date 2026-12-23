using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Experiments.Drivers;

/// <summary>
/// SplitMix64, written out so that a draw is the same on every machine and runtime.
/// A stream is seeded with the first eight bytes (big-endian) of the SHA-256 of a text.
/// </summary>
internal struct Prng
{
    private ulong state;

    public Prng(ulong seed) => state = seed;

    public static Prng From(string text) =>
        new(BinaryPrimitives.ReadUInt64BigEndian(SHA256.HashData(Text.Bytes(text)).AsSpan(0, 8)));

    public ulong Next()
    {
        unchecked
        {
            var z = state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    /// <summary>A uniform integer in [0, bound), by rejection: a value in the incomplete last block of the 64-bit range is drawn again.</summary>
    public int Below(int bound)
    {
        if (bound <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bound));
        }

        var range = (ulong)bound;
        var rest = ((ulong.MaxValue % range) + 1) % range;
        while (true)
        {
            var value = Next();
            if (rest == 0 || value <= ulong.MaxValue - rest)
            {
                return (int)(value % range);
            }
        }
    }

    /// <summary>Fisher-Yates from the last position down: position i is swapped with a position drawn from [0, i].</summary>
    public void Shuffle<T>(IList<T> items)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var other = Below(index + 1);
            (items[index], items[other]) = (items[other], items[index]);
        }
    }
}

/// <summary>Quantiles, the bootstrap over units (clusters of cells) and the agreement of two raters.</summary>
internal static class Stats
{
    public const int Resamples = 2000;

    /// <summary>The quantile by linear interpolation between the two nearest order statistics, at position (n - 1) p.</summary>
    public static double Quantile(IReadOnlyList<double> sorted, double p)
    {
        if (sorted.Count == 0)
        {
            return double.NaN;
        }

        var position = (sorted.Count - 1) * p;
        var lower = (int)Math.Floor(position);
        var upper = Math.Min(lower + 1, sorted.Count - 1);
        return sorted[lower] + ((position - lower) * (sorted[upper] - sorted[lower]));
    }

    public static List<double> Sorted(IEnumerable<double> values)
    {
        var list = values.ToList();
        list.Sort();
        return list;
    }

    /// <summary>Cohen's kappa of two raters over yes and no. Null where it is undefined: no item, or a chance agreement of 1.</summary>
    public static double? Kappa(int bothYes, int bothNo, int onlyFirst, int onlySecond)
    {
        double all = bothYes + bothNo + onlyFirst + onlySecond;
        if (all == 0)
        {
            return null;
        }

        var (first, second) = ((bothYes + onlyFirst) / all, (bothYes + onlySecond) / all);
        var chance = (first * second) + ((1 - first) * (1 - second));
        return chance >= 1 ? null : (((bothYes + bothNo) / all) - chance) / (1 - chance);
    }

    /// <summary>
    /// The 95 % percentile interval of a statistic over units resampled with replacement.
    /// The statistic gets the indexes of one resample and returns null where it is undefined
    /// (a share with an empty denominator). Such a resample is left out.
    /// </summary>
    public static (double Low, double High)? Bootstrap(int units, string seed, Func<int[], double?> statistic)
    {
        if (units == 0)
        {
            return null;
        }

        var random = Prng.From(seed);
        var values = new List<double>(Resamples);
        var sample = new int[units];
        for (var resample = 0; resample < Resamples; resample++)
        {
            for (var index = 0; index < units; index++)
            {
                sample[index] = random.Below(units);
            }

            if (statistic(sample) is { } value)
            {
                values.Add(value);
            }
        }

        if (values.Count == 0)
        {
            return null;
        }

        values.Sort();
        return (Quantile(values, 0.025), Quantile(values, 0.975));
    }
}
