using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Text;

BenchmarkRunner.Run<ShipmentTextBenchmarks>();

[MemoryDiagnoser]
public class ShipmentTextBenchmarks
{
    private const string ShipmentLine =
        "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)] public int LineCount { get; set; }

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string result = "";

        for (int i = 0; i < LineCount; i++)
        {
            if (i > 0)
                result += Environment.NewLine;

            result += ShipmentLine;
        }

        return result;
    }

    [Benchmark]
    public string Builder()
    {
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < LineCount; i++)
        {
            if (i > 0)
                result.AppendLine();

            result.Append(ShipmentLine);
        }

        return result.ToString();
    }

    [Benchmark]
    public string BuilderWithCapacity()
    {
        int capacity =
            (ShipmentLine.Length * LineCount) +
            (Environment.NewLine.Length * (LineCount - 1));

        StringBuilder result = new StringBuilder(capacity);

        for (int i = 0; i < LineCount; i++)
        {
            if (i > 0)
                result.AppendLine();

            result.Append(ShipmentLine);
        }

        return result.ToString();
    }
}