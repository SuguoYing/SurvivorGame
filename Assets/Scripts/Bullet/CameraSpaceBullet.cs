using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 相机空间投射物基类
    /// 处理投射物在相机空间内的移动和边界碰撞
    /// </summary>
    public abstract class CameraSpaceBullet : BulletBase
    {
        private Vector3 direction;
        /// <summary>
        /// 移动方向
        /// </summary>
        public Vector3 Direction { get => direction; set => direction = value; }

        /// <summary>
        /// 移动速度
        /// </summary>
        public float Speed { get; set; }
        

        /// <summary>
        /// 获取投射物边界
        /// </summary>
        /// <returns>投射物边界矩形</returns>
        public abstract Rect GetBounds();

        /// <summary>
        /// 更新投射物位置和边界碰撞
        /// </summary>
        public virtual void Update()
        {
            // 移动投射物
            transform.position += direction * (Time.deltaTime * Speed * PlayerController.Player.ProjectileSpeedMultiplier);

            // 获取投射物边界
            Rect bounds = GetBounds();

            // 水平边界检测
            float distanceX;
            if (CameraManager.IsPointOutsideCameraRight(bounds.max, out distanceX) || StageController.FieldManager.IsPointOutsideFieldRight(bounds.max, out distanceX))
            {
                if (direction.x > 0) direction.x *= -1; // 反转水平方向
            }
            else if (CameraManager.IsPointOutsideCameraLeft(bounds.min, out distanceX) || StageController.FieldManager.IsPointOutsideFieldLeft(bounds.max, out distanceX))
            {
                if (direction.x < 0) direction.x *= -1; // 反转水平方向
            }

            // 修正水平位置
            if (distanceX > 0f) transform.position += direction * Mathf.Abs(distanceX / direction.x);

            // 垂直边界检测
            float distanceY;
            if (CameraManager.IsPointOutsideCameraTop(bounds.max, out distanceY) || StageController.FieldManager.IsPointOutsideFieldTop(bounds.max, out distanceY))
            {
                if (direction.y > 0) direction.y *= -1; // 反转垂直方向
            }
            else if (CameraManager.IsPointOutsideCameraBottom(bounds.min, out distanceY) || StageController.FieldManager.IsPointOutsideFieldBottom(bounds.max, out distanceY))
            {
                if (direction.y < 0) direction.y *= -1; // 反转垂直方向
            }

            // 修正垂直位置
            if (distanceY > 0) transform.position += direction * Mathf.Abs(distanceY / direction.y);
        }
    }
}
