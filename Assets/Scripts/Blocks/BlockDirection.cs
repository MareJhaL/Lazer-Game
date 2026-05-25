using UnityEngine;

namespace ThreeDLazors
{
    public enum BlockDirection
    {
        PosX,
        NegX,
        PosY,
        NegY,
        PosZ,
        NegZ
    }

    public static class BlockDirectionHelper
    {
        public static Vector3Int ToVector(BlockDirection dir)
        {
            return dir switch
            {
                BlockDirection.PosX => Vector3Int.right,
                BlockDirection.NegX => Vector3Int.left,
                BlockDirection.PosY => Vector3Int.up,
                BlockDirection.NegY => Vector3Int.down,
                BlockDirection.PosZ => Vector3Int.forward,
                BlockDirection.NegZ => Vector3Int.back,
                _ => Vector3Int.zero
            };
        }

        public static BlockDirection FromVector(Vector3Int v)
        {
            if (v == Vector3Int.right)  return BlockDirection.PosX;
            if (v == Vector3Int.left)   return BlockDirection.NegX;
            if (v == Vector3Int.up)     return BlockDirection.PosY;
            if (v == Vector3Int.down)   return BlockDirection.NegY;
            if (v == Vector3Int.forward) return BlockDirection.PosZ;
            if (v == Vector3Int.back)   return BlockDirection.NegZ;
            return BlockDirection.PosX;
        }

        public static Quaternion ToRotation(BlockDirection dir)
        {
            return dir switch
            {
                BlockDirection.PosX => Quaternion.LookRotation(Vector3.right, Vector3.up),
                BlockDirection.NegX => Quaternion.LookRotation(Vector3.left, Vector3.up),
                BlockDirection.PosY => Quaternion.LookRotation(Vector3.forward, Vector3.up),
                BlockDirection.NegY => Quaternion.LookRotation(Vector3.forward, Vector3.down),
                BlockDirection.PosZ => Quaternion.LookRotation(Vector3.forward, Vector3.up),
                BlockDirection.NegZ => Quaternion.LookRotation(Vector3.back, Vector3.up),
                _ => Quaternion.identity
            };
        }

        public static BlockDirection GetNextDirection(BlockDirection current)
        {
            // 绕 Y 轴循环旋转（4个水平方向）
            BlockDirection[] cycle = { BlockDirection.PosX, BlockDirection.PosZ,
                                       BlockDirection.NegX, BlockDirection.NegZ };
            int idx = System.Array.IndexOf(cycle, current);
            if (idx >= 0) return cycle[(idx + 1) % cycle.Length];

            // 如果是 PosY/NegY，切换到 PosX
            return BlockDirection.PosX;
        }

        public static Vector3Int[] AllVectors => new[]
        {
            Vector3Int.right, Vector3Int.left,
            Vector3Int.up, Vector3Int.down,
            Vector3Int.forward, Vector3Int.back
        };

        public static BlockDirection GetOpposite(BlockDirection dir)
        {
            return dir switch
            {
                BlockDirection.PosX => BlockDirection.NegX,
                BlockDirection.NegX => BlockDirection.PosX,
                BlockDirection.PosY => BlockDirection.NegY,
                BlockDirection.NegY => BlockDirection.PosY,
                BlockDirection.PosZ => BlockDirection.NegZ,
                BlockDirection.NegZ => BlockDirection.PosZ,
                _ => BlockDirection.PosX
            };
        }
    }
}
