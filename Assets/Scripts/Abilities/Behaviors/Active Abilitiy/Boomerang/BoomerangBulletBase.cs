using ToolKit.Easing;
using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Abilities
{
    public class BoomerangBulletBase : BulletBase
    {
        private static readonly int BOOMERANG_THROW_HASH = "Boomerang Throw".GetHashCode();

        public UnityAction<BoomerangBulletBase> onBoomerangFinished;

        [SerializeField] AnimationCurve trajectiory;

        private IEasingCoroutine movementCoroutine;

        public float ProjectileTravelDistance { get; set; }
        public float ProjectileLifetime { get; set; }
        public float Size { get; set; }

        public void Spawn(Vector3 direction)
        {
            Init();

            transform.localScale = Vector3.one * Size * PlayerController.Player.SizeMultiplier;

            var targetPosition = transform.position + direction * ProjectileTravelDistance * PlayerController.Player.SizeMultiplier * PlayerController.Player.DurationMultiplier;
            movementCoroutine = transform.DoPosition(targetPosition, ProjectileLifetime / PlayerController.Player.ProjectileSpeedMultiplier).SetEasingCurve(trajectiory).SetOnFinish(() =>
            {
                gameObject.SetActive(false);
                onBoomerangFinished?.Invoke(this);
            });

            KickBack = false;

            GameController.AudioManager.PlaySound(BOOMERANG_THROW_HASH);
        }

        public void Disable()
        {
            movementCoroutine.StopIfExists();
            gameObject.SetActive(false);
        }
    }
}