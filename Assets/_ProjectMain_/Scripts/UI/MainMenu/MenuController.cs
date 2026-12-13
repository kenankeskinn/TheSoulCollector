using UnityEngine;

namespace TheSoulCollector.UI
{
    public abstract class MenuController : MonoBehaviour
    {
        public abstract void Submit(MenuRowAction action);

        public abstract void Step(MenuRowAction action, int direction);

        public abstract void Back();
    }
}
