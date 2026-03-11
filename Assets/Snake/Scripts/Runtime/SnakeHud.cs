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
    }
}
