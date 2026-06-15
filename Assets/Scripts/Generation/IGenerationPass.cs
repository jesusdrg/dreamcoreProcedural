/// <summary>
/// Un paso del pipeline de worldgen (estilo etapas MC 1.21: biomes → noise → surface → features).
/// </summary>
public interface IGenerationPass
{
    void Execute(GenerationContext context);
}
