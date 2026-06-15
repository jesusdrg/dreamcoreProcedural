using UnityEngine;

/// <summary>
/// Paso surface (MC 1.21): convierte densidad positiva en bloques Dreamcore según zona y profundidad.
/// </summary>
public class SurfacePass : IGenerationPass
{
    public void Execute(GenerationContext context)
    {
        for (int z = 0; z < Chunk.ChunkSize.z; z++)
        {
            for (int y = 0; y < Chunk.ChunkSize.y; y++)
            {
                for (int x = 0; x < Chunk.ChunkSize.x; x++)
                {
                    if (context.Density[x, y, z] <= 0f)
                    {
                        context.Chunk.Voxels[x, y, z] = Block.AIR;
                        continue;
                    }

                    int worldY = context.ToWorldY(y);
                    int surfaceY = context.SurfaceHeight[x, z];
                    int depthBelowSurface = surfaceY - worldY;

                    context.Chunk.Voxels[x, y, z] = ResolveBlock(
                        context.Zone, depthBelowSurface, worldY, context.Settings.PoolWaterLevel);
                }
            }
        }
    }

    private static Block ResolveBlock(DreamcoreZone zone, int depthBelowSurface, int worldY, int poolWaterLevel)
    {
        if (depthBelowSurface <= 0)
        {
            return ResolveSurfaceBlock(zone, worldY, poolWaterLevel);
        }

        if (depthBelowSurface <= 3)
        {
            return zone == DreamcoreZone.PoolValley ? Block.WET_SAND : Block.PALE_DIRT;
        }

        return Block.FOG_STONE;
    }

    private static Block ResolveSurfaceBlock(DreamcoreZone zone, int worldY, int poolWaterLevel)
    {
        switch (zone)
        {
            case DreamcoreZone.PoolValley:
                return worldY <= poolWaterLevel ? Block.WET_SAND : Block.PALE_GRASS;
            case DreamcoreZone.FloatingHills:
                return Block.PALE_GRASS;
            case DreamcoreZone.PaleMeadows:
                return Block.PALE_GRASS;
            default:
                return Block.MIST_GRASS;
        }
    }
}
