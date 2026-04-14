using UnityEngine;
using TMPro;
namespace SurvivorGame
{
    public class UIPlayerHealthBar : MonoBehaviour
    {
        [Header("组件设置")]
        [SerializeField] private TMP_Text currentText;
        [SerializeField] private TMP_Text maxText;
    }
}
