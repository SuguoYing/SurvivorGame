using System.Collections.Generic;
using UnityEngine;

using ToolKit.Attributes;
using ToolKit.Easing;
namespace SurvivorGame
{
    public class UIAbilityListIndicator : MonoBehaviour
    {
        [SerializeField] private bool isActiveaAbilities;
        [SerializeField] private GameObject abilityIndicatorPrefab;
        [SerializeField] private CanvasGroup canvasGroup;
        [ReadOnly] public List<UIAbilityIndicator> indicators;
        private IEasingCoroutine alphaCoroutine;

        private void Awake()
        {
            if(abilityIndicatorPrefab == null)
            {
                Debug.LogError("AbilityIndicatorPrefab is null");
                return;
            }
            if(canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            Init();
        }

        private void Init()
        {
            var capacity = isActiveaAbilities ?
                StageController.AbilityManager.ActiveAbilitiesCapacity :
                StageController.AbilityManager.PassiveAbilitiesCapacity;

            indicators = new List<UIAbilityIndicator>(capacity);

            for (int i = 0; i < capacity; i++)
            {
                var go = Instantiate(abilityIndicatorPrefab, Vector3.zero, Quaternion.identity, transform);
                var indicator = go.GetComponent<UIAbilityIndicator>();
                indicators.Add(indicator);
            }
        }

        public void Refresh()
        {
            var abilityTypes = StageController.AbilityManager.GetAquiredAbilityTypes();

            int counter = 0;
            for (int i = 0; i < abilityTypes.Count; i++)
            {
                var abilityType = abilityTypes[i];
                var abilityData = StageController.AbilityManager.GetAbilityData(abilityType);

                if (abilityData.IsActiveAbility == isActiveaAbilities)
                {
                    indicators[counter++].Show(abilityData.Icon, StageController.AbilityManager.GetAbilityLevel(abilityType), !abilityData.IsEvolution);
                }
            }

            var capacity = isActiveaAbilities ? StageController.AbilityManager.ActiveAbilitiesCapacity : StageController.AbilityManager.PassiveAbilitiesCapacity;

            for (int i = counter; i < capacity; i++)
            {
                indicators[i].Show();
            }

            for (int i = capacity; i < indicators.Count; i++)
            {
                indicators[i].Hide();
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);
            alphaCoroutine.StopIfExists();
            alphaCoroutine = canvasGroup.DoAlpha(1f, 0.2f).SetUnscaledTime(true);
        }

        public void Hide()
        {
            alphaCoroutine.StopIfExists();
            alphaCoroutine = canvasGroup.DoAlpha(0, 0.2f).SetOnFinish(() => gameObject.SetActive(false)).SetUnscaledTime(true);
        }
    }
}