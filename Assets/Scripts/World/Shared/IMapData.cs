namespace World.Shared
{
    public enum TerrainType
    {
        None,
        Water,
        Shallow,
        Land,
        Reef
    }

    public struct MapCell
    {
        public float Height;
        public TerrainType Type;
    }

    public interface IMapData
    {
        public MapCell[,] Cells { get; }
    }
}