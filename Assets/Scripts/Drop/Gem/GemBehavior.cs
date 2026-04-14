using UnityEngine;

namespace SurvivorGame
{
    public class GemBehavior : DropBehavior
    {
        [SerializeField] int xp;
        public float XP => xp;

        public override void OnPickedUp()
        {
            base.OnPickedUp();

            gameObject.SetActive(false);
            StageController.ExperienceSystem.AddXP(XP);
        }
    }
}