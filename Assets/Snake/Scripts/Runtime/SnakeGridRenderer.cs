using System.Collections.Generic;
using SnakeGame.Core;
using UnityEngine;

namespace SnakeGame.Runtime
{
    public sealed class SnakeGridRenderer : MonoBehaviour
    {
        [SerializeField] private Transform boardRoot;
        [SerializeField] private Color boardColorA = new Color32(32, 90, 45, 255);
        [SerializeField] private Color boardColorB = new Color32(45, 120, 60, 255);
        [SerializeField] private Color snakeColor = new Color32(245, 245, 245, 255);
        [SerializeField] private Color snakeHeadColor = new Color32(255, 210, 80, 255);
        [SerializeField] private Color foodColor = new Color32(230, 70, 70, 255);
        [SerializeField] private float tileHeight = 0.1f;
        [SerializeField] private float segmentHeight = 0.6f;

        private readonly List<GameObject> _snakeSegments = new List<GameObject>();
        private readonly List<GameObject> _tiles = new List<GameObject>();
        private GameObject _foodVisual;
        private int _width;
        private int _height;
        private float _cellSize;

        public void Initialize(int width, int height, float cellSize)
        {
            _width = width;
            _height = height;
            _cellSize = Mathf.Max(0.5f, cellSize);

            EnsureBoardRoot();
            ClearVisuals();
            BuildBoardTiles();
            _foodVisual = CreatePrimitive("Food", PrimitiveType.Sphere, boardRoot, foodColor);
            _foodVisual.transform.localScale = Vector3.one * (_cellSize * 0.65f);
        }

        public void Render(SnakeGameCore game)
        {
            if (boardRoot == null)
            {
                return;
            }

            EnsureSnakeVisualCount(game.SnakeBody.Count);

            for (var i = 0; i < _snakeSegments.Count; i++)
            {
                var segmentVisual = _snakeSegments[i];
                if (i < game.SnakeBody.Count)
                {
                    var segment = game.SnakeBody[i];
                    segmentVisual.SetActive(true);
                    segmentVisual.transform.localPosition = GridToWorld(segment.X, segment.Y, tileHeight + segmentHeight * 0.5f);
                    segmentVisual.transform.localScale = new Vector3(_cellSize * 0.82f, segmentHeight, _cellSize * 0.82f);
                    SetColor(segmentVisual, i == 0 ? snakeHeadColor : snakeColor);
                }
                else
                {
                    segmentVisual.SetActive(false);
                }
            }

            if (_foodVisual != null)
            {
                var food = game.FoodPosition;
                _foodVisual.transform.localPosition = GridToWorld(food.X, food.Y, tileHeight + _cellSize * 0.35f);
                SetColor(_foodVisual, foodColor);
            }
        }

        private void EnsureBoardRoot()
        {
            if (boardRoot != null)
            {
                return;
            }

            var boardObject = GameObject.Find("SnakeBoard3D");
            if (boardObject == null)
            {
                boardObject = new GameObject("SnakeBoard3D");
            }

            boardRoot = boardObject.transform;
            boardRoot.position = Vector3.zero;
        }

        private void ClearVisuals()
        {
            for (var i = boardRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(boardRoot.GetChild(i).gameObject);
            }

            _tiles.Clear();
            _snakeSegments.Clear();
            _foodVisual = null;
        }

        private void BuildBoardTiles()
        {
            for (var y = 0; y < _height; y++)
            {
                for (var x = 0; x < _width; x++)
                {
                    var tileColor = ((x + y) % 2 == 0) ? boardColorA : boardColorB;
                    var tile = CreatePrimitive($"Tile_{x}_{y}", PrimitiveType.Cube, boardRoot, tileColor);
                    tile.transform.localPosition = GridToWorld(x, y, tileHeight * 0.5f);
                    tile.transform.localScale = new Vector3(_cellSize * 0.96f, tileHeight, _cellSize * 0.96f);
                    _tiles.Add(tile);
                }
            }
        }

        private void EnsureSnakeVisualCount(int count)
        {
            while (_snakeSegments.Count < count)
            {
                var index = _snakeSegments.Count;
                var visual = CreatePrimitive($"SnakeSegment_{index}", PrimitiveType.Cube, boardRoot, snakeColor);
                _snakeSegments.Add(visual);
            }
        }

        private Vector3 GridToWorld(int x, int y, float yOffset)
        {
            var xOffset = (x - (_width - 1) * 0.5f) * _cellSize;
            var zOffset = (y - (_height - 1) * 0.5f) * _cellSize;
            return new Vector3(xOffset, yOffset, zOffset);
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);

            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = CreateColorMaterial(color);
            }

            SetColor(go, color);
            return go;
        }

        private static void SetColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            var material = renderer.material;
            material.color = color;

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
        }

        private static Material CreateColorMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader);
            material.color = color;

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            return material;
        }
    }
}
