using SurvivorGame.Abilities;
using System.Collections.Generic;
using ToolKit.Easing;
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
    public class CharactersSelectPanel : UIBase
    {
        [Header("数据库设置")]
        [SerializeField] private CharactersDatabase database;
        [SerializeField] private AbilitiesDatabase abilitiesDatabase;

        [Header("预制体设置")]
        [SerializeField] private GameObject itemPrefab;
        [SerializeField] private RectTransform itemsParent;

        [Header("按钮设置")]
        [SerializeField] Button backButton;

        [ReadOnly] public List<UICharacterCard> items = new ();

        protected override void OnInit()
        {
            if (database == null)
            {
                database = GameHelper.Instance.CharactersDatabase;
            }

            if (abilitiesDatabase == null)
            {
                abilitiesDatabase = GameHelper.Instance.AbilitiesDatabase;
            }
            
            backButton.onClick.AddListener(HideCharacters);
            Debug.Log($"<color=yellow>[CharactersSelectPanel] : CharactersSelectPanel : {database.CharactersCount}  </color>");
            for (int i = 0; i < database.CharactersCount; i++)
            {
                var item = Instantiate(itemPrefab, itemsParent).GetComponent<UICharacterCard>();
                item.transform.ResetLocal();
                item.Init(i, database.GetCharacterData(i), abilitiesDatabase);
                items.Add(item);
            }
        }
        private void HideCharacters()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Hide<CharactersSelectPanel>();
            UIManager.Instance.Show<LobbyPanel>();
        }
        protected override void OnShow()
        {
            base.OnShow();
            EasingManager.DoNextFrame(() => {
                if(items.Count > 0)
                {
                    items[0].Select();
                } else
                {
                    EventSystem.current.SetSelectedGameObject(backButton.gameObject);
                }
            });

            GameController.InputManager.InputAsset.UI.Back.performed += OnBackInputClicked;
        }
        

        private void OnBackInputClicked(InputAction.CallbackContext context)
        {
            backButton.onClick?.Invoke();
        }

        protected override void OnHide()
        {
            base.OnHide();
            GameController.InputManager.InputAsset.UI.Back.performed -= OnBackInputClicked;
        }

        public void Clear()
        {
            foreach (var t in items)
            {
                t.Clear();
            }
        }
    }
}