using UnityEngine;
using UnityEngine.EventSystems;

namespace TheSoulCollector.UI
{
    public class MenuBackButton : MonoBehaviour, IPointerClickHandler
    {
        [Header("References")]
        [SerializeField] private MenuController controller;

        public void OnPointerClick(PointerEventData eventData)
        {
            controller.Back();
        }
    }
}
