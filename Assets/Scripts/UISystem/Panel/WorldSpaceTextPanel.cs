using ToolKit.Pool;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Toolkit.UIFramework;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 世界空间伤害文本面板
    /// 使用 ECS Job 系统高效处理大量伤害文本的显示和动画
    /// 支持批量伤害数字的平滑浮动和缩放效果
    /// </summary>
    public class WorldSpaceTextPanel : UIBase
    {
        #region 序列化字段

        [Header("组件设置")]
        //画布 RectTransform，用于设置文本指示器的父节点
        [SerializeField] protected RectTransform canvasRect;
        
        //文本指示器预制体
        [SerializeField]  protected GameObject textIndicatorPrefab;
        
        [Header("动画设置")]
        // 缩放动画曲线
        [SerializeField] protected AnimationCurve scaleCurve;
        
        // 位置动画曲线
        [SerializeField] protected AnimationCurve positionCurve;
        
        [Header("参数设置")]
        [SerializeField] protected float maxScale;
        [SerializeField] protected float maxY;
        [SerializeField] protected float duration;

        #endregion

        #region 成员变量

        /// 文本指示器对象池
        protected PoolComponent<UITextIndicator> indicatorsPool;
        
        /// 当前激活的指示器数据列表
        protected List<IndicatorData> indicators = new List<IndicatorData>();
        
        /// 等待添加的指示器数据（Job 运行时暂存）
        protected List<IndicatorData> waitingIndicators = new List<IndicatorData>();

        /// 主相机引用
        protected Camera mainCamera;
        
        /// 持续时间的倒数（用于 Job 计算）
        protected float invertedDuration;

        /// 缩放 - 位置曲线的采样数据（NativeArray 用于 Job）
        protected NativeArray<float2> scalePositionCurve;
        
        /// 生成时间列表（NativeList 用于 Job）
        protected NativeList<float> spawnTimes;
        
        /// 世界位置列表（NativeList 用于 Job）
        protected NativeList<float2> worldPositions;

        /// 缩放和位置数据（float4: x=缩放，y=位置，zw=锚点）
        protected NativeList<float4> scalePosition;
        
        /// 是否完成的标记列表
        protected NativeList<bool> isFinished;

        /// 缓存容量，用于检测列表是否被重新分配
        protected int capacityCache;
        
        /// Job 是否正在运行
        protected bool isJobRunning;

        /// 指示器 Job 实例
        protected IndicatorJob indicatorJob;
        
        /// Job 句柄，用于等待完成
        protected JobHandle indicatorJobHandle;

        #endregion

        #region Unity 生命周期

        /// <summary>
        /// 显示时的初始化
        /// </summary>
        protected override void OnStart()
        {
            base.OnStart();
            
            // 初始化对象池，预分配 500 个文本指示器
            indicatorsPool = new PoolComponent<UITextIndicator>(textIndicatorPrefab, 500, canvasRect);

            mainCamera = Camera.main;
            invertedDuration = 1f / duration;

            // 采样动画曲线 50 次，近似曲线数据供 Job 使用（Job 中不能直接使用 AnimationCurve）
            scalePositionCurve = CreateApproximateCurve(scaleCurve, positionCurve, 50, Allocator.Persistent);

            // 初始化 NativeList，设置初始容量和分配器
            spawnTimes = new NativeList<float>(100, Allocator.Persistent);
            worldPositions = new NativeList<float2>(100, Allocator.Persistent);

            scalePosition = new NativeList<float4>(100, Allocator.Persistent);
            isFinished = new NativeList<bool>(100, Allocator.Persistent);

            capacityCache = isFinished.Capacity;

            // 配置 Job 数据
            indicatorJob = new IndicatorJob
            {
                scalePositionCurve = scalePositionCurve,

                spawnTimes = spawnTimes.AsDeferredJobArray(),
                worldPositions = worldPositions.AsDeferredJobArray(),

                scalePosition = scalePosition.AsDeferredJobArray(),
                isFinished = isFinished.AsDeferredJobArray(),

                invertedDuration = 1f / duration,
                maxY = maxY,
                maxScale = maxScale,
            };
        }
        
        /// <summary>
        /// 销毁时释放 Native 内存
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            scalePositionCurve.Dispose();
            spawnTimes.Dispose();
            worldPositions.Dispose();

            scalePosition.Dispose();
            isFinished.Dispose();
        }

        #endregion

        #region 核心方法

        /// <summary>
        /// 在世界位置生成伤害文本
        /// </summary>
        /// <param name="worldPos">世界空间位置</param>
        /// <param name="text">显示的文本内容</param>
        public void SpawnText(Vector2 worldPos, string text)
        {
            // 转换为视口坐标
            var viewportPos = mainCamera.WorldToViewportPoint(worldPos);

            // 从对象池获取文本指示器
            var indicator = indicatorsPool.GetEntity();

            // 设置文本内容、锚点和初始位置
            indicator.SetText(text);
            indicator.SetAnchors(viewportPos);
            indicator.SetPosition(Vector2.zero);

            // 创建指示器数据
            var data = new IndicatorData { indicator = indicator, spawnTime = Time.time, worldPosition = worldPos };

            // 如果 Job 正在运行，先暂存到等待列表
            if (isJobRunning)
            {
                waitingIndicators.Add(data);
            }
            else
            {
                AddIndicatorData(data);
            }
        }

        /// <summary>
        /// 添加指示器数据到 NativeList
        /// </summary>
        protected virtual void AddIndicatorData(IndicatorData data)
        {
            indicators.Add(data);

            spawnTimes.Add(data.spawnTime);
            worldPositions.Add(data.worldPosition);
            scalePosition.Add(new float4());
            isFinished.Add(false);

            // 检测列表容量是否变化（说明内部数组被重新分配）
            if(isFinished.Capacity != capacityCache)
            {
                // 更新 Job 的数组引用
                indicatorJob.spawnTimes = spawnTimes.AsDeferredJobArray();
                indicatorJob.worldPositions = worldPositions.AsDeferredJobArray();

                indicatorJob.scalePosition = scalePosition.AsDeferredJobArray();
                indicatorJob.isFinished = isFinished.AsDeferredJobArray();

                capacityCache = isFinished.Capacity;
            }
        }

        #endregion

        #region Unity 生命周期 - 更新

        /// <summary>
        /// 每帧调度 Job 处理动画
        /// </summary>
        protected virtual void Update()
        {
            if (indicators.Count == 0) return;

            // 设置视图投影矩阵和当前时间
            indicatorJob.viewProjMatrix = mainCamera.projectionMatrix * mainCamera.worldToCameraMatrix;
            indicatorJob.time = Time.time;

            // 调度并行 Job，每 32 个元素为一组
            indicatorJobHandle = indicatorJob.Schedule(indicators.Count, 32);
            JobHandle.ScheduleBatchedJobs();

            isJobRunning = true;
        }

        /// <summary>
        /// LateUpdate 中完成 Job 并应用结果
        /// </summary>
        protected virtual void LateUpdate()
        {
            if (isJobRunning)
            {
                isJobRunning = false;

                // 等待 Job 完成
                indicatorJobHandle.Complete();

                // 处理每个指示器的结果
                for (int i = 0; i < indicators.Count; i++)
                {
                    var indicator = indicators[i].indicator;

                    // 如果动画完成，回收指示器
                    if (isFinished[i])
                    {
                        indicator.gameObject.SetActive(false);

                        // 从列表中移除
                        indicators.RemoveAtSwapBack(i);
                        spawnTimes.RemoveAtSwapBack(i);
                        worldPositions.RemoveAtSwapBack(i);
                        scalePosition.RemoveAtSwapBack(i);
                        isFinished.RemoveAtSwapBack(i);

                        i--;
                        continue;
                    }

                    // 应用计算出的动画参数
                    indicator.SetAnimationParameters(scalePosition[i]);
                }
            }

            // 添加等待的指示器
            if (waitingIndicators.Count > 0)
            {
                for (int i = 0; i < waitingIndicators.Count; i++)
                {
                    AddIndicatorData(waitingIndicators[i]);
                }

                waitingIndicators.Clear();
            }
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 采样动画曲线，生成近似数据供 Job 使用
        /// </summary>
        /// <param name="curve1">第一条曲线（缩放）</param>
        /// <param name="curve2">第二条曲线（位置）</param>
        /// <param name="resolution">采样分辨率</param>
        /// <param name="allocator">内存分配器类型</param>
        /// <returns>采样的曲线数据</returns>
        public NativeArray<float2> CreateApproximateCurve(AnimationCurve curve1, AnimationCurve curve2, int resolution, Allocator allocator)
        {
            var samples = new NativeArray<float2>(resolution, allocator);

            for (int i = 0; i < resolution; i++)
            {
                var t = i / (float)(resolution - 1);
                // 同时采样两条曲线的值
                samples[i] = new float2(curve1.Evaluate(t), curve2.Evaluate(t));
            }

            return samples;
        }

        #endregion

        #region 数据结构

        /// <summary>
        /// 指示器数据结构
        /// </summary>
        protected class IndicatorData
        {
            public UITextIndicator indicator;   // 文本指示器组件
            public float spawnTime;             // 生成时间
            public Vector2 worldPosition;       // 世界空间位置
        }

        #endregion

        #region ECS Job

        /// <summary>
        /// 指示器并行 Job
        /// 使用 Burst 编译优化，高效处理大量文本动画
        /// </summary>
        [BurstCompile(OptimizeFor = OptimizeFor.Performance)]
        public struct IndicatorJob : IJobParallelFor
        {
            // x = 缩放，y = 位置
            [NativeDisableParallelForRestriction]
            [ReadOnly] public NativeArray<float2> scalePositionCurve;
            
            [ReadOnly] public NativeArray<float> spawnTimes;
            [ReadOnly] public NativeArray<float2> worldPositions;

            // x = 缩放，y = 位置，zw = 锚点
            [WriteOnly] public NativeArray<float4> scalePosition;
            [WriteOnly] public NativeArray<bool> isFinished;

            [ReadOnly] public float4x4 viewProjMatrix;

            [ReadOnly] public float invertedDuration;
            [ReadOnly] public float time;

            [ReadOnly] public float maxY;
            [ReadOnly] public float maxScale;

            /// <summary>
            /// Job 执行方法，处理每个指示器的动画计算
            /// </summary>
            public void Execute(int index)
            {
                // 计算归一化时间 (0-1)
                var t = (time - spawnTimes[index]) * invertedDuration;
                
                // 标记是否完成
                isFinished[index] = t >= 1f;

                // 从曲线获取缩放和位置数据
                var curveData = EvaluateCurve(t);

                var result = new float4();
                result.x = curveData.x * maxScale;      // 缩放值
                result.y = curveData.y * maxY;          // Y 轴位置
                result.zw = GetViewport(index);         // 视口锚点

                scalePosition[index] = result;
            }

            /// <summary>
            /// 从采样的曲线数据中插值获取当前值
            /// </summary>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public float2 EvaluateCurve(float t)
            {
                var normalized = math.saturate(t);
                var fIndex = normalized * (scalePositionCurve.Length - 1);
                var i0 = (int)math.floor(fIndex);
                var i1 = math.min(i0 + 1, scalePositionCurve.Length - 1);
                var frac = fIndex - i0;

                // 线性插值
                return math.lerp(scalePositionCurve[i0], scalePositionCurve[i1], frac);
            }

            /// <summary>
            /// 将世界坐标转换为视口坐标
            /// </summary>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public float2 GetViewport(int index)
            {
                var worldPos = new float4(worldPositions[index], 0f, 1f);
                float4 clip = math.mul(viewProjMatrix, worldPos);
                float3 ndc = clip.xyz / clip.w;

                // NDC 坐标转换为视口坐标 (0-1)
                return new float2(ndc.x * 0.5f + 0.5f, ndc.y * 0.5f + 0.5f);
            }
        }

        #endregion
    }
}