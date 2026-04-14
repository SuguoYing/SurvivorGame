using System.Collections;
using DG.Tweening;
using ToolKit.EventSystem;
using ToolKit.Fader;
using ToolKit.SceneLoad;
using UnityEngine;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class StartWindow:MonoBehaviour
    {
        public string nextLevel = "Main Menu";
        public string loadingSceneName = "";
        public Button startButton;
        public Button settingsButton;
        public SettingsPanel settingsPanel;
        public float FadeOutDuration = 1f;
        public float FadeInDuration = 1f;

        public Ease FadeInOutEase = Ease.Linear;
        private void Awake()
        {
            
            Cursor.visible = true;
        }

        public void Start()
        {
           
        }
        private void OnEnable()
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        }
        
        private void OnDisable()
        {
            startButton.onClick.RemoveListener(OnStartButtonClicked);
            settingsButton.onClick.RemoveListener(OnSettingsButtonClicked);
        }

        private void OnStartButtonClicked()
        {
            Debug.Log($"[StartWindow.OnStartButtonClicked] 开始按钮被点击，将加载场景：{nextLevel}, 加载界面：{loadingSceneName}");
            EventManager.Instance.Publish<FadeInEvent>(new FadeInEvent(FadeOutDuration));
            Debug.Log($"[StartWindow.OnStartButtonClicked] 已发布淡入事件，开始协程");
            StartCoroutine(LoadFirstLevel());
        }
        private void OnSettingsButtonClicked()
        {
            settingsPanel.Show();
        }
        protected virtual IEnumerator LoadFirstLevel()
		{
			yield return new WaitForSeconds (FadeOutDuration);
            SceneLoadManager.Instance.LoadSceneAsync(nextLevel);
		}
    }
}