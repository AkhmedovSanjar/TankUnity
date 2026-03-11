using System;
using System.Collections.Generic;

namespace SnakeGame.Core
{
    public sealed class SnakeGameCore
    {
        private readonly List<GridPosition> _snake = new List<GridPosition>();
        private readonly List<GridPosition> _scratchFreeCells = new List<GridPosition>();

        private System.Random _random;
        private SnakeDirection _currentDirection;
        private SnakeDirection? _queuedDirection;
        private int _seed;
        private int _width;
        private int _height;
        private int _startLength;
        private float _tickSeconds;

        public SnakeGameState State { get; private set; }
        public int Score { get; private set; }
        public GridPosition FoodPosition { get; private set; }
        public IReadOnlyList<GridPosition> SnakeBody => _snake;
        public int Width => _width;
        public int Height => _height;
        public float TickSeconds => _tickSeconds;

        public void Initialize(int seed, GridPosition gridSize, int startLength, float tickSeconds)
        {
            if (gridSize.X <= 0 || gridSize.Y <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gridSize), "Grid size must be positive.");
            }

            if (tickSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(tickSeconds), "Tick interval must be positive.");
            }

            _seed = seed;
            _width = gridSize.X;
            _height = gridSize.Y;
            _startLength = Math.Max(1, Math.Min(startLength, _width * _height));
            _tickSeconds = tickSeconds;
            _random = new System.Random(_seed);

            ResetBoard();
        }

        public void Restart(int? seed = null)
        {
            if (seed.HasValue)
            {
                _seed = seed.Value;
            }

            _random = new System.Random(_seed);
            ResetBoard();
        }

        public void TogglePause()
        {
            if (State == SnakeGameState.GameOver)
            {
                return;
            }

            State = State == SnakeGameState.Paused ? SnakeGameState.Running : SnakeGameState.Paused;
        }

        public void QueueDirection(SnakeDirection direction)
        {
            if (State != SnakeGameState.Running)
            {
                return;
            }

            var baseDirection = _queuedDirection ?? _currentDirection;
            if (IsOpposite(baseDirection, direction))
            {
                return;
            }

            _queuedDirection = direction;
        }

        public bool Tick()
        {
            if (State != SnakeGameState.Running || _snake.Count == 0)
            {
                return false;
            }

            if (_queuedDirection.HasValue)
            {
                _currentDirection = _queuedDirection.Value;
                _queuedDirection = null;
            }

            var nextHead = _snake[0] + ToDelta(_currentDirection);
            if (!IsInside(nextHead))
            {
                return false;
            }

            var willGrow = nextHead == FoodPosition;
            var collisionLength = willGrow ? _snake.Count : _snake.Count - 1;
            for (var i = 0; i < collisionLength; i++)
            {
                if (_snake[i] == nextHead)
                {
                    State = SnakeGameState.GameOver;
                    return true;
                }
            }

            _snake.Insert(0, nextHead);
            if (willGrow)
            {
                Score++;
                if (!TrySpawnFood())
                {
                    State = SnakeGameState.GameOver;
                }
            }
            else
            {
                _snake.RemoveAt(_snake.Count - 1);
            }

            return true;
        }

        private void ResetBoard()
        {
            Score = 0;
            State = SnakeGameState.Running;
            _snake.Clear();

            _currentDirection = SnakeDirection.Right;
            _queuedDirection = null;

            var maxLength = Math.Min(_startLength, _width);
            var headX = Math.Max(maxLength - 1, _width / 2);
            var y = _height / 2;
            for (var i = 0; i < maxLength; i++)
            {
                _snake.Add(new GridPosition(headX - i, y));
            }

            if (!TrySpawnFood())
            {
                State = SnakeGameState.GameOver;
            }
        }

        private bool TrySpawnFood()
        {
            _scratchFreeCells.Clear();

            for (var x = 0; x < _width; x++)
            {
                for (var y = 0; y < _height; y++)
                {
                    var candidate = new GridPosition(x, y);
                    if (!_snake.Contains(candidate))
                    {
                        _scratchFreeCells.Add(candidate);
                    }
                }
            }

            if (_scratchFreeCells.Count == 0)
            {
                FoodPosition = default;
                return false;
            }

            FoodPosition = _scratchFreeCells[_random.Next(_scratchFreeCells.Count)];
            return true;
        }

        private static bool IsOpposite(SnakeDirection a, SnakeDirection b)
        {
            return (a == SnakeDirection.Up && b == SnakeDirection.Down)
                   || (a == SnakeDirection.Down && b == SnakeDirection.Up)
                   || (a == SnakeDirection.Left && b == SnakeDirection.Right)
                   || (a == SnakeDirection.Right && b == SnakeDirection.Left);
        }

        private static GridPosition ToDelta(SnakeDirection direction)
        {
            switch (direction)
            {
                case SnakeDirection.Up:
                    return new GridPosition(0, 1);
                case SnakeDirection.Down:
                    return new GridPosition(0, -1);
                case SnakeDirection.Left:
                    return new GridPosition(-1, 0);
                default:
                    return new GridPosition(1, 0);
            }
        }

        private bool IsInside(GridPosition p)
        {
            return p.X >= 0 && p.X < _width && p.Y >= 0 && p.Y < _height;
        }
    }
}
