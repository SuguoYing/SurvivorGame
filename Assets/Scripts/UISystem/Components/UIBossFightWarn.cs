using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ToolKit.Easing;

namespace SurvivorGame
{
    public class UIBossFightWarn : MonoBehaviour
    {
        [SerializeField] private Image warnImage;
        [SerializeField] private TMP_Text warnText;
        [SerializeField] private CanvasGroup canvasGroup;
        private void Awake()
        {
            gameObject.SetActive(false);
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        public void Show()
        {
            this.gameObject.SetActive(true);
            canvasGroup.alpha = 0;
            canvasGroup.DoAlpha(1f, 0.3f);
        }
        public void Hide()
        {
            canvasGroup.DoAlpha(0f, 0.3f).SetOnFinish(() => this.gameObject.SetActive(false));
        }
    }
}