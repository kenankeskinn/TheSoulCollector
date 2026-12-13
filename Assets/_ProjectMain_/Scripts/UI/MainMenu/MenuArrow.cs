using UnityEngine;
using UnityEngine.EventSystems;

namespace TheSoulCollector.UI
{
    public class MenuArrow : MonoBehaviour, IPointerClickHandler
    {
        [Header("Settings")]
        [SerializeField] private int direction = 1;

        [Header("References")]
        [SerializeField] private MenuRow row;

        public void OnPointerClick(PointerEventData eventData)
        {
            row.Step(direction);
        }
    }
}
