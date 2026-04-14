using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 舞台场域数据类，用于存储舞台场域的配置数据
    /// </summary>
    [CreateAssetMenu(fileName = "GroundBehaviour Data", menuName = "SO/Ground/Ground Data")]
    public class StageGroundData : ScriptableObject
    {
        /// <summary>
        /// 背景预制体列表
        /// </summary>
        [SerializeField] protected List<GameObject> backgroundPrefabs;

        /// <summary>
        /// 顶部边界预制体
        /// </summary>
        [Header("Sides")]

        [SerializeField]
        private GameObject topPrefab;
        
        /// <summary>
        /// 底部边界预制体
        /// </summary>
        [SerializeField] private GameObject bottomPrefab;
        
        /// <summary>
        /// 左侧边界预制体
        /// </summary>
        [SerializeField] private GameObject leftPrefab;
        
        /// <summary>
        /// 右侧边界预制体
        /// </summary>
        [SerializeField] private GameObject rightPrefab;

        /// <summary>
        /// 获取顶部边界预制体
        /// </summary>
        public GameObject TopPrefab => topPrefab;
        
        /// <summary>
        /// 获取底部边界预制体
        /// </summary>
        public GameObject BottomPrefab => bottomPrefab;
        
        /// <summary>
        /// 获取左侧边界预制体
        /// </summary>
        public GameObject LeftPrefab => leftPrefab;
        
        /// <summary>
        /// 获取右侧边界预制体
        /// </summary>
        public GameObject RightPrefab => rightPrefab;

        /// <summary>
        /// 右上角边界预制体
        /// </summary>
        [Header("Corners")]

        [SerializeField]
        private GameObject topRightPrefab;
        
        /// <summary>
        /// 左上角边界预制体
        /// </summary>
        [SerializeField] private GameObject topLeftPrefab;
        
        /// <summary>
        /// 右下角边界预制体
        /// </summary>
        [SerializeField] private GameObject bottomRightPrefab;
        
        /// <summary>
        /// 左下角边界预制体
        /// </summary>
        [SerializeField] private GameObject bottomLeftPrefab;

        /// <summary>
        /// 获取右上角边界预制体
        /// </summary>
        public GameObject TopRightPrefab => topRightPrefab;
        
        /// <summary>
        /// 获取左上角边界预制体
        /// </summary>
        public GameObject TopLeftPrefab => topLeftPrefab;
        
        /// <summary>
        /// 获取右下角边界预制体
        /// </summary>
        public GameObject BottomRightPrefab => bottomRightPrefab;
        
        /// <summary>
        /// 获取左下角边界预制体
        /// </summary>
        public GameObject BottomLeftPrefab => bottomLeftPrefab;

        /// <summary>
        /// 获取背景预制体列表
        /// </summary>
        /// <returns>背景预制体列表</returns>
        public List<GameObject> GetBackgroundPrefabs()
        {
            if (backgroundPrefabs.Count > 0) return backgroundPrefabs;
            return new List<GameObject>();
        }
    }
}