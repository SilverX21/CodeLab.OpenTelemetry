using System.Diagnostics.Metrics;

namespace CodeLab.OpenTelemetry.Api.Meters;

public class WeatherMeter
{
    //we will use this meter to get our metrics
    public Meter Meter { get; private set; }

    public Counter<int> ReadsCounter { get; private set; }

    public static readonly string MeterName = "Weather.Meter";

    public WeatherMeter()
    {
        //here we create our meter and our counter
        Meter = new Meter(MeterName, "1.0");
        ReadsCounter = Meter.CreateCounter<int>("weather.reads", description: "Counts the number of reads to the weather api");
    }
}