using System;
using UnityEngine;

namespace World.Model
{
    internal static class NoiseMapGenerator
    {
        // generates a noisemap, consisting of values between 0 and 1
        internal static float[,] GenerateNoiseMap(int height, int width, int seed, float scale, int octaves, float persistence,
            float lacunarity, Vector2 offset, Func<int, int, bool> isCellRequired)
        {
            scale = Mathf.Max(scale, 0.0001f);

            float[,] noiseMap = new float[height, width];

            var prng = new System.Random(seed);
            var octaveOffsets = new Vector2[octaves];
            for (int i = 0; i < octaves; i++) {
                // when getting too big values PerlinNoise returns the same values, so we use range [-100000, 100000]
                // to prevent it and adding offset to scroll through the noise
                float offsetX = prng.Next(-100000, 100000) + offset.x;
                float offsetY = prng.Next(-100000, 100000) + offset.y;
                octaveOffsets[i] = new Vector2(offsetX, offsetY);
            }

            float minNoise = float.MaxValue;
            float maxNoise = float.MinValue;
            float halfWidth = width * 0.5f;
            float halfHeight = height * 0.5f;

            for (int j = 0; j < height; j++) {
                for (int i = 0; i < width; i++) {
                    if (!isCellRequired(j, i)) {
                        continue;
                    }
                    // start values
                    float amplitude = 1;
                    float frequency = 1;
                    float noise = 0;

                    foreach (var octaveOffset in octaveOffsets) {
                        // * frequency means, that the higher the frequency, the further apart the sample points will be
                        // which means that height values will change more rapidly
                        // then + octaveOffsets to randomize the result
                        // also - half<mapSize> to scale map from center
                        float sampleX = (i - halfWidth) / scale * frequency + octaveOffset.x;
                        float sampleY = (j - halfHeight) / scale * frequency + octaveOffset.y;

                        // PerlinNoise values is in range [0, 1], so we (* 2 - 1) for changing range to [-1, 1]
                        float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1;
                        noise += perlinValue * amplitude;

                        // persistence is in range [0, 1] - decreases each octave
                        amplitude *= persistence;
                        // frequency increases each octave, since lacunarity should be > 1
                        frequency *= lacunarity;
                    }

                    maxNoise = Mathf.Max(maxNoise, noise);
                    minNoise = Mathf.Min(minNoise, noise);
                    noiseMap[j, i] = noise;
                }
            }

            // normalizing noise values
            for (int j = 0; j < height; j++) {
                for (int i = 0; i < width; i++) {
                    if (isCellRequired(j, i)) {
                        noiseMap[j, i] = Mathf.InverseLerp(minNoise, maxNoise, noiseMap[j, i]);
                    }
                }
            }

            return noiseMap;
        }
    }
}