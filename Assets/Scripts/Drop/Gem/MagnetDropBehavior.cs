namespace SurvivorGame{
    
    public class MagnetDropBehavior : DropBehavior
    {
        public override void OnPickedUp()
        {
            base.OnPickedUp();

            StageController.DropSystem.PickUpAllDrop();

            gameObject.SetActive(false);
        }
    }
}