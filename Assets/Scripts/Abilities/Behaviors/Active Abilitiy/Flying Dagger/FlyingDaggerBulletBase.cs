using ToolKit.Easing;
using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Abilities
{
    public class FlyingDaggerBulletBase : BulletBase
    {
        private static readonly int FLYING_DAGGER_LAUNCH_HASH = "Flying Dagger Launch".GetHashCode();

        [SerializeField] Rigidbody2D rigidBody;

        public UnityAction<FlyingDaggerBulletBase> onFinished;

        private IEasingCoroutine movementCoroutine;

        public float ProjectileLifetime { get; set; }
        public float Size { get; set; }

        public void Spawn(Vector2 force)
        {
            Init();
            transform.localScale = Vector3.one * Size * PlayerController.Player.SizeMultiplier;

            KickBack = true;

            rigidBody.velocity = Vector2.zero;
            rigidBody.angularVelocity = 0;

            transform.rotation = Quaternion.identity;

            rigidBody.AddForce(force, ForceMode2D.Impulse);

            movementCoroutine = EasingManager.DoAfter(ProjectileLifetime, () => { 
                onFinished?.Invoke(this);
                Disable();
            });

            GameController.AudioManager.PlaySound(FLYING_DAGGER_LAUNCH_HASH);
        }

        public void Disable()
        {
            movementCoroutine.StopIfExists();
            gameObject.SetActive(false);
        }
    }
}