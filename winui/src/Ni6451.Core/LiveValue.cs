using System.Globalization;

namespace Ni6451.Core;

/// <summary>
/// The voltage printed on each live trace: the mean of the newest samples, formatted to the
/// millivolt. Kept out of the UI so the self-test can check it on any platform.
/// </summary>
public static class LiveValue
{
    /// <summary>Number of display-rate samples covered by <see cref="AppConfig.LiveValueAverageMs"/>.</summary>
    public static int AverageSampleCount
        => Math.Max(1, AppConfig.DisplayRateHz * AppConfig.LiveValueAverageMs / 1000);

    /// <summary>Mean of the last <paramref name="count"/> samples, or of all of them if there are fewer.</summary>
    public static double TailMean(ReadOnlySpan<double> samples, int count)
    {
        if (samples.IsEmpty) return double.NaN;
        int n = Math.Clamp(count, 1, samples.Length);
        double sum = 0;
        foreach (double v in samples[^n..]) sum += v;
        return sum / n;
    }

    /// <summary>
    /// Signed, three decimals, in volts: "+1.235 V", "-0.012 V". A value that rounds to zero
    /// prints as "+0.000 V" rather than "-0.000 V", and the sign is always present, so the text
    /// keeps its width as the value crosses zero.
    /// </summary>
    public static string Format(double volts)
        => volts.ToString("+0.000;-0.000;+0.000", CultureInfo.InvariantCulture) + " V";
}
