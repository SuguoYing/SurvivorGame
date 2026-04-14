using System.Collections.Generic;

using Unity.Collections;
using Unity.Mathematics;
using Unity.Jobs;
using Unity.Burst;

using UnityEngine;

using ToolKit.Easing;
using ToolKit.Pool;
using ToolKit.Extensions;
using ToolKit.Singleton;

namespace SurvivorGame
{
    public sealed class DropSystem : MonoSingleton<DropSystem>
    {
        [Header("数据库")]
        [SerializeField] DropDatabase database;
        [Header("Debug")]
        [ToolKit.Attributes.ReadOnly] public List<DropBehavior> dropList = new();
        [ToolKit.Attributes.ReadOnly] public List<DropBehavior> waitingDrop = new();
        private readonly Dictionary<DropType, PoolComponent<DropBehavior>> dropPools = new();
        private readonly Dictionary<DropType, float> lastTimeDropped = new();
        private NativeList<float2> dropPositions;
        private NativeList<bool> isInside;
        private JobHandle insideMagnetJobHandle;
        private InsideMagnetJob insideMagnetJob;
        private bool isJobRunning;
        private int cachedCapacity;
        private bool pickUpAllWhenFinished;

        public void Init()
        {
            for (var i = 0; i < database.GemsCount; i++)
            {
                var data = database.GetGemData(i);

                var pool = new PoolComponent<DropBehavior>($"Drop_{data.dropType}", data.prefab, 100);

                dropPools.Add(data.dropType, pool);
                lastTimeDropped.Add(data.dropType, 0);
            }

            dropPositions = new NativeList<float2>(500, Allocator.Persistent);
            isInside = new NativeList<bool>(500, Allocator.Persistent);

            cachedCapacity = dropPositions.Capacity;

            insideMagnetJob = new InsideMagnetJob
            {
                Positions = dropPositions.AsDeferredJobArray(),
                IsInside = isInside.AsDeferredJobArray()
            };
        }

        private void Update()
        {
            if (dropList.Count == 0)
            {
                return;
            }

            insideMagnetJob.PlayerPosition = PlayerController.CenterPosition;
            insideMagnetJob.MagnetDistanceSqr = PlayerController.Player.MagnetRadiusSqr;

            insideMagnetJobHandle = insideMagnetJob.Schedule(dropList.Count, 64);
            JobHandle.ScheduleBatchedJobs();

            isJobRunning = true;
        }

        private void LateUpdate()
        {
            if (!isJobRunning)
            {
                pickUpAllWhenFinished = false;

                return;
            }
            isJobRunning = false;

            insideMagnetJobHandle.Complete();

            if (pickUpAllWhenFinished)
            {
                PickUpAll();
            } else
            {
                var delay = 0f;
                for (int i = 0; i < dropList.Count; i++)
                {
                    if (isInside[i])
                    {
                        dropList[i].transform.DoPositionJob(PlayerController.CenterTransform, 0.25f, delay, false, EasingType.BackIn).SetOnFinish(dropList[i].OnPickedUp);
                        delay += 0.002f;

                        dropList.RemoveAtSwapBack(i);
                        dropPositions.RemoveAtSwapBack(i);
                        isInside.RemoveAtSwapBack(i);

                        i--;
                    }
                }
            }

            for(int i = waitingDrop.Count - 1; i >= 0; i--)
            {
                AddDropToList(waitingDrop[i]);
                waitingDrop.RemoveAt(i);
            }
        }

        public void PickUpAllDrop()
        {
            if (isJobRunning)
            {
                pickUpAllWhenFinished = true;
            } else
            {
                PickUpAll();
            }   
        }

        private void PickUpAll()
        {
            var delay = 0f;
            for (int i = 0; i < dropList.Count; i++)
            {
                if (dropList[i].DropData.affectedByMagnet)
                {
                    dropList[i].transform.DoPositionJob(PlayerController.CenterTransform, 0.25f, delay, false, EasingType.BackIn).SetOnFinish(dropList[i].OnPickedUp);
                    delay += 0.001f;

                    dropList.RemoveAtSwapBack(i);
                    dropPositions.RemoveAtSwapBack(i);
                    isInside.RemoveAtSwapBack(i);

                    i--;
                }
            }
        }

        public bool CheckDropCooldown(DropType dropType)
        {
            return Time.time - lastTimeDropped[dropType] >= database.GetGemData(dropType).dropCooldown;
        }

        public void Drop(DropType dropType, Vector3 position)
        {
            var drop = dropPools[dropType].GetEntity();

            drop.Init(database.GetGemData(dropType));
            drop.transform.position = position;

            lastTimeDropped[dropType] = Time.time;

            if (!isJobRunning)
            {
                AddDropToList(drop);
            }
            else
            {
                waitingDrop.Add(drop);
            }
        }

        private void AddDropToList(DropBehavior drop)
        {
            dropList.Add(drop);
            dropPositions.Add(drop.transform.position.XY());
            isInside.Add(false);

            if (cachedCapacity != isInside.Capacity)
            {
                insideMagnetJob.Positions = dropPositions.AsDeferredJobArray();
                insideMagnetJob.IsInside = isInside.AsDeferredJobArray();
            }
        }

        private void OnDestroy()
        {
            dropPositions.Dispose();
            isInside.Dispose();
        }

        [BurstCompile(OptimizeFor = OptimizeFor.Performance)]
        private struct InsideMagnetJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<float2> Positions;
            [ReadOnly] public float2 PlayerPosition;
            [ReadOnly] public float MagnetDistanceSqr;

            [WriteOnly] public NativeArray<bool> IsInside;

            public void Execute(int index)
            {
                IsInside[index] = math.distancesq(Positions[index], PlayerPosition) <= MagnetDistanceSqr;
            }
        }
    }
}