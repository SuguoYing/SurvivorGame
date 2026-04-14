using ToolKit.Easing;
using System.Collections.Generic;
using ToolKit.Attributes;
using ToolKit.Audio;
using ToolKit.Extensions;
using Toolkit.UIFramework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class UpgradesPanel : UIBase
    {
        [Header("数据库设置")]
        [SerializeField] UpgradesDatabase database;
        [Header("预制体设置")]
        [SerializeField] GameObject itemPrefab;
        [SerializeField] RectTransform itemsParent;
        [Header("组件设置")]
        [SerializeField] ScrollRect scrollView;
        [SerializeField] Button backButton;

        [ReadOnly] public List<UIUpgradeCard> items = new();

        protected override void OnInit()
        {
            backButton.onClick.AddListener(OnBackButtonClicked);

            Debug.Log($"<color=yellow>[UpgradesPanel] : UpgradesCount : {database.UpgradesCount}  </color>");
            for(int i = 0; i < database.UpgradesCount; i++)
            {
                var upgrade = database.GetUpgrade(i);

                var item = Instantiate(itemPrefab, itemsParent).GetComponent<UIUpgradeCard>();
                item.transform.ResetLocal();
                var level = GameController.UpgradesManager.GetUpgradeLevel(upgrade.UpgradeType);
                item.Init(upgrade, level + 1);
                items.Add(item);
            }
        }

        private void OnBackButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Hide<UpgradesPanel>();
            UIManager.Instance.Show<LobbyPanel>();
        }
        

        protected override void OnShow()
        {
            base.OnShow();
            EasingManager.DoNextFrame(() =>
            {
                if (items.Count > 0)
                {
                    items[0].Select();
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(backButton.gameObject);
                }
            });

            GameController.InputManager.InputAsset.UI.Back.performed += OnBackInputClicked;
        }

        private bool IsItemOnScreen(UIUpgradeCard card)
        {
            var objPosition = (Vector2)scrollView.transform.InverseTransformPoint(card.Rect.position);
            var scrollHeight = scrollView.GetComponent<RectTransform>().rect.height;

            return objPosition.y < scrollHeight / 2 && objPosition.y < -scrollHeight / 2;

        }

        private void OnBackInputClicked(InputAction.CallbackContext context)
        {
            backButton.onClick?.Invoke();
        }
        

        protected override void OnHide()
        {
            base.Hide();
            GameController.InputManager.InputAsset.UI.Back.performed -= OnBackInputClicked;
        }

        public void Clear()
        {
            for(int i = 0; i < items.Count; i++)
            {
                items[i].Clear();
            }
        }
    }
}