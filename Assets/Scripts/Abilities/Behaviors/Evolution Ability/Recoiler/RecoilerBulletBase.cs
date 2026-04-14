using ToolKit.Extensions;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Abilities
{
    public class RecoilerBulletBase : BulletBase
    {
        public UnityAction<RecoilerBulletBase> onRecoilerFinished;

        private Coroutine movementCoroutine;

        public float ProjectileTravelDistance { get; set; }
        public float ProjectileLifetime { get; set; }
        public float Size { get; set; }
        public float AngularSpeed { get; set; }

        public void Spawn(float startingAngle)
        {
            Init();
            transform.localScale = Vector3.one * Size * PlayerController.Player.SizeMultiplier;

            KickBack = false;

            movementCoroutine = StartCoroutine(MovementCoroutine(startingAngle));
        }

        private IEnumerator MovementCoroutine(float startingAngle)
        {
            var time = 0f;
            var duration = ProjectileLifetime * PlayerController.Player.DurationMultiplier;

            var startPosition = PlayerController.CenterPosition;

            var distance = ProjectileTravelDistance * PlayerController.Player.SizeMultiplier;
            var currentDistance = 0f;
            do
            {
                yield return null;

                time += Time.deltaTime;
                var t = time / duration;

                var angle = startingAngle + time * AngularSpeed * PlayerController.Player.ProjectileSpeedMultiplier;

                float cos = Mathf.Abs(Mathf.Cos(angle * Mathf.Deg2Rad));
                float scale = Mathf.Lerp(0.5f, 1f, cos);

                currentDistance += Time.deltaTime * (distance / duration) * scale;

                var position = startPosition +( Quaternion.Euler(0, 0, angle) * Vector2.up * currentDistance).XY();

                transform.position = position;

            } while (time < duration);

            gameObject.SetActive(false);
            onRecoilerFinished?.Invoke(this);

            movementCoroutine = null;
        }

        public void Disable()
        {
            if (movementCoroutine != null) StopCoroutine(movementCoroutine);
            gameObject.SetActive(false);
        }
    }
}