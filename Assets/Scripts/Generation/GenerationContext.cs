using UnityEngine;

/// <summary>
/// Estado compartido entre pasos de generación para un chunk concreto.
/// </summary>
public class GenerationContext
{
    public Chunk Chunk { get; }
    public ChunkManager Settings { get; }
    public System.Random Random { get; }

    /// <summary>Zona Dreamcore dominante del chunk.</summary>
    public DreamcoreZone Zone { get; set; }

    /// <summary>Humedad 0–1 usada para piscinas y arena húmeda.</summary>
    public float ZoneMoisture { get; set; }

    /// <summary>Surrealismo 0–1 usado para islas flotantes y nubes.</summary>
    public float ZoneSurreal { get; set; }

    /// <summary>Altura de superficie preliminar por columna (coordenadas de mundo en Y).</summary>
    public int[,] SurfaceHeight { get; }

    /// <summary>Campo de densidad 3D; positivo = sólido, negativo = aire.</summary>
    public float[,,] Density { get; }

    public int WorldOriginX => Chunk.Index.x * Chunk.ChunkSize.x;
    public int WorldOriginY => Chunk.Index.y * Chunk.ChunkSize.y;
    public int WorldOriginZ => Chunk.Index.z * Chunk.ChunkSize.z;

    public GenerationContext(Chunk chunk, ChunkManager settings, int seed)
    {
        Chunk = chunk;
        Settings = settings;
        Random = new System.Random(seed + chunk.Index.x * 374761393 + chunk.Index.y * 668265263 + chunk.Index.z * 1274126177);

        int sizeX = Chunk.ChunkSize.x;
        int sizeY = Chunk.ChunkSize.y;
        int sizeZ = Chunk.ChunkSize.z;
        SurfaceHeight = new int[sizeX, sizeZ];
        Density = new float[sizeX, sizeY, sizeZ];
    }

    public int ToWorldX(int localX) => WorldOriginX + localX;
    public int ToWorldY(int localY) => WorldOriginY + localY;
    public int ToWorldZ(int localZ) => WorldOriginZ + localZ;
}
