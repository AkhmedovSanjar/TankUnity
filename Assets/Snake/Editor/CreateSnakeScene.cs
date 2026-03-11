#if UNITY_EDITOR
using SnakeGame.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SnakeGame.Editor
{
    public static class CreateSnakeScene
    {
        private const string ScenePath = "Assets/Snake/Scenes/Snake.unity";

        [MenuItem("Tools/Snake/Create Snake Scene")]
        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = false;
            camera.fieldOfView = 55f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(18, 18, 24, 255);
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 18f, -18f);
            cameraGo.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

            var lightGo = new GameObject("Directional Light", typeof(Light));
            var light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color32(255, 244, 220, 255);
            lightGo.transform.rotation = Quaternion.Euler(50f, -25f, 0f);

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.localScale = Vector3.one;
            canvasRect.anchorMin = Vector2.zero;
            canvasRect.anchorMax = Vector2.one;
            canvasRect.offsetMin = Vector2.zero;
            canvasRect.offsetMax = Vector2.zero;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));

            var controllerGo = new GameObject("SnakeGame");
            var controller = controllerGo.AddComponent<SnakeGameController>();

            var gridGo = new GameObject("Grid3D", typeof(SnakeGridRenderer));

            var hudGo = new GameObject("Hud", typeof(RectTransform), typeof(SnakeHud));
            hudGo.transform.SetParent(canvasGo.transform, false);
            var hudRect = hudGo.GetComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            var touchGo = new GameObject("TouchControls", typeof(RectTransform), typeof(SnakeTouchControls));
            touchGo.transform.SetParent(canvasGo.transform, false);
            var touchRect = touchGo.GetComponent<RectTransform>();
            touchRect.anchorMin = Vector2.zero;
            touchRect.anchorMax = Vector2.one;
            touchRect.offsetMin = Vector2.zero;
            touchRect.offsetMax = Vector2.zero;

            var scoreText = CreateText("ScoreText", hudGo.transform, new Vector2(20f, -20f), new Vector2(0f, 1f), "Score: 0", TextAnchor.UpperLeft, 36);
            var statusText = CreateText("StatusText", hudGo.transform, new Vector2(0f, -20f), new Vector2(0.5f, 1f), string.Empty, TextAnchor.UpperCenter, 36);

            var restartButton = CreateButton("RestartButton", hudGo.transform, new Vector2(-100f, 80f), new Vector2(0.5f, 0f), "Restart");
            var pauseButton = CreateButton("PauseButton", hudGo.transform, new Vector2(100f, 80f), new Vector2(0.5f, 0f), "Pause");

            var upButton = CreateButton("UpButton", touchGo.transform, new Vector2(170f, 250f), new Vector2(0f, 0f), "Up");
            var downButton = CreateButton("DownButton", touchGo.transform, new Vector2(170f, 90f), new Vector2(0f, 0f), "Down");
            var leftButton = CreateButton("LeftButton", touchGo.transform, new Vector2(80f, 170f), new Vector2(0f, 0f), "Left");
            var rightButton = CreateButton("RightButton", touchGo.transform, new Vector2(260f, 170f), new Vector2(0f, 0f), "Right");

            var gridRenderer = gridGo.GetComponent<SnakeGridRenderer>();
            var hud = hudGo.GetComponent<SnakeHud>();
            var touchControls = touchGo.GetComponent<SnakeTouchControls>();

            BindSerializedReference(controller, "gridRenderer", gridRenderer);
            BindSerializedReference(controller, "hud", hud);

            BindSerializedReference(hud, "scoreText", scoreText);
            BindSerializedReference(hud, "statusText", statusText);
            BindSerializedReference(hud, "restartButton", restartButton);
            BindSerializedReference(hud, "pauseButton", pauseButton);
            BindSerializedReference(hud, "pauseButtonText", pauseButton.GetComponentInChildren<Text>());

            BindSerializedReference(touchControls, "controller", controller);
            BindSerializedReference(touchControls, "upButton", upButton);
            BindSerializedReference(touchControls, "downButton", downButton);
            BindSerializedReference(touchControls, "leftButton", leftButton);
            BindSerializedReference(touchControls, "rightButton", rightButton);

            DirectoryCheck();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Snake scene created at {ScenePath}");
        }

        private static void DirectoryCheck()
        {
            var scenesDir = "Assets/Snake/Scenes";
            if (!AssetDatabase.IsValidFolder(scenesDir))
            {
                AssetDatabase.CreateFolder("Assets/Snake", "Scenes");
            }
        }

        private static Text CreateText(string name, Transform parent, Vector2 anchoredPosition, Vector2 anchor, string value, TextAnchor alignment, int size)
        {
            var textGo = new GameObject(name, typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(parent, false);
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

        private static Button CreateButton(string name, Transform parent, Vector2 anchoredPosition, Vector2 anchor, string label)
        {
            var buttonGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(parent, false);
            var rect = buttonGo.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(140f, 60f);

            var image = buttonGo.GetComponent<Image>();
            image.color = new Color32(50, 50, 50, 255);

            var text = CreateText("Label", buttonGo.transform, Vector2.zero, new Vector2(0.5f, 0.5f), label, TextAnchor.MiddleCenter, 24);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0f);
            textRect.anchorMax = new Vector2(1f, 1f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return buttonGo.GetComponent<Button>();
        }

        private static void BindSerializedReference(Object target, string propertyName, Object value)
        {
            var so = new SerializedObject(target);
            var property = so.FindProperty(propertyName);
            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
