using SnakeGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SnakeGame.Runtime
{
    public sealed class SnakeTouchControls : MonoBehaviour
    {
        [SerializeField] private SnakeGameController controller;
        [SerializeField] private Button upButton;
        [SerializeField] private Button downButton;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        private void Awake()
        {
            AutoWireIfMissing();
            BindButton(upButton, MoveUp);
            BindButton(downButton, MoveDown);
            BindButton(leftButton, MoveLeft);
            BindButton(rightButton, MoveRight);
        }

        public void MoveUp()
        {
            Queue(SnakeDirection.Up);
        }

        public void MoveDown()
        {
            Queue(SnakeDirection.Down);
        }

        public void MoveLeft()
        {
            Queue(SnakeDirection.Left);
        }

        public void MoveRight()
        {
            Queue(SnakeDirection.Right);
        }

        private void Queue(SnakeDirection direction)
        {
            if (controller == null)
            {
                return;
            }

            controller.QueueDirection(direction);
        }

        private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private void AutoWireIfMissing()
        {
            EnsureTouchRootLayout();

            if (controller == null)
            {
                controller = FindFirstObjectByType<SnakeGameController>();
            }

            if (upButton == null)
            {
                upButton = FindButtonByName("UpButton");
                if (upButton == null)
                {
                    upButton = CreateButton("UpButton", new Vector2(170f, 250f), new Vector2(0f, 0f), "Up");
                }
            }

            if (downButton == null)
            {
                downButton = FindButtonByName("DownButton");
                if (downButton == null)
                {
                    downButton = CreateButton("DownButton", new Vector2(170f, 90f), new Vector2(0f, 0f), "Down");
                }
            }

            if (leftButton == null)
            {
                leftButton = FindButtonByName("LeftButton");
                if (leftButton == null)
                {
                    leftButton = CreateButton("LeftButton", new Vector2(80f, 170f), new Vector2(0f, 0f), "Left");
                }
            }

            if (rightButton == null)
            {
                rightButton = FindButtonByName("RightButton");
                if (rightButton == null)
                {
                    rightButton = CreateButton("RightButton", new Vector2(260f, 170f), new Vector2(0f, 0f), "Right");
                }
            }
        }

        private Button FindButtonByName(string objectName)
        {
            var buttons = GetComponentsInChildren<Button>(true);
            foreach (var button in buttons)
            {
                if (button.name == objectName)
                {
                    return button;
                }
            }

            return null;
        }

        private void EnsureTouchRootLayout()
        {
            var rect = GetComponent<RectTransform>();
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private Button CreateButton(string name, Vector2 anchoredPosition, Vector2 anchor, string label)
        {
            var buttonGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(transform, false);

            var rect = buttonGo.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(90f, 70f);

            var image = buttonGo.GetComponent<Image>();
            image.color = new Color32(24, 24, 24, 210);

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(buttonGo.transform, false);

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 18;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = label;
            text.color = Color.white;

            return buttonGo.GetComponent<Button>();
        }
    }
}
