using UnityEngine;
using UnityEngine.Events;

namespace ThreeDLazors
{
    public class GridManager : MonoBehaviour
    {
        public const int GridSize = 5;

        private GridCell[,,] cells;

        public event System.Action<Vector3Int> OnGridChanged;

        public GridCell[,,] GetAllCells() => cells;

        private void Awake()
        {
            cells = new GridCell[GridSize, GridSize, GridSize];
            for (int x = 0; x < GridSize; x++)
                for (int y = 0; y < GridSize; y++)
                    for (int z = 0; z < GridSize; z++)
                        cells[x, y, z] = GridCell.Empty;
        }

        public bool TryPlaceBlock(Vector3Int pos, BlockType type, BlockDirection dir, out GameObject blockObj)
        {
            blockObj = null;
            if (!IsValidPosition(pos)) return false;
            if (!cells[pos.x, pos.y, pos.z].IsEmpty) return false;

            cells[pos.x, pos.y, pos.z] = new GridCell(type, dir, null);
            OnGridChanged?.Invoke(pos);
            return true;
        }

        public bool TryRemoveBlock(Vector3Int pos)
        {
            if (!IsValidPosition(pos)) return false;

            var cell = cells[pos.x, pos.y, pos.z];
            if (cell.BlockObject != null)
            {
                if (Application.isPlaying)
                    Destroy(cell.BlockObject);
                else
                    DestroyImmediate(cell.BlockObject);
            }

            cells[pos.x, pos.y, pos.z] = GridCell.Empty;
            OnGridChanged?.Invoke(pos);
            return true;
        }

        public void SetBlockObject(Vector3Int pos, GameObject obj)
        {
            if (!IsValidPosition(pos)) return;
            cells[pos.x, pos.y, pos.z].BlockObject = obj;
        }

        public GridCell GetCell(Vector3Int pos)
        {
            if (!IsValidPosition(pos)) return GridCell.Empty;
            return cells[pos.x, pos.y, pos.z];
        }

        public bool IsValidPosition(Vector3Int pos)
        {
            return pos.x >= 0 && pos.x < GridSize
                && pos.y >= 0 && pos.y < GridSize
                && pos.z >= 0 && pos.z < GridSize;
        }

        // 本地网格坐标 -> 本地坐标（以 GridContainer 为原点，网格中心为原点）
        public Vector3 GridToLocal(Vector3Int gridPos)
        {
            return new Vector3(gridPos.x - 2f, gridPos.y - 2f, gridPos.z - 2f);
        }

        // 本地网格坐标 -> 世界坐标
        public Vector3 GridToWorld(Vector3Int gridPos)
        {
            return transform.TransformPoint(GridToLocal(gridPos));
        }

        // 世界坐标 -> 本地网格坐标
        public Vector3Int WorldToGrid(Vector3 worldPos)
        {
            Vector3 local = transform.InverseTransformPoint(worldPos);
            Vector3 adjusted = local + new Vector3(2f, 2f, 2f);
            return new Vector3Int(
                Mathf.RoundToInt(adjusted.x),
                Mathf.RoundToInt(adjusted.y),
                Mathf.RoundToInt(adjusted.z)
            );
        }

        // 检查列内是否有方块占据（用于高度调整冲突检测）
        public int GetHighestBlockInColumn(int x, int z)
        {
            for (int y = GridSize - 1; y >= 0; y--)
                if (!cells[x, y, z].IsEmpty)
                    return y;
            return -1;
        }
    }
}
