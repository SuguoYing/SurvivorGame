using System;
using UnityEngine;
using TMPro;
using ToolKit.Easing;
using ToolKit.Attributes;
namespace SurvivorGame
{
    public class UITimerText : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;

        private IEasingCoroutine alphaCoroutine;

        private StageSave stageSave;

        private int lastSeconds = -1;

        private void Awake()
        {
            stageSave = GameController.SaveManager.GetSave<StageSave>("Stage");
            if(timerText == null)
            {
                timerText = GetComponentInChildren<TMP_Text>();
            }
        }

        private void Update()
        {
            var timespan = TimeSpan.FromSeconds(StageController.Director.time);
            if(timespan.Seconds != lastSeconds)
            {
                lastSeconds = timespan.Seconds;

                timerText.text = string.Format("{0:mm\\:ss}", timespan);

                stageSave.Time = (float)StageController.Director.time;
            }
        }

        public void Show()
        {
            alphaCoroutine.StopIfExists();

            gameObject.SetActive(true);
            alphaCoroutine = timerText.DoAlpha(1, 0.3f);
        }

        public void Hide()
        {
            alphaCoroutine.StopIfExists();

            timerText.DoAlpha(0, 0.3f).SetOnFinish(() => gameObject.SetActive(false));
        }
    }
}