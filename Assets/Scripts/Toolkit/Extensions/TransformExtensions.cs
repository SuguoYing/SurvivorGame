using UnityEngine;

namespace ToolKit.Extensions
{
    public static class TransformExtensions
    {
        public static Transform ResetLocal(this Transform transform)
        {
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            transform.localScale = Vector3.one;

            return transform;
        }

        public static Transform ResetGlobal(this Transform transform)
        {
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            transform.localScale = Vector3.one;

            return transform;
        }
        public static Transform GetFirstChild(this Transform transform)
        {
            return transform.GetChild(0);
        }
        public static Transform GetLastChild(this Transform transform)
        {
            return transform.GetChild(transform.childCount - 1);
        }
        public static Transform[] GetDirectChildren(this Transform transform)
        {
            var children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
            {
                children[i] = transform.GetChild(i);
            }
            return children;
        }
        public static T GetComponentFromFistChild<T>(this Transform transform) where T : Component
        {
            return transform.GetFirstChild().GetComponent<T>();
        }
    }
}