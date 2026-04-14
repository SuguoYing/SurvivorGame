using TMPro;
using ToolKit.Attributes;
using ToolKit.EventSystem;
using UnityEngine;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class UIStageCard : MonoBehaviour
    {
        public Image stageIcon;

        public TMP_Text stageLabel;
        public TMP_Text stageNumberLabel;
        public Image iconImage;
        public Button playerButton;
        [ReadOnly] public Color lockColor;
        [ReadOnly] public Color unlockColor;
        [ReadOnly] public int index;
        [ReadOnly] public StageData stageData;
        private void Awake()
        {
            ColorUtility.TryParseHtmlString("#38CCE2",out lockColor);
            ColorUtility.TryParseHtmlString("#FFFFFF", out unlockColor);
        }
        public void Init(StageData stageData,int index)
        {
            this.stageData = stageData;
            this.index = index;
        }
        public void Refresh(bool isUnlocked)
        {
            stageIcon.sprite = stageData.icon;
            stageLabel.text = stageData.displayName;
            stageNumberLabel.text = $"Stage {index}";
        }
        public void OnEnable()
        {
            playerButton.onClick.AddListener(OnPlayClickHandler);
        }
        public void OnDisable()
        {
            playerButton.onClick.RemoveListener(OnPlayClickHandler);
        }
        
        private void OnPlayClickHandler()
        {
            EventManager.Instance.Publish<PlayStageEvent>(new PlayStageEvent(index));
        }
    }
}