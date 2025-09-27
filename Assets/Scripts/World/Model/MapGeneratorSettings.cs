using UnityEngine;

namespace World.Model
{
    [CreateAssetMenu(fileName = "MapSettings", menuName = "Game/Map Settings")]
    public class MapGeneratorSettings : ScriptableObject
    {
        public int Seed;
        public int Width;
        public int Height;
        public float NoiseScale;
        public int Octaves;
        [Range(0, 1)] public float Persistence;
        public float Lacunarity;
        public Vector2 Offset;
    }
}