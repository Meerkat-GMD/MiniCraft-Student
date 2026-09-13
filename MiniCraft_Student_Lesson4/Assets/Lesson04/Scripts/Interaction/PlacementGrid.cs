using UnityEngine;

namespace MiniCraft
{
    public static class PlacementGrid
    {
        public static Vector3Int GetAdjacentCell(Vector3 blockCenter, Vector3 hitNormal)
        {
            return Vector3Int.RoundToInt(blockCenter) + GetFaceDirection(hitNormal);
        }

        public static Vector3 ToWorld(Vector3Int cell)
        {
            return cell;
        }

        private static Vector3Int GetFaceDirection(Vector3 normal)
        {
            var absolute = new Vector3(
                Mathf.Abs(normal.x),
                Mathf.Abs(normal.y),
                Mathf.Abs(normal.z));

            if (absolute.x >= absolute.y && absolute.x >= absolute.z)
            {
                return new Vector3Int(normal.x >= 0f ? 1 : -1, 0, 0);
            }

            if (absolute.y >= absolute.z)
            {
                return new Vector3Int(0, normal.y >= 0f ? 1 : -1, 0);
            }

            return new Vector3Int(0, 0, normal.z >= 0f ? 1 : -1);
        }
    }
}
