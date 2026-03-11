using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using SnakeGame.Core;

namespace SnakeGame.Tests
{
    public sealed class SnakeGameCoreTests
    {
        [Test]
        public void Tick_MovesOneCellInCurrentDirection()
        {
            var game = NewGame(seed: 1, width: 12, height: 12, startLength: 3);
            var before = game.SnakeBody[0];

            var changed = game.Tick();

            var after = game.SnakeBody[0];
            Assert.That(changed, Is.True);
            Assert.That(after, Is.EqualTo(new GridPosition(before.X + 1, before.Y)));
        }

        [Test]
        public void QueueDirection_RejectsOppositeDirection()
        {
            var game = NewGame(seed: 1, width: 12, height: 12, startLength: 3);
            var before = game.SnakeBody[0];

            game.QueueDirection(SnakeDirection.Left);
            game.Tick();

            var after = game.SnakeBody[0];
            Assert.That(after, Is.EqualTo(new GridPosition(before.X + 1, before.Y)));
        }

        [Test]
        public void Tick_WhenFoodEaten_GrowsAndIncreasesScore()
        {
            var game = NewGame(seed: 6, width: 4, height: 2, startLength: 1);
            var initialLength = game.SnakeBody.Count;

            game.Tick();

            Assert.That(game.Score, Is.EqualTo(1));
            Assert.That(game.SnakeBody.Count, Is.EqualTo(initialLength + 1));
        }

        [Test]
        public void Food_NeverSpawnsOnSnakeBody()
        {
            var game = NewGame(seed: 6, width: 4, height: 2, startLength: 1);

            game.Tick();

            CollectionAssert.DoesNotContain(game.SnakeBody, game.FoodPosition);
        }

        [Test]
        public void Tick_SelfCollision_SetsGameOver()
        {
            var game = NewGame(seed: 1, width: 6, height: 6, startLength: 3);

            SetPrivateSnakeState(
                game,
                new List<GridPosition>
                {
                    new GridPosition(2, 2),
                    new GridPosition(2, 1),
                    new GridPosition(1, 1),
                    new GridPosition(1, 2)
                },
                SnakeDirection.Down,
                new GridPosition(5, 5));

            game.Tick();

            Assert.That(game.State, Is.EqualTo(SnakeGameState.GameOver));
        }

        [Test]
        public void TogglePause_BlocksTickProgressUntilResumed()
        {
            var game = NewGame(seed: 1, width: 12, height: 12, startLength: 3);
            var before = game.SnakeBody[0];
            game.TogglePause();

            var changedWhilePaused = game.Tick();
            game.TogglePause();
            var changedAfterResume = game.Tick();
            var after = game.SnakeBody[0];

            Assert.That(changedWhilePaused, Is.False);
            Assert.That(changedAfterResume, Is.True);
            Assert.That(after, Is.EqualTo(new GridPosition(before.X + 1, before.Y)));
        }

        [Test]
        public void Tick_WhenMovingOutOfBounds_StaysInPlaceAndDoesNotEndGame()
        {
            var game = NewGame(seed: 1, width: 3, height: 3, startLength: 1);

            game.Tick();
            var beforeBlockedTick = game.SnakeBody[0];
            var changed = game.Tick();
            var afterBlockedTick = game.SnakeBody[0];

            Assert.That(beforeBlockedTick, Is.EqualTo(afterBlockedTick));
            Assert.That(changed, Is.False);
            Assert.That(game.State, Is.EqualTo(SnakeGameState.Running));
        }

        [Test]
        public void Restart_ResetsScoreStateAndLength()
        {
            var game = NewGame(seed: 6, width: 4, height: 2, startLength: 1);
            game.Tick();
            game.TogglePause();

            game.Restart(seed: 6);

            Assert.That(game.Score, Is.EqualTo(0));
            Assert.That(game.State, Is.EqualTo(SnakeGameState.Running));
            Assert.That(game.SnakeBody.Count, Is.EqualTo(1));
        }

        private static SnakeGameCore NewGame(int seed, int width, int height, int startLength)
        {
            var game = new SnakeGameCore();
            game.Initialize(seed, new GridPosition(width, height), startLength, 0.1f);
            return game;
        }

        private static void SetPrivateSnakeState(
            SnakeGameCore game,
            List<GridPosition> snake,
            SnakeDirection currentDirection,
            GridPosition food)
        {
            var type = typeof(SnakeGameCore);
            var snakeField = type.GetField("_snake", BindingFlags.NonPublic | BindingFlags.Instance);
            var directionField = type.GetField("_currentDirection", BindingFlags.NonPublic | BindingFlags.Instance);
            var queuedDirectionField = type.GetField("_queuedDirection", BindingFlags.NonPublic | BindingFlags.Instance);
            var foodField = type.GetField("<FoodPosition>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
            var stateField = type.GetField("<State>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);

            var list = (List<GridPosition>)snakeField.GetValue(game);
            list.Clear();
            list.AddRange(snake);

            directionField.SetValue(game, currentDirection);
            queuedDirectionField.SetValue(game, null);
            foodField.SetValue(game, food);
            stateField.SetValue(game, SnakeGameState.Running);
        }
    }
}
