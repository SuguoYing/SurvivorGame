using UnityEngine;
using UnityEngine.Tilemaps;
using ToolKit.Attributes;

namespace SurvivorGame
{
    public class StageTilemapChunk:AbstractStageChunk
    {
        [SerializeField] private Tilemap tilemap;
        [Tooltip("区块尺寸")]
        [SerializeField] private Vector2 chunkSize = new(20, 20);
        /// <summary>
        /// 区块大小（固定矩形）
        /// </summary>
        public override Vector2 Size => chunkSize;

        /// <summary>
        /// 获取当前 Tilemap 的尺寸信息（类似 SpriteRenderer 的 Size）
        /// </summary>
        [InspectorButton("获取 Tilemap Size")]
        private void GetTilemapSize()
        {
            if (tilemap == null)
            {
                Debug.LogWarning($"[<color=yellow>{nameof(StageTilemapChunk)}</color>] Tilemap 未设置！");
                return;
            }

            // 获取 Tilemap 的 Cell Bounds（包含所有绘制了 Tile 的格子）
            BoundsInt cellBounds = tilemap.cellBounds;

            // 获取 Tilemap 的缩放（类似 Sprite 的 Pixels Per Unit）
            Vector3 tilemapScale = tilemap.transform.lossyScale;
            Vector3 cellSize = tilemap.cellSize;

            // 计算实际世界单位尺寸（类似 SpriteRenderer.size）
            // Size = 格子数量 × 格子尺寸 × Tilemap 缩放
            Vector2 sizeInWorldUnits = new Vector2(
                cellBounds.size.x * cellSize.x * tilemapScale.x,
                cellBounds.size.y * cellSize.y * tilemapScale.y
            );

            // 计算边界框（类似 SpriteRenderer.bounds）
            Bounds localBounds = tilemap.localBounds;
            Bounds worldBounds = new Bounds(
                tilemap.transform.TransformPoint(localBounds.center),
                Vector3.Scale(localBounds.size, tilemapScale)
            );

            Debug.Log($"[<color=cyan>{nameof(StageTilemapChunk)}</color>] <b>{gameObject.name}</b> 的 Tilemap 尺寸信息:\n\n" +
                      $"<color=yellow>【核心尺寸 - 类似 SpriteRenderer.size】</color>\n" +
                      $"<b>Size (World Units):</b> {sizeInWorldUnits}\n" +
                      $"  - Width:  {sizeInWorldUnits.x:F2}\n" +
                      $"  - Height: {sizeInWorldUnits.y:F2}\n\n" +
                      $"<color=green>【格子信息】</color>\n" +
                      $"Cell Bounds: {cellBounds}\n" +
                      $"  - 格子数量: ({cellBounds.size.x}, {cellBounds.size.y})\n" +
                      $"  - 起始位置: ({cellBounds.xMin}, {cellBounds.yMin})\n" +
                      $"  - 结束位置: ({cellBounds.xMax}, {cellBounds.yMax})\n\n" +
                      $"<color=green>【格子尺寸】</color>\n" +
                      $"Cell Size: {cellSize}\n" +
                      $"  - 单个格子宽: {cellSize.x}\n" +
                      $"  - 单个格子高: {cellSize.y}\n\n" +
                      $"<color=green>【Transform 缩放】</color>\n" +
                      $"Tilemap Scale: {tilemapScale}\n\n" +
                      $"<color=green>【边界框 - 类似 SpriteRenderer.bounds】</color>\n" +
                      $"Local Bounds:\n" +
                      $"  - Center: {localBounds.center}\n" +
                      $"  - Size: {localBounds.size}\n" +
                      $"World Bounds:\n" +
                      $"  - Center: {worldBounds.center}\n" +
                      $"  - Size: {worldBounds.size}",
                      tilemap.gameObject);
        }

        /// <summary>
        /// 获取 Tilemap 的世界单位尺寸（类似 SpriteRenderer.size）
        /// </summary>
        public Vector2 GetTilemapWorldSize()
        {
            if (tilemap == null) return Vector2.zero;

            BoundsInt cellBounds = tilemap.cellBounds;
            Vector3 cellSize = tilemap.cellSize;
            Vector3 scale = tilemap.transform.lossyScale;

            return new Vector2(
                cellBounds.size.x * cellSize.x * scale.x,
                cellBounds.size.y * cellSize.y * scale.y
            );
        }

        /// <summary>
        /// 区块是否可见
        /// </summary>
        public override bool IsVisible
        {
            get
            {
                // 物体未激活直接不可见
                if (tilemap == null || !tilemap.gameObject.activeInHierarchy)
                    return false;

                // 用矩形区块的边界做相机视口检测（高效、精准）
                Bounds chunkBounds = new Bounds(transform.position, Size);
                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(CameraManager.Instance.MainCamera);
                return GeometryUtility.TestPlanesAABB(planes, chunkBounds);
            }
        }
    }
}