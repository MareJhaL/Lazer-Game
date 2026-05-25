using UnityEngine;

namespace ThreeDLazors
{
    [System.Serializable]
    public struct GridCell
    {
        public BlockType BlockType;
        public BlockDirection Direction;
        public GameObject BlockObject;

        public bool IsEmpty => BlockType == BlockType.None;

        public GridCell(BlockType type, BlockDirection dir, GameObject obj)
        {
            BlockType = type;
            Direction = dir;
            BlockObject = obj;
        }

        public static GridCell Empty => new GridCell(BlockType.None, BlockDirection.PosX, null);
    }
}
