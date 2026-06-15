using UnityEngine;

/// <summary>
/// Paso noise (MC 1.21): calcula densidad 3D por voxel.
/// Positivo = sólido, negativo = aire. Permite cuevas y formas no-heightmap.
/// </summary>
public class DensityPass : IGenerationPass
{
    public void Execute(GenerationContext context)
    {
        ChunkManager settings = context.Settings;
        int originX = context.WorldOriginX;
        int originY = context.WorldOriginY;
        int originZ = context.WorldOriginZ;

        Vector3[] caveOffsets = NoiseUtility.BuildOctaveOffsets3D(
            settings.Seed, settings.CaveOctaves, originX, originY, originZ);

        Vector3[] surrealOffsets = NoiseUtility.BuildOctaveOffsets3D(
            settings.Seed + 4421, 3, originX, originY, originZ);

        for (int z = 0; z < Chunk.ChunkSize.z; z++)
        {
            for (int y = 0; y < Chunk.ChunkSize.y; y++)
            {
                for (int x = 0; x < Chunk.ChunkSize.x; x++)
                {
                    int worldX = context.ToWorldX(x);
                    int worldY = context.ToWorldY(y);
                    int worldZ = context.ToWorldZ(z);
                    int surfaceY = context.SurfaceHeight[x, z];

                    float verticalDelta = surfaceY - worldY;
                    float baseDensity = verticalDelta / settings.TerrainVerticalStretch;

                    float caveNoise = NoiseUtility.Fbm3D(
                        worldX, worldY, worldZ,
                        settings.CaveOctaves,
                        settings.CaveScale,
                        settings.Persistance,
                        settings.Lacunarity,
                        caveOffsets);

                    baseDensity += caveNoise * settings.CaveAmplitude;

                    if (context.Zone == DreamcoreZone.FloatingHills)
                    {
                        float islandNoise = NoiseUtility.Fbm3D(
                            worldX, worldY, worldZ,
                            3,
                            settings.CaveScale * 1.6f,
                            0.5f,
                            2f,
                            surrealOffsets);
                        float islandBoost = (islandNoise + context.ZoneSurreal - 0.4f) * settings.FloatingIslandStrength;
                        baseDensity += islandBoost;
                    }

                    if (worldY <= 0)
                    {
                        baseDensity += 4f;
                    }

                    context.Density[x, y, z] = baseDensity;
                }
            }
        }
    }
}
