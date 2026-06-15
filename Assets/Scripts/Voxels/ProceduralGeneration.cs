using System;
using System.Threading;
using UnityEngine;

/// <summary>
/// Punto de entrada legacy: delega al pipeline MC 1.21 + Dreamcore.
/// </summary>
public static class ProceduralGeneration
{
    public static void AsyncGenerateChunk(Chunk chunk, Action callback)
    {
        new Thread(() =>
        {
            ChunkManager settings = ChunkManager.Instance;
            GenerationContext context = new GenerationContext(chunk, settings, settings.Seed);
            WorldGenPipeline.Generate(context);

            chunk.Zone = context.Zone;
            chunk.Generated = true;
            Thread.MemoryBarrier();
            callback();
            chunk.AsyncFinished = true;
            Thread.MemoryBarrier();
        }).Start();
    }
}
