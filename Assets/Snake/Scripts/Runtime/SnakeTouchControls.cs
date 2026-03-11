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
    }
}
