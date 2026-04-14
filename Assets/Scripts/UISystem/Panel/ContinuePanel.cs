using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using ToolKit.Attributes;
namespace SurvivorGame
{
    public class ContinuePanel : MonoBehaviour
    {
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [ReadOnly] public LobbyPanel lobbyPanel;
        public void Init(LobbyPanel lobbyPanel)
        {
            this.lobbyPanel = lobbyPanel;
        }
        private void OnEnable()
        {
            confirmButton.onClick.AddListener(ConfirmButtonClicked);
            cancelButton.onClick.AddListener(CancelButtonClicked);
        }
        private void OnDisable()
        {
            confirmButton.onClick.RemoveListener(ConfirmButtonClicked);
            cancelButton.onClick.RemoveListener(CancelButtonClicked);
        }
        private void CancelButtonClicked()
        {
            lobbyPanel.CancelButtonClicked();
        }

        private void ConfirmButtonClicked()
        {

        }
    }
}