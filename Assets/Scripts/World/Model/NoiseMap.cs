using System;
using UnityEngine;

namespace World.Model
{
    public static class NoiseMap
    {
        // generates a noisemap, consisting of values between 0 and 1
        public static float[,] GenerateNoiseMap(int mapSize, int seed, float scale, int octaves, float persistence,
            float lacunarity, Vector2 offset, Func<int, int, bool> isCellRequired)
        {
            float[,] noiseMap = new float[mapSize, mapSize];
            var prng = new System.Random(seed);
            var octaveOffsets = new Vector2[octaves];
            for (int i = 0; i < octaves; i++) {
                // when getting too big values PerlinNoise returns the same values, so we use range [-100000, 100000] to prevent it
                // and adding offset to scroll through the noise
                float offsetX = prng.Next(-100000, 100000) + offset.x;
                float offsetY = prng.Next(-100000, 100000) + offset.y;
                octaveOffsets[i] = new Vector2(offsetX, offsetY);
            }

            scale = Mathf.Max(scale, 0.0001f);
            float minNoiseHeight = float.MaxValue;
            float maxNoiseHeight = float.MinValue;
            float halfWidth = mapSize * 0.5f;
            float halfHeight = mapSize * 0.5f;

            for (int y = 0; y < mapSize; y++) {
                for (int x = 0; x < mapSize; x++) {
                    if (!isCellRequired(x, y)) {
                        continue;
                    }
                    // start values
                    float amplitude = 1;
                    float frequency = 1;
                    float noiseHeight = 0;

                    for (int i = 0; i < octaves; i++) {
                        // * frequency means, that the higher the frequency, the further apart the sample points will be
                        // which means that height values will change more rapidly
                        // then + octaveOffsets to randomize the result
                        // also - half<mapSize> to scale map from center
                        float sampleX = (x - halfWidth) / scale * frequency + octaveOffsets[i].x;
                        float sampleY = (y - halfHeight) / scale * frequency + octaveOffsets[i].y;

                        // PerlinNoise values is in range [0, 1], so we (* 2 - 1) for changing range to [-1, 1]
                        float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1;
                        noiseHeight += perlinValue * amplitude;

                        // persistence is in range [0, 1] - decreases each octave
                        amplitude *= persistence;
                        // frequency increases each octave, since lacunarity should be > 1
                        frequency *= lacunarity;
                    }

                    maxNoiseHeight = Mathf.Max(maxNoiseHeight, noiseHeight);
                    minNoiseHeight = Mathf.Min(minNoiseHeight, noiseHeight);
                    noiseMap[x, y] = noiseHeight;
                }
            }

            // after getting the actual range of noise values, we loop through all noiseMap values again to normalize them
            for (int y = 0; y < mapSize; y++) {
                for (int x = 0; x < mapSize; x++) {
                    if (isCellRequired(x, y)) {
                        // InverseLerp returns range [0, 1], so,
                        // if noiseMap[x, y] == minNoiseHeight => 0
                        // if noiseMap[x, y] == maxNoiseHeight => 1
                        noiseMap[x, y] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, noiseMap[x, y]);
                    }
                }
            }

            return noiseMap;
        }
    }
}