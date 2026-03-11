using SnakeGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SnakeGame.Runtime
{
    public sealed class SnakeHud : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Text pauseButtonText;

        private SnakeGameController _controller;

        public void Configure(SnakeGameController controller)
        {
            _controller = controller;
            EnsureHudRootLayout();
            AutoWireIfMissing();

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(Restart);
                restartButton.onClick.AddListener(Restart);
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveListener(TogglePause);
                pauseButton.onClick.AddListener(TogglePause);
            }
        }

        public void Render(SnakeGameCore game)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {game.Score}";
            }

            if (statusText != null)
            {
                switch (game.State)
                {
                    case SnakeGameState.GameOver:
                        statusText.text = "Game Over";
                        break;
                    case SnakeGameState.Paused:
                        statusText.text = "Paused";
                        break;
                    default:
                        statusText.text = string.Empty;
                        break;
                }
            }

            if (pauseButtonText != null)
            {
                pauseButtonText.text = game.State == SnakeGameState.Paused ? "Resume" : "Pause";
            }
        }

        private void TogglePause()
        {
            if (_controller == null)
            {
                return;
            }

            _controller.TogglePause();
        }

        private void Restart()
        {
            if (_controller == null)
            {
                return;
            }

            _controller.RestartGame();
        }

        private void AutoWireIfMissing()
        {
            if (scoreText == null)
            {
                scoreText = FindTextByName("ScoreText");
                if (scoreText == null)
                {
                    scoreText = CreateText("ScoreText", new Vector2(20f, -20f), new Vector2(0f, 1f), "Score: 0", TextAnchor.UpperLeft, 32);
                }
            }

            if (statusText == null)
            {
                statusText = FindTextByName("StatusText");
                if (statusText == null)
                {
                    statusText = CreateText("StatusText", new Vector2(0f, -20f), new Vector2(0.5f, 1f), string.Empty, TextAnchor.UpperCenter, 34);
                }
            }

            if (restartButton == null)
            {
                restartButton = FindButtonByName("RestartButton");
                if (restartButton == null)
                {
                    restartButton = CreateButton("RestartButton", new Vector2(-100f, 85f), new Vector2(0.5f, 0f), "Restart");
                }
            }

            if (pauseButton == null)
            {
                pauseButton = FindButtonByName("PauseButton");
                if (pauseButton == null)
                {
                    pauseButton = CreateButton("PauseButton", new Vector2(100f, 85f), new Vector2(0.5f, 0f), "Pause");
                }
            }

            if (pauseButtonText == null && pauseButton != null)
            {
                pauseButtonText = pauseButton.GetComponentInChildren<Text>(true);
            }
        }

        private void EnsureHudRootLayout()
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

        private Text FindTextByName(string objectName)
        {
            var texts = GetComponentsInChildren<Text>(true);
            foreach (var text in texts)
            {
                if (text.name == objectName)
                {
                    return text;
                }
            }

            return null;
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

        private Text CreateText(string name, Vector2 anchoredPosition, Vector2 anchor, string value, TextAnchor alignment, int size)
        {
            var textGo = new GameObject(name, typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(transform, false);

            var rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(600f, 80f);

            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = value;
            return text;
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
            rect.sizeDelta = new Vector2(150f, 65f);

            var image = buttonGo.GetComponent<Image>();
            image.color = new Color32(35, 35, 35, 210);

            var text = CreateButtonLabel(buttonGo.transform, label);
            text.color = Color.white;
            return buttonGo.GetComponent<Button>();
        }

        private static Text CreateButtonLabel(Transform parent, string value)
        {
            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(parent, false);

            var rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 24;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = value;
            return text;
        }
    }
}
