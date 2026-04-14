using Toolkit.UIFramework;

namespace SurvivorGame
{
    public class GoldPanel:UIBase
    {
        protected override void OnStart()
        {
            base.OnStart();
            base.canvasGroup.interactable = false;
            base.canvasGroup.blocksRaycasts = false;
        }
    }
}