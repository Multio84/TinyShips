using System.Collections.Generic;
using UnityEngine;
using World.Shared;

namespace World.Model
{
    [System.Serializable]
    public class TerrainAltitudeData
    {
        public TerrainType TerrainType;
        public float MaxAltitude;
    }

    [CreateAssetMenu(fileName = "TerrainAltitudeSettings", menuName = "Game/Terrain Altitude Settings")]
    public class MapTerrainAltitudeSettings : ScriptableObject
    {
        [SerializeField] public List<TerrainAltitudeData> Altitudes = new();
    }
}