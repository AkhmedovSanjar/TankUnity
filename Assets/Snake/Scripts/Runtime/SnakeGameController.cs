using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Runtime
{
    public sealed class SnakeGameController : MonoBehaviour
    {
        [Header("Gameplay")]
        [SerializeField] private int gridWidth = 20;
        [SerializeField] private int gridHeight = 20;
        [SerializeField] private int startLength = 3;
        [SerializeField] private float tickSeconds = 0.2f;
        [SerializeField] private int randomSeed = 12345;

        [Header("View")]
        [SerializeField] private SnakeGridRenderer gridRenderer;
        [SerializeField] private SnakeHud hud;
        [SerializeField] private float cellSize = 1f;

        private readonly SnakeGameCore _game = new SnakeGameCore();
        private float _accumulator;

        public SnakeGameCore Game => _game;

        private void Awake()
        {
            AutoWireSceneReferences();
            NormalizeCanvasScale();

            _game.Initialize(randomSeed, new GridPosition(gridWidth, gridHeight), startLength, tickSeconds);

            if (gridRenderer != null)
            {
                gridRenderer.Initialize(gridWidth, gridHeight, cellSize);
            }

            if (hud != null)
            {
                hud.Configure(this);
            }

            RefreshView();
        }

        private void AutoWireSceneReferences()
        {
            if (gridRenderer == null)
            {
                gridRenderer = FindFirstObjectByType<SnakeGridRenderer>();
            }

            if (hud == null)
            {
                hud = FindFirstObjectByType<SnakeHud>();
            }
        }

        private static void NormalizeCanvasScale()
        {
            var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (var canvas in canvases)
            {
                var scale = canvas.transform.localScale;
                if (Mathf.Approximately(scale.x, 0f) || Mathf.Approximately(scale.y, 0f) || Mathf.Approximately(scale.z, 0f))
                {
                    canvas.transform.localScale = Vector3.one;
                }
            }
        }

        private void Update()
        {
            HandleKeyboardInput();

            if (_game.State != SnakeGameState.Running)
            {
                return;
            }

            _accumulator += Time.deltaTime;
            var changed = false;
            while (_accumulator >= _game.TickSeconds)
            {
                _accumulator -= _game.TickSeconds;
                changed |= _game.Tick();
            }

            if (changed)
            {
                RefreshView();
            }
        }

        public void QueueDirection(SnakeDirection direction)
        {
            _game.QueueDirection(direction);
        }

        public void TogglePause()
        {
            _game.TogglePause();
            RefreshView();
        }

        public void RestartGame()
        {
            _accumulator = 0f;
            _game.Restart();
            RefreshView();
        }

        private void HandleKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                _game.QueueDirection(SnakeDirection.Up);
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                _game.QueueDirection(SnakeDirection.Down);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                _game.QueueDirection(SnakeDirection.Left);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                _game.QueueDirection(SnakeDirection.Right);
            }
        }

        private void RefreshView()
        {
            if (gridRenderer != null)
            {
                gridRenderer.Render(_game);
            }

            if (hud != null)
            {
                hud.Render(_game);
            }
        }
    }
}
