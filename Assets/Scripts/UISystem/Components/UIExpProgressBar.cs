using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class UIExpProgressBar : MonoBehaviour
    {
        [Header("组件设置")]
        [SerializeField] private Image barImage;
        [SerializeField] private TMP_Text levelText;

        private void Awake()
        {
            if(barImage == null)
            {
                barImage = GetComponentInChildren<Image>();
            }
            if(levelText == null)
            {
                levelText = GetComponentInChildren<TMP_Text>();
            }

        }
        public void SetProgress(float progress)
        {
            progress = Mathf.Clamp01(progress);
            barImage.fillAmount = progress;
        }

        public void SetLevelText(int levelNumber)
        {
            levelText.text = $"LVL {levelNumber}";
        }
    }
}