using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ToolKit.Easing;
using ToolKit.Attributes;

namespace SurvivorGame
{
    public class UIBossHealthBar : MonoBehaviour
    {
        [SerializeField] private RectMask2D rectMask;
        [SerializeField] private TMP_Text bossNameLabel;
        [SerializeField] private CanvasGroup canvasGroup;

        [ReadOnly] public EnemyController Boss;
        private void Awake()
        {
            if(rectMask == null)
            {
                rectMask = GetComponentInChildren<RectMask2D>();
            }
            if(bossNameLabel == null)
            {
                bossNameLabel = GetComponentInChildren<TMP_Text>();
            }
            if(canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
            gameObject.SetActive(false);
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
        public void Show()
        {
            gameObject.SetActive(true);
            canvasGroup.alpha = 0f;
            canvasGroup.DoAlpha(1f, 0.3f);
        }

        public void Hide()
        {
            canvasGroup.DoAlpha(0f, 0.3f).SetOnFinish(() => gameObject.SetActive(false));
        }

        public void SetBoss(EnemyController boss)
        {
            Boss = boss;

            Boss.onEnemyDied += OnBossDied;
            Boss.onHealthChanged += OnBossHealthChanged;
        }

        private void OnBossHealthChanged(float hp, float maxHP)
        {
            SetProgress(hp / maxHP);
        }

        private void OnBossDied(EnemyController enemy)
        {
            Boss.onEnemyDied -= OnBossDied;
            Boss.onHealthChanged -= OnBossHealthChanged;
        }

        public void UpdateData(BossfightData data)
        {
            bossNameLabel.text = data.displayName;

            SetProgress(1);
        }

        private void SetProgress(float progress)
        {
            Vector4 padding = rectMask.padding;
            padding.z = rectMask.rectTransform.rect.width * (1 - progress);
            rectMask.padding = padding;
        }
    }
}
