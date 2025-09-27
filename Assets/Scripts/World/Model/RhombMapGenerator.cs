using World.Shared;

namespace World.Model
{
    public class RhombMapGenerator : IMapGenerator
    {
        private readonly MapGeneratorSettings _settings;
        private readonly MapTerrainAltitudeSettings _altitudeSettings;
        private MapData _mapData;
        private int _mapSize;

        public RhombMapGenerator(MapGeneratorSettings settings, MapTerrainAltitudeSettings altitudeSettings)
        {
            _settings = settings;
            _altitudeSettings =  altitudeSettings;
        }

        public IMapData GetMapData()
        {
            _mapData ??= GenerateMapData();
            return _mapData;
        }

        private MapData GenerateMapData()
        {
            _mapSize = _settings.Height + _settings.Width - 1;
            float[,] noiseMap = NoiseMapGenerator.GenerateNoiseMap(_mapSize, _mapSize, _settings.Seed, _settings.NoiseScale,
                _settings.Octaves, _settings.Persistence, _settings.Lacunarity, _settings.Offset, IsCellInGrid);

            var cells = new MapCell[_mapSize, _mapSize];

            for (int j = 0; j < _mapSize; j++) {
                for (int i = 0; i < _mapSize; i++) {
                    if (!IsCellInGrid(j, i)) {
                        cells[j, i] = new MapCell() { Type = TerrainType.None };
                        continue;
                    }
                    float noise = noiseMap[j, i];
                    cells[j, i] = new MapCell() { Height = noise, Type = GetMapCellType(noise) };
                }
            }
            return new MapData(cells);
        }

        private TerrainType GetMapCellType(float altitude)
        {
            foreach (var data in _altitudeSettings.Altitudes) {
                if (altitude <= data.MaxAltitude) {
                    return data.TerrainType;
                }
            }
            return TerrainType.None;
        }

        private bool IsCellInGrid(int y, int x)
        {
            return x + y >= _settings.Height - 1 && // left bottom
                   _mapSize + x - y >= _settings.Width && // left top
                   _mapSize - x + y >= _settings.Width && // right bottom
                   (_mapSize - 1) * 2 - x - y >= _settings.Height - 1; // right top
        }

        private class MapData : IMapData
        {
            public MapData(MapCell[,] mapCells)
            {
                Cells = mapCells;
            }

            public MapCell[,] Cells { get; }
        }
    }
}