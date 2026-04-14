using System;
using System.Collections.Generic;
using SurvivorGame;
using ToolKit.Singleton;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Toolkit.UIFramework
{
/// <summary>
    /// UI 管理器
    /// 负责管理游戏中所有 UI 的创建、显示、隐藏、对象池和层级管理
    /// 使用 PersistentSingleton 确保在场景切换时 UI 管理器不会被销毁
    /// </summary>
    public class UIManager : PersistentSingleton<UIManager>
    {
        #region 序列化字段

        [Header("Root 设置")]
        [SerializeField] private Transform uiRoot;        // UI 根节点
        [SerializeField] private Camera uiCamera;         // UI 相机（用于 ScreenSpaceCamera 模式）
        #endregion

        #region 成员变量

        // UI 缓存字典 - 存储已创建但未激活的 UI 实例
        private Dictionary<string, UIBase> uiCache = new Dictionary<string, UIBase>();
        
        // UI 对象池字典 - 存储可复用的 UI 实例队列
        private Dictionary<string, Queue<UIBase>> uiPools = new Dictionary<string, Queue<UIBase>>();
        
        // 当前活跃的 UI 列表 - 存储正在显示的 UI 实例
        private List<UIBase> activeUIList = new List<UIBase>();

        // 分层父节点字典 - 每个 UI 层级对应一个 Transform
        private Dictionary<UILayer, Transform> layerRoots = new Dictionary<UILayer, Transform>();
        
        // 场景中已注册的 UI 字典 - 存储场景中已存在的 UI 实例
        private Dictionary<string, UIBase> sceneUIs = new Dictionary<string, UIBase>();
        
        #endregion

        #region Unity 生命周期

        /// <summary>
        /// Unity MonoBehaviour 生命周期 - 唤醒时初始化
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            InitLayers(); // 初始化 UI 层级结构
        }

        protected void Start()
        {
            FindAllUIBase();
        }

        protected void OnEnable()
        {
            SceneManager.activeSceneChanged += OnSceneChanged;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneChanged(Scene arg0, Scene arg1)
        {
            ClearAll();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            FindAndRegisterSceneUI();
        }

        protected void OnDisable()
        {
            SceneManager.activeSceneChanged -= OnSceneChanged;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void FindAllUIBase()
        {
            FindAndRegisterSceneUI();
        }

        /// <summary>
        /// 查找并注册场景中的所有 UIBase 组件
        /// 在场景加载完成后自动调用
        /// </summary>
        private void FindAndRegisterSceneUI()
        {
            InitLayers();
            sceneUIs.Clear();
            
            var allUI = FindObjectsOfType<UIBase>(true);
            foreach (var ui in allUI)
            {
                RegisterSceneUI(ui);
            }
        }

        /// <summary>
        /// 注册场景中的单个 UIBase 组件
        /// </summary>
        /// <param name="ui">要注册的 UI 实例</param>
        private void RegisterSceneUI(UIBase ui)
        {
            string uiName = ui.UIID;
            
            if (sceneUIs.ContainsKey(uiName))
            {
                Debug.LogWarning($"场景中已存在同名 UI: {uiName}，将使用新的实例");
                sceneUIs[uiName] = ui;
                return;
            }
            
            sceneUIs[uiName] = ui;
            
            if (ui.showStart)
            {
                activeUIList.Add(ui);
            }
            Debug.Log($"[UIManager] 注册场景 UI: {uiName}, 层级：{ui.Layer}, 自动显示：{ui.showStart}");
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化 UI 层级结构
        /// 创建 UIRoot 并设置 Canvas 组件，为每个 UILayer 创建对应的父节点
        /// </summary>
        private void InitLayers()
        {
            if (uiRoot == null)
            {
                uiRoot = GameObject.FindWithTag("UIRoot").transform;
            }

            if (uiRoot == null)
            {
                uiRoot = FindAnyObjectByType<UIRoot>().transform;
            }
            // 如果未指定 UIRoot，自动创建
            if (uiRoot == null)
            {
                var rootObj = new GameObject("UIRoot");
                uiRoot = rootObj.transform;
                uiRoot.SetParent(transform);

                // 创建 Canvas 组件
                var canvas = rootObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 0;

                // 创建 CanvasScaler 组件 - 适配不同分辨率
                var scaler = rootObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                // 添加 GraphicRaycaster 用于 UI 射线检测
                rootObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }

            // 为每个 UI 层级创建对应的父节点
            foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
            {
                if (uiRoot.Find($"Layer_{layer}"))
                {
                    continue;
                }
                var layerObj = new GameObject($"Layer_{layer}");
                layerObj.transform.SetParent(uiRoot);
                
                // 设置 RectTransform 铺满整个父节点
                var rect = layerObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                layerRoots[layer] = layerObj.transform;
            }
        }
        #endregion

        #region 核心 API

        /// <summary>
        /// 创建并显示 UI
        /// 查找顺序：活跃列表 -> 场景 UI -> 缓存池 -> 对象池 -> 实例化新预制体
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <param name="immediate">是否立即显示（无动画）</param>
        /// <param name="onCreated">创建完成后的回调</param>
        /// <returns>创建的 UI 实例</returns>
        public T Show<T>(bool immediate = false, Action<T> onCreated = null) where T : UIBase
        {
            string uiName = typeof(T).Name;
            T ui = null;

            // 1. 检查活跃列表中是否已存在
            ui = activeUIList.Find(x => x.UIID == uiName) as T;
            if (ui != null)
            {
                ui.Show(immediate);
                return ui;
            }

            // 2. 检查场景中是否已存在
            if (sceneUIs.TryGetValue(uiName, out var sceneUI))
            {
                ui = sceneUI as T;
                if (!activeUIList.Contains(ui))
                {
                    activeUIList.Add(ui);
                }
                ui.Show(immediate);
                return ui;
            }

            // 3. 检查缓存池（已创建但未激活）
            if (uiCache.TryGetValue(uiName, out var cached))
            {
                ui = cached as T;
                activeUIList.Add(ui);
                ui.Show(immediate);
                return ui;
            }

            // 4. 检查对象池
            if (uiPools.TryGetValue(uiName, out var pool) && pool.Count > 0)
            {
                ui = pool.Dequeue() as T;
                ui.transform.SetParent(layerRoots[ui.Layer], false);
                ui.gameObject.SetActive(true);
                activeUIList.Add(ui);
                ui.Show(immediate);
                return ui;
            }

            // 4. 实例化新的预制体
            var prefab = LoadPrefab<T>();
            if (prefab == null)
            {
                Debug.LogError($"UI预制体不存在: {uiName}");
                return null;
            }

            var go = Instantiate(prefab, layerRoots[prefab.Layer]);
            ui = go.GetComponent<T>();
            ui.Init();
            activeUIList.Add(ui);

            onCreated?.Invoke(ui);
            ui.Show(immediate);
            return ui;
        }
        public T ShowOnly<T>(bool immediate = false, Action<T> onCreated = null) where T : UIBase
        {
            HideAll(immediate: true);
            return Show<T>(immediate, onCreated);
        }
        /// <summary>
        /// 隐藏 UI
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <param name="immediate">是否立即隐藏（无动画）</param>
        public void Hide<T>(bool immediate = false) where T : UIBase
        {
            string uiName = typeof(T).Name;
            var ui = activeUIList.Find(x => x.UIID == uiName);
            if (ui != null)
            {
                ui.Hide(immediate);
                activeUIList.Remove(ui);

                // 如果是场景中的 UI，不缓存
                if (sceneUIs.ContainsKey(uiName))
                {
                    return;
                }

                // 如果不销毁且不使用对象池，则缓存起来
                if (!ui.usePool)
                {
                    uiCache[uiName] = ui;
                }
            }
        }
        /// <summary>
        /// 隐藏所有 UI（可选排除指定层）
        /// 场景切换或打开全屏弹窗时使用
        /// </summary>
        /// <param name="exceptLayer">排除的层级（该层的 UI 不隐藏）</param>
        /// <param name="immediate">是否立即隐藏（无动画）</param>
        public void HideAll(UILayer? exceptLayer = null, bool immediate = false)
        {
            for (int i = activeUIList.Count - 1; i >= 0; i--)
            {
                var ui = activeUIList[i];
                // 跳过排除的层级
                if (exceptLayer.HasValue && ui.Layer == exceptLayer.Value) continue;

                ui.Hide(immediate);
                activeUIList.RemoveAt(i);
            }
        }

        /// <summary>
        /// 获取已激活的指定类型的 UI
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <returns>UI 实例，不存在返回 null</returns>
        public T Get<T>() where T : UIBase
        {
            return activeUIList.Find(x => x is T) as T;
        }

        /// <summary>
        /// 获取场景中的指定类型的 UI（无论是否激活）
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <returns>场景中的 UI 实例，不存在返回 null</returns>
        public T GetSceneUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            if (sceneUIs.TryGetValue(uiName, out var sceneUI))
            {
                return sceneUI as T;
            }
            return null;
        }

        /// <summary>
        /// 检查场景中是否存在指定类型的 UI
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <returns>是否存在</returns>
        public bool HasSceneUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            return sceneUIs.ContainsKey(uiName);
        }

        /// <summary>
        /// 销毁所有 UI（场景切换时调用）
        /// 清空活跃列表、缓存池和对象池，但保留场景中的 UI
        /// </summary>
        public void ClearAll()
        {
            // 销毁所有活跃的 UI（但不包括场景中的 UI）
            foreach (var ui in activeUIList)
            {
                // 如果是场景中的 UI，只隐藏不销毁
                if (sceneUIs.ContainsValue(ui))
                {
                    ui.Hide(true);
                    continue;
                }
                
                if (ui != null && ui.gameObject != null)
                {
                    Destroy(ui.gameObject);
                }
            }
            activeUIList.Clear();
            uiCache.Clear();

            // 清空对象池
            foreach (var pool in uiPools.Values)
            {
                while (pool.Count > 0)
                {
                    var ui = pool.Dequeue();
                    if (ui != null) Destroy(ui.gameObject);
                }
            }
            uiPools.Clear();
        }
        /// <summary>
        /// 预加载 UI 到对象池
        /// 适合频繁打开关闭的 UI（如伤害数字、飘字等）
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <param name="count">预加载数量</param>
        public void Preload<T>(int count = 5) where T : UIBase
        {
            string uiName = typeof(T).Name;
            if (!uiPools.ContainsKey(uiName))
                uiPools[uiName] = new Queue<UIBase>();

            var prefab = LoadPrefab<T>();
            for (int i = 0; i < count; i++)
            {
                var go = Instantiate(prefab, transform);
                go.gameObject.SetActive(false);
                var ui = go.GetComponent<T>();
                ui.usePool = true;
                uiPools[uiName].Enqueue(ui);
            }
        }

        /// <summary>
        /// 回收 UI 到对象池
        /// UI 隐藏时调用，将 UI 重置状态后放入对象池
        /// </summary>
        /// <param name="ui">要回收的 UI 实例</param>
        public void RecycleUI(UIBase ui)
        {
            string uiName = ui.UIID;
            if (!uiPools.ContainsKey(uiName))
                uiPools[uiName] = new Queue<UIBase>();

            ui.ResetState(); // 重置 UI 状态
            ui.transform.SetParent(transform); // 临时挂载到管理器下
            ui.gameObject.SetActive(false);
            uiPools[uiName].Enqueue(ui);
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 从 Resources 加载 UI 预制体
        /// 默认路径：Assets/Resources/UI/{UI 类名}.prefab
        /// 可根据项目资源管理方式调整
        /// </summary>
        /// <typeparam name="T">UI 类型</typeparam>
        /// <returns>预制体实例</returns>
        private T LoadPrefab<T>() where T : UIBase
        {
            string path = $"UI/{typeof(T).Name}";
            return Resources.Load<T>(path);
        }

        /// <summary>
        /// 设置 UI 相机
        /// 3D 游戏需要，将 UI 渲染模式改为 ScreenSpaceCamera
        /// </summary>
        /// <param name="camera">游戏主相机</param>
        public void SetCamera(Camera camera)
        {
            uiCamera = camera;
            var canvas = uiRoot.GetComponent<Canvas>();
            if (canvas != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 10; // UI 与相机的距离
            }
        }

        #endregion
    }
}