using System;
using System.Collections.Generic;
using UnityEngine;
using World.Model;
using World.Shared;

// class for diagonal-shape map generation.
namespace World.View
{
    public class WorldGenerator : MonoBehaviour
    {
        // objects
        [Header("Objects")]
        [SerializeField] GameObject Grid;
        Grid _gridComponent;

        // tiles
        [HideInInspector] public const float TileSize = 1; // scale of a square side(x & z) of a tile, can be serialized, if needed
        [HideInInspector] public const float TileHeightModifier = 0.05f;
        [Serializable]
        class TileHeight {
            [SerializeField] Tile _tile;
            [SerializeField] float _height;

            public Tile Tile => _tile;
            public float Height => _height;
        }
        [SerializeField] TileHeight[] _tileSet;     // tiles to spawn, divided by height levels
        Dictionary<Vector2Int, TileComponent> _tiles = new Dictionary<Vector2Int, TileComponent>(); // spawned tiles
        public Dictionary<Vector2Int, TileComponent> Tiles { get => _tiles; }

        private Vector2Int _firstCellIndex;
        private Vector2Int _lastCellIndex;

        public void Initialize()
        {
            _gridComponent = Grid.GetComponent<Grid>();
            _gridComponent.cellSize = new Vector3(TileSize, 1, TileSize);
        }

        private void SetTileSize(GameObject tile)
        {
            tile.transform.localScale = _gridComponent.cellSize;
        }

        private Tile GetTileByHeight(float height)
        {
            if (_tileSet is null) {
                Debug.LogError("TileSet for terrain generation is empty");
                return null;
            }

            for (int i = 0; i < _tileSet.Length; i++) {
                if (height <= _tileSet[i].Height) {
                    return _tileSet[i].Tile;
                }
            }
            Debug.LogError($"Tile with height < {height} not found.");
            return null;
        }

        private TileComponent SpawnTile(int x, int y, float height)
        {
            var cell = new Vector3Int(x, 0, y);
            var worldPos = _gridComponent.CellToWorld(cell);

            Tile tileToSpawn = GetTileByHeight(height);
            if (tileToSpawn is null) {
                Debug.LogError("There is no tile to spawn.");
                return null;
            }

            var tileSpawned = Instantiate(tileToSpawn.Prefab, worldPos, Quaternion.identity, _gridComponent.transform);
            SetTileSize(tileSpawned);

            TileComponent tileComponent = tileSpawned.GetComponent<TileComponent>();
            tileComponent.Initialize(tileToSpawn);

            return tileComponent;
        }

        private void GenerateTerrain(IMapData mapData)
        {
            int height = mapData.Cells.GetLength(0);
            int width = mapData.Cells.GetLength(1);
            for (int j = 0; j < height; j++) {
                for (int i = 0; i < width; i++) {
                    var cell = mapData.Cells[j, i];
                    if (cell.Type != TerrainType.None) {
                        Tiles.Add(new Vector2Int(i, j), SpawnTile(i, j, cell.Height));
                    }
                }
            }

            for (int i = 0; i < width; i++) {
                if (mapData.Cells[0, i].Type != TerrainType.None) {
                    _firstCellIndex = new Vector2Int(i, 0);
                    break;
                }
            }

            for (int i = width - 1; i >= 0; i--) {
                if (mapData.Cells[height - 1, i].Type != TerrainType.None) {
                    _lastCellIndex = new Vector2Int(i, height - 1);
                    break;
                }
            }

            Debug.Log("Terrain created.");
        }

        private bool IsValid()
        {
            foreach (var element in _tileSet) {
                if (element.Tile is null) {
                    Debug.LogError("TileSet for terrain is empty. Generation cancelled.");
                    return false;
                }
            }
            return true;
        }

        public void GenerateWorld(IMapData mapData)
        {
            if (!IsValid()) {
                return;
            }

            GenerateTerrain(mapData);
            GameManager.Instance.TerrainDecorator.Decorate(Tiles);
        }

        // get left bottom (minX, minY) and right top (maxX, maxY) corners world positions of rhomb map
        public Vector3[] GetBoundaryCorners()
        {
            return new[] {
                Tiles[_firstCellIndex].gameObject.transform.position,
                Tiles[_lastCellIndex].gameObject.transform.position
            };
        }
    }
}
