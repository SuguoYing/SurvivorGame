using UnityEngine;

namespace ToolKit.Pool
{
    public class PoolComponent<T> : Pool<T> where T : Component
    {
        private GameObject prefab;
        private Transform parent;
        private bool dontDestroyOnLoad;

        public PoolComponent(string name, GameObject prefab, int startingSize, Transform parent = null, bool dontDestroyOnLoad = false) : base(name, startingSize)
        {
            this.prefab = prefab;
            this.parent = parent ?? CreateDefaultParent(name,dontDestroyOnLoad);
            this.dontDestroyOnLoad = dontDestroyOnLoad;

            for (int i = 0; i <= startingSize; i++)
            {
                AddNewEntity();
            }
        }

        public PoolComponent(GameObject prefab, int startingSize, Transform parent = null, bool dontDestroyOnLoad = false) : base(prefab.name, startingSize)
        {
            this.prefab = prefab;
            this.parent = parent ?? CreateDefaultParent(prefab.name,dontDestroyOnLoad);
            this.dontDestroyOnLoad = dontDestroyOnLoad;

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
        private Transform CreateDefaultParent(string poolName,bool dontDestroyOnLoad)
        {
            // 创建一个名为"Pools"的根物体
            // 创建一个以池名称命名的子物体作为该池的父物体
            GameObject poolParent = new GameObject(poolName + " _Pool");
            if(dontDestroyOnLoad)
            {
                Object.DontDestroyOnLoad(poolParent);
            }
            return poolParent.transform;
        }

        protected override T CreateEntity()
        {
            var entity = Object.Instantiate(prefab, parent).GetComponent<T>();
            if(dontDestroyOnLoad && parent == null)
            {
                Object.DontDestroyOnLoad(entity.gameObject);
            }
            return entity;
        }

        protected override void InitEntity(T entity)
        {
            entity.gameObject.SetActive(false);
        }

        protected override bool ValidateEntity(T entity)
        {
            return !entity.gameObject.activeSelf;
        }

        public override T GetEntity()
        {
            var entity = base.GetEntity();

            entity.gameObject.SetActive(true);

            return entity;
        }

        protected override void DisableEntity(T entity)
        {
            entity.gameObject.SetActive(false);
        }

        protected override void DestroyEntity(T entity)
        {
            if(entity != null) Object.Destroy(entity.gameObject);
        }
    }
}