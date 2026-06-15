using UnityEngine;

/// <summary>
/// Paso biomes (MC 1.21): resuelve zona Dreamcore y altura preliminar de superficie por columna.
/// No coloca bloques todavía.
/// </summary>
public class ZonePass : IGenerationPass
{
    public void Execute(GenerationContext context)
    {
        ChunkManager settings = context.Settings;
        int seed = settings.Seed;
        int originX = context.WorldOriginX;
        int originZ = context.WorldOriginZ;

        float centerX = originX + Chunk.ChunkSize.x * 0.5f;
        float centerZ = originZ + Chunk.ChunkSize.z * 0.5f;

        float moisture = Mathf.PerlinNoise(
            (centerX + seed * 0.31f) / settings.ZoneScale,
            (centerZ + seed * 0.17f) / settings.ZoneScale);
        float surreal = Mathf.PerlinNoise(
            (centerX + seed * 0.53f + 5000f) / settings.ZoneScale,
            (centerZ + seed * 0.41f + 5000f) / settings.ZoneScale);

        context.ZoneMoisture = moisture;
        context.ZoneSurreal = surreal;
        context.Zone = ResolveZone(moisture, surreal);

        Vector2[] terrainOffsets = NoiseUtility.BuildOctaveOffsets2D(
            seed, settings.Octaves, originX, originZ);

        for (int z = 0; z < Chunk.ChunkSize.z; z++)
        {
            for (int x = 0; x < Chunk.ChunkSize.x; x++)
            {
                float worldX = context.ToWorldX(x);
                float worldZ = context.ToWorldZ(z);

                float heightNoise = NoiseUtility.Fbm2D(
                    worldX, worldZ,
                    settings.Octaves,
                    settings.Scale,
                    settings.Persistance,
                    settings.Lacunarity,
                    terrainOffsets);

                float normalized = (heightNoise + 1f) * 0.5f;
                normalized = ApplyZoneHeightBias(normalized, context.Zone);

                int surfaceY = Mathf.RoundToInt(
                    Mathf.Lerp(settings.MinSurfaceY, settings.MaxSurfaceY, normalized));
                context.SurfaceHeight[x, z] = Mathf.Clamp(surfaceY, 1, Chunk.WorldHeight - 2);
            }
        }
    }

    private static DreamcoreZone ResolveZone(float moisture, float surreal)
    {
        if (surreal > 0.72f) return DreamcoreZone.FloatingHills;
        if (moisture > 0.68f) return DreamcoreZone.PoolValley;
        if (moisture < 0.32f && surreal < 0.45f) return DreamcoreZone.PaleMeadows;
        return DreamcoreZone.MistPlains;
    }

    private static float ApplyZoneHeightBias(float normalized, DreamcoreZone zone)
    {
        switch (zone)
        {
            case DreamcoreZone.PoolValley:
                return normalized * 0.55f + 0.05f;
            case DreamcoreZone.FloatingHills:
                return normalized * 0.85f + 0.12f;
            case DreamcoreZone.PaleMeadows:
                return normalized * 0.65f + 0.18f;
            default:
                return normalized * 0.75f + 0.12f;
        }
    }
}
