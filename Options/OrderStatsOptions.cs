using System;

namespace PipelineLab.Options;

public class OrderStatsOptions
{
    public int IntervalSeconds {get; set;} = 10;

    public const string SectionName = "OrderStats";
}
