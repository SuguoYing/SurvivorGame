using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 远程敌人事件处理器，用于处理动画事件
    /// </summary>
    public class RangedEnemyEventsHandler : MonoBehaviour
    {
        /// <summary>
        /// 远程敌人行为组件
        /// </summary>
        private RangedEnemyController rangedEnemy;

        /// <summary>
        /// 初始化组件
        /// </summary>
        private void Awake()
        {
            // 获取父对象上的远程敌人行为组件
            rangedEnemy = GetComponentInParent<RangedEnemyController>();
        }

        /// <summary>
        /// 远程攻击事件
        /// </summary>
        public void RangedAttackEvent()
        {
            rangedEnemy.Attack();
        }

        /// <summary>
        /// 远程攻击结束事件
        /// </summary>
        public void RangedAttackEndedEvent()
        {
            rangedEnemy.OnAttackAnimationEnded();
        }
    }
}