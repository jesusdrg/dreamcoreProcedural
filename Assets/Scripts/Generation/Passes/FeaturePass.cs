using UnityEngine;

/// <summary>
/// Paso features (MC 1.21): detalles Dreamcore — piscinas, nubes, pilares etéreos.
/// </summary>
public class FeaturePass : IGenerationPass
{
    public void Execute(GenerationContext context)
    {
        FillPoolWater(context);
        PlaceCloudClusters(context);
        PlaceEtherealPillars(context);
    }

    private static void FillPoolWater(GenerationContext context)
    {
        if (context.Zone != DreamcoreZone.PoolValley && context.ZoneMoisture < 0.55f)
        {
            return;
        }

        int waterLevel = context.Settings.PoolWaterLevel;

        for (int z = 0; z < Chunk.ChunkSize.z; z++)
        {
            for (int x = 0; x < Chunk.ChunkSize.x; x++)
            {
                int surfaceY = context.SurfaceHeight[x, z];
                if (surfaceY > waterLevel + 3)
                {
                    continue;
                }

                for (int y = 0; y < Chunk.ChunkSize.y; y++)
                {
                    int worldY = context.ToWorldY(y);
                    if (worldY > waterLevel || worldY > surfaceY)
                    {
                        continue;
                    }

                    Block current = context.Chunk.Voxels[x, y, z];
                    if (current == Block.AIR)
                    {
                        context.Chunk.Voxels[x, y, z] = Block.POOL_WATER;
                    }
                }
            }
        }
    }

    private static void PlaceCloudClusters(GenerationContext context)
    {
        if (context.Zone != DreamcoreZone.FloatingHills && context.ZoneSurreal < 0.6f)
        {
            return;
        }

        int clusterCount = context.Random.Next(0, 3);
        for (int i = 0; i < clusterCount; i++)
        {
            int localX = context.Random.Next(2, Chunk.ChunkSize.x - 2);
            int localY = context.Random.Next(Chunk.ChunkSize.y / 2, Chunk.ChunkSize.y - 2);
            int localZ = context.Random.Next(2, Chunk.ChunkSize.z - 2);

            int radius = context.Random.Next(1, 3);
            for (int dz = -radius; dz <= radius; dz++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        int px = localX + dx;
                        int py = localY + dy;
                        int pz = localZ + dz;
                        if (px < 0 || py < 0 || pz < 0 ||
                            px >= Chunk.ChunkSize.x || py >= Chunk.ChunkSize.y || pz >= Chunk.ChunkSize.z)
                        {
                            continue;
                        }

                        if (context.Chunk.Voxels[px, py, pz] != Block.AIR)
                        {
                            continue;
                        }

                        if (context.Random.Next(0, 10) > 3)
                        {
                            context.Chunk.Voxels[px, py, pz] = Block.CLOUD;
                        }
                    }
                }
            }
        }
    }

    private static void PlaceEtherealPillars(GenerationContext context)
    {
        if (context.Zone != DreamcoreZone.MistPlains && context.Zone != DreamcoreZone.PaleMeadows)
        {
            return;
        }

        int pillarCount = context.Random.Next(0, 2);
        for (int i = 0; i < pillarCount; i++)
        {
            int localX = context.Random.Next(3, Chunk.ChunkSize.x - 3);
            int localZ = context.Random.Next(3, Chunk.ChunkSize.z - 3);
            int surfaceY = context.SurfaceHeight[localX, localZ];
            int chunkBaseY = context.WorldOriginY;
            int chunkTopY = chunkBaseY + Chunk.ChunkSize.y;

            if (surfaceY < chunkBaseY || surfaceY >= chunkTopY)
            {
                continue;
            }

            int localY = surfaceY - chunkBaseY;
            int height = context.Random.Next(4, 10);

            for (int h = 0; h < height; h++)
            {
                int py = localY + h;
                if (py >= Chunk.ChunkSize.y)
                {
                    break;
                }

                context.Chunk.Voxels[localX, py, localZ] = h == height - 1 ? Block.CLOUD : Block.FOG_STONE;
            }
        }
    }
}
