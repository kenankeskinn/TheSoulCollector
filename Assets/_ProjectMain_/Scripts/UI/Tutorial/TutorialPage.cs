using System;
using UnityEngine;

namespace TheSoulCollector.UI
{
    [Serializable]
    public class TutorialPage
    {
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 12)] private string body;

        public string Title => title;
        public string Body => body;
    }
}
