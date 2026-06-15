/// <summary>
/// Pipeline MC 1.21: zone → density → surface → features.
/// </summary>
public static class WorldGenPipeline
{
    private static readonly IGenerationPass[] Passes =
    {
        new ZonePass(),
        new DensityPass(),
        new SurfacePass(),
        new FeaturePass()
    };

    public static void Generate(GenerationContext context)
    {
        for (int i = 0; i < Passes.Length; i++)
        {
            Passes[i].Execute(context);
        }
    }
}
