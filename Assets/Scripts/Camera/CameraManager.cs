using ToolKit.Singleton;
using UnityEngine;

namespace SurvivorGame
{
    public class CameraManager : MonoSingleton<CameraManager>
    {
        [SerializeField] Transform target;

        private Vector3 offset;
        private Camera mainCamera;
        public Camera MainCamera => mainCamera;
        public static float HalfHeight => Instance.mainCamera.orthographicSize;
        public static float HalfWidth => Instance.mainCamera.orthographicSize * Instance.mainCamera.aspect;

        public static Vector2 Position => Instance.transform.position;

        public static float LeftBound => Position.x - HalfWidth;
        public static float RightBound => Position.x + HalfWidth;
        public static float TopBound => Position.y + HalfHeight;
        public static float BottomBound => Position.y - HalfHeight;

        protected override void Awake()
        {
            base.Awake();
            mainCamera = GetComponent<Camera>();
            offset = transform.position - target.position;
        }
        public void Init()
        {
            if (mainCamera == null)
            {
                mainCamera = GameObject.FindObjectOfType<Camera>();
            }
        }

        private void LateUpdate()
        {
            transform.position = target.position + offset;
        }

        public void SetSize(float size)
        {
            mainCamera.orthographicSize = size;
        }

        public static bool IsPointOutsideCameraRight(Vector2 point)
        {
            return point.x > RightBound;
        }

        public static bool IsPointOutsideCameraRight(Vector2 point, out float distance)
        {
            bool result = point.x > RightBound;
            distance = result ? point.x - RightBound : 0;
            return result;
        }

        public static bool IsPointOutsideCameraLeft(Vector2 point, out float distance)
        {
            bool result = point.x < LeftBound;
            distance = result ? LeftBound - point.x : 0;
            return result;
        }

        public static bool IsPointOutsideCameraBottom(Vector2 point, out float distance)
        {
            bool result = point.y < BottomBound;
            distance = result ? BottomBound - point.y : 0;
            return result;
        }

        public static bool IsPointOutsideCameraTop(Vector2 point, out float distance)
        {
            bool result = point.y > TopBound;
            distance = result ? point.y - TopBound : 0;
            return result;
        }

        public static Vector2 GetPointInsideCamera(float padding = 0)
        {
            return new Vector2(Random.Range(LeftBound + padding, RightBound - padding), Random.Range(BottomBound + padding, TopBound - padding));
        }

        public static Vector2 GetRandomPointOutsideCamera(float padding = 0)
        {
            if(Random.value > Instance.mainCamera.aspect / (Instance.mainCamera.aspect + 1))
            {
                float x = Random.value > 0.5f ? LeftBound - padding : RightBound + padding;
                return new Vector2(x, Random.Range(BottomBound - padding, TopBound + padding));
            } else
            {
                float y = Random.value > 0.5f ? TopBound + padding : BottomBound - padding;
                return new Vector2(Random.Range(LeftBound - padding, RightBound + padding), y);
            }
        }
    }
}