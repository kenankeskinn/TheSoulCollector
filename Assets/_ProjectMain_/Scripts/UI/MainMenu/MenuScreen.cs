using System;
using UnityEngine;

namespace TheSoulCollector.UI
{
    public class MenuScreen : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float selectionBarOffset;
        [SerializeField] private float selectionBarSpeed = 18f;
        [SerializeField] private MenuRowStyle style;

        [Header("References")]
        [SerializeField] private MenuController controller;
        [SerializeField] private MenuRow[] rows;
        [SerializeField] private RectTransform selectionBar;

        [Header("Sound")]
        [SerializeField] private AudioSource moveSource;
        [SerializeField] private AudioClip moveClip;

        private int _selectedIndex;

        public event Action<MenuRow> SelectionChanged;

        public void Open(bool resetSelection)
        {
            gameObject.SetActive(true);
            Select(resetSelection ? 0 : _selectedIndex, false);
            SnapSelectionBar();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void Move(int delta)
        {
            Select((_selectedIndex + delta + rows.Length) % rows.Length, true);
        }

        public void SubmitSelected()
        {
            controller.Submit(rows[_selectedIndex].Action);
        }

        public void StepSelected(int direction)
        {
            controller.Step(rows[_selectedIndex].Action, direction);
        }

        public void HoverRow(MenuRow row)
        {
            Select(Array.IndexOf(rows, row), true);
        }

        public void ClickRow(MenuRow row)
        {
            HoverRow(row);
            SubmitSelected();
        }

        public void StepRow(MenuRow row, int direction)
        {
            HoverRow(row);
            StepSelected(direction);
        }

        private void Update()
        {
            float target = SelectionBarTarget();
            Vector2 position = selectionBar.anchoredPosition;
            position.y = Mathf.Lerp(position.y, target, 1f - Mathf.Exp(-selectionBarSpeed * Time.unscaledDeltaTime));
            selectionBar.anchoredPosition = position;
        }

        private void Select(int index, bool playSound)
        {
            if (playSound && index != _selectedIndex)
            {
                moveSource.PlayOneShot(moveClip);
            }

            _selectedIndex = index;
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].SetSelected(i == index, style);
            }

            SelectionChanged?.Invoke(rows[index]);
        }

        private void SnapSelectionBar()
        {
            selectionBar.anchoredPosition = new Vector2(selectionBar.anchoredPosition.x, SelectionBarTarget());
        }

        private float SelectionBarTarget()
        {
            return rows[_selectedIndex].Rect.anchoredPosition.y - selectionBarOffset;
        }
    }
}
