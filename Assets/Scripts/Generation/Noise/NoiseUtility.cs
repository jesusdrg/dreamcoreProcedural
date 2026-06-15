using UnityEngine;

/// <summary>
/// Ruido Perlin con octavas para terreno 2D/3D (base del Noise Router de MC 1.21).
/// </summary>
public static class NoiseUtility
{
    /// <summary>Perlin 3D aproximado combinando muestras 2D.</summary>
    public static float Perlin3D(float x, float y, float z)
    {
        float xy = Mathf.PerlinNoise(x, y);
        float yz = Mathf.PerlinNoise(y, z);
        float xz = Mathf.PerlinNoise(x, z);
        return (xy + yz + xz) / 3f;
    }

    /// <summary>FBM 2D: suma de octavas Perlin en plano XZ.</summary>
    public static float Fbm2D(
        float worldX,
        float worldZ,
        int octaves,
        float scale,
        float persistence,
        float lacunarity,
        Vector2[] offsets)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float total = 0f;
        float maxAmplitude = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (worldX + offsets[i].x) / scale * frequency;
            float sampleZ = (worldZ + offsets[i].y) / scale * frequency;
            float perlin = Mathf.PerlinNoise(sampleX, sampleZ) * 2f - 1f;
            total += perlin * amplitude;
            maxAmplitude += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxAmplitude;
    }

    /// <summary>FBM 3D para cuevas tipo cheese/spaghetti (MC 1.18+).</summary>
    public static float Fbm3D(
        float worldX,
        float worldY,
        float worldZ,
        int octaves,
        float scale,
        float persistence,
        float lacunarity,
        Vector3[] offsets)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float total = 0f;
        float maxAmplitude = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (worldX + offsets[i].x) / scale * frequency;
            float sampleY = (worldY + offsets[i].y) / scale * frequency;
            float sampleZ = (worldZ + offsets[i].z) / scale * frequency;
            float perlin = Perlin3D(sampleX, sampleY, sampleZ) * 2f - 1f;
            total += perlin * amplitude;
            maxAmplitude += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return total / maxAmplitude;
    }

    public static Vector2[] BuildOctaveOffsets2D(int seed, int octaves, int chunkWorldX, int chunkWorldZ)
    {
        System.Random random = new System.Random(seed);
        Vector2[] offsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
        {
            offsets[i] = new Vector2(
                random.Next(-100000, 100000) + chunkWorldX,
                random.Next(-100000, 100000) + chunkWorldZ);
        }
        return offsets;
    }

    public static Vector3[] BuildOctaveOffsets3D(int seed, int octaves, int chunkWorldX, int chunkWorldY, int chunkWorldZ)
    {
        System.Random random = new System.Random(seed + 9176);
        Vector3[] offsets = new Vector3[octaves];
        for (int i = 0; i < octaves; i++)
        {
            offsets[i] = new Vector3(
                random.Next(-100000, 100000) + chunkWorldX,
                random.Next(-100000, 100000) + chunkWorldY,
                random.Next(-100000, 100000) + chunkWorldZ);
        }
        return offsets;
    }
}
