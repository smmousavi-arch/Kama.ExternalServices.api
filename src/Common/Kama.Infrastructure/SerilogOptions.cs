namespace Kama.Infrastructure;

public class SerilogOptions
{
    public static string SectionName => "Serilog";

    public List<SerilogSkin> WriteTo { get; set; }

    public class SerilogSkin
    {
        public string Name { get; set; }

        public SerilogSkinArgs Args { get; set; }

        public class SerilogSkinArgs
        {
            public string NodeUris { get; set; }
        }
    }
}

