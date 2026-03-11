using SnakeGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SnakeGame.Runtime
{
    public sealed class SnakeGridRenderer : MonoBehaviour
    {
        [SerializeField] private RectTransform gridRoot;
        [SerializeField] private Color backgroundColor = new Color32(28, 28, 28, 255);
        [SerializeField] private Color snakeColor = new Color32(60, 180, 75, 255);
        [SerializeField] private Color foodColor = new Color32(230, 70, 70, 255);
        [SerializeField] private float cellGap = 1f;

        private Image[,] _cells;
        private int _width;
        private int _height;

        public void Initialize(int width, int height, float cellSize)
        {
            _width = width;
            _height = height;

            if (gridRoot == null)
            {
                gridRoot = GetComponent<RectTransform>();
            }

            if (gridRoot == null)
            {
                var go = new GameObject("GridRoot", typeof(RectTransform));
                go.transform.SetParent(transform, false);
                gridRoot = go.GetComponent<RectTransform>();
                gridRoot.anchorMin = new Vector2(0.5f, 0.5f);
                gridRoot.anchorMax = new Vector2(0.5f, 0.5f);
                gridRoot.pivot = new Vector2(0.5f, 0.5f);
            }

            for (var i = gridRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(gridRoot.GetChild(i).gameObject);
            }

            _cells = new Image[width, height];
            var renderedCellSize = Mathf.Max(2f, cellSize - cellGap);
            gridRoot.sizeDelta = new Vector2(width * cellSize, height * cellSize);

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var cell = new GameObject($"Cell_{x}_{y}", typeof(RectTransform), typeof(Image));
                    cell.transform.SetParent(gridRoot, false);

                    var rect = (RectTransform)cell.transform;
                    rect.anchorMin = new Vector2(0f, 0f);
                    rect.anchorMax = new Vector2(0f, 0f);
                    rect.pivot = new Vector2(0f, 0f);
                    rect.anchoredPosition = new Vector2(x * cellSize + cellGap * 0.5f, y * cellSize + cellGap * 0.5f);
                    rect.sizeDelta = new Vector2(renderedCellSize, renderedCellSize);

                    var image = cell.GetComponent<Image>();
                    image.color = backgroundColor;
                    _cells[x, y] = image;
                }
            }
        }

        public void Render(SnakeGameCore game)
        {
            if (_cells == null)
            {
                return;
            }

            for (var x = 0; x < _width; x++)
            {
                for (var y = 0; y < _height; y++)
                {
                    _cells[x, y].color = backgroundColor;
                }
            }

            var food = game.FoodPosition;
            if (IsInside(food))
            {
                _cells[food.X, food.Y].color = foodColor;
            }

            foreach (var segment in game.SnakeBody)
            {
                if (IsInside(segment))
                {
                    _cells[segment.X, segment.Y].color = snakeColor;
                }
            }
        }

        private bool IsInside(GridPosition position)
        {
            return position.X >= 0 && position.X < _width && position.Y >= 0 && position.Y < _height;
        }
    }
}
