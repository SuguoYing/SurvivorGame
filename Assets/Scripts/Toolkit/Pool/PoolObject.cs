using UnityEngine;

namespace ToolKit.Pool
{
    public class PoolObject : Pool<GameObject>
    {
        private GameObject prefab;
        private Transform parent;

        public PoolObject(string name, GameObject prefab, int startingSize, Transform parent = null)
            : base(name, startingSize)
        {
            this.prefab = prefab;
            this.parent = parent ?? CreateDefaultParent(name);

            for (int i = 0; i <= startingSize; i++)
            {
                AddNewEntity();
            }
        }

        public PoolObject(GameObject prefab, int startingSize, Transform parent = null)
            : base(prefab.name, startingSize)
        {
            this.prefab = prefab;
            this.parent = parent ?? CreateDefaultParent(prefab.name);

            for (int i = 0; i <= startingSize; i++)
            {
                AddNewEntity();
            }
        }

        /// <summary>
        /// 创建默认的父物体
        /// </summary>
        /// <param name="poolName">池名称</param>
        /// <returns>父物体的Transform</returns>
        private Transform CreateDefaultParent(string poolName)
        {
            // 创建一个名为"Pools"的根物体
            GameObject poolsRoot = GameObject.Find("Pools");
            if (poolsRoot == null)
            {
                poolsRoot = new GameObject("Pools");
            }

            // 创建一个以池名称命名的子物体作为该池的父物体
            GameObject poolParent = new GameObject(poolName);
            poolParent.transform.SetParent(poolsRoot.transform);

            return poolParent.transform;
        }

        protected override GameObject CreateEntity()
        {
            var entity = Object.Instantiate(prefab, parent);

            return entity;
        }

        protected override void InitEntity(GameObject entity)
        {
            entity.SetActive(false);
        }

        protected override bool ValidateEntity(GameObject entity)
        {
            return !entity.activeSelf;
        }

        public override GameObject GetEntity()
        {
            var entity = base.GetEntity();

            entity.SetActive(true);

            return entity;
        }

        public T GetEntity<T>() where T : Component
        {
            var entity = base.GetEntity();

            entity.SetActive(true);

            return entity.GetComponent<T>();
        }

        protected override void DisableEntity(GameObject entity)
        {
            entity.SetActive(false);
        }

        protected override void DestroyEntity(GameObject entity)
        {
            Object.Destroy(entity);
        }
    }
}