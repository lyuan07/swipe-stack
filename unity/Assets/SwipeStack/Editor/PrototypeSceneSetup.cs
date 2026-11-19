using System;
using System.IO;
using SwipeStack.Core;
using SwipeStack.Unity;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SwipeStack.Editor
{
    public static class PrototypeSceneSetup
    {
        private const string SceneDirectory = "Assets/SwipeStack/Scenes";
        private const string ScenePath = SceneDirectory + "/TouchPrototype.unity";

        public static void CreateAndValidate()
        {
            Directory.CreateDirectory(SceneDirectory);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Swipe Stack Prototype");
            root.AddComponent<SwipeStackPrototype>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new InvalidOperationException("Unity could not save the touch prototype scene.");
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.productName = "Swipe Stack";
            PlayerSettings.companyName = "Leverage Lab";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.defaultScreenWidth = 390;
            PlayerSettings.defaultScreenHeight = 844;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            ValidateScene();
            ValidateInteractionCore();
            ValidatePlayLoopCore();
            Debug.Log("SWIPE_STACK_VALIDATION_PASSED: scene, interaction core, and play-loop core are valid.");
        }

        public static void BuildMacPrototype()
        {
            CreateAndValidate();

            var outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "macOS", "Swipe Stack.app"));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None,
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("The macOS prototype build failed: " + report.summary.result);
            }

            Debug.Log("SWIPE_STACK_MAC_BUILD_PASSED: " + outputPath);
        }

        public static void BuildAndroidPrototype()
        {
            CreateAndValidate();

            var outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Android", "SwipeStack.apk"));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.leveragelab.swipestack");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("The Android prototype build failed: " + report.summary.result);
            }

            Debug.Log("SWIPE_STACK_ANDROID_BUILD_PASSED: " + outputPath);
        }

        private static void ValidateScene()
        {
            var opened = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var prototype = UnityEngine.Object.FindFirstObjectByType<SwipeStackPrototype>();
            if (!opened.IsValid() || prototype == null)
            {
                throw new InvalidOperationException("The saved scene does not contain the Swipe Stack prototype.");
            }

            var enabledScene = Array.Find(EditorBuildSettings.scenes, candidate => candidate.path == ScenePath && candidate.enabled);
            if (enabledScene == null)
            {
                throw new InvalidOperationException("The touch prototype scene is not enabled in build settings.");
            }
        }

        private static void ValidateInteractionCore()
        {
            var board = new SwipeBoard(4, 4);
            for (var column = 0; column < 4; column += 1)
            {
                board.SetTile(new BoardCell(column, 0), column + 1);
            }

            var input = new DragInteractionController(board, 100f, 100f);
            if (!input.Begin(7, 50f, 50f))
            {
                throw new InvalidOperationException("The first tile was not selectable.");
            }

            if (input.Move(7, 50f, 350f).Count != 0)
            {
                throw new InvalidOperationException("A vertical drag created a swap.");
            }

            if (input.Move(7, 360f, 350f).Count != 3 || board.GetTile(new BoardCell(3, 0)) != 1)
            {
                throw new InvalidOperationException("The selected tile did not traverse three cells.");
            }
        }

        private static void ValidatePlayLoopCore()
        {
            var board = new SwipeBoard(3, 4);
            board.SetTile(new BoardCell(0, 0), 1);
            board.SetTile(new BoardCell(1, 0), 1);
            board.SetTile(new BoardCell(2, 0), 1);

            var result = BoardResolver.Resolve(board);
            if (result.TotalCleared != 3 || result.Score != 30)
            {
                throw new InvalidOperationException("A direct three-tile match did not resolve correctly.");
            }

            if (!StackRaiser.TryRaise(board, new[] { 1, 2, 3 }))
            {
                throw new InvalidOperationException("An empty board did not accept a new bottom row.");
            }

            var riser = new ContinuousStackRiser(0.25f);
            if (riser.Advance(board, new[] { 2, 3, 4 }, 0.5f) != RiseAdvanceResult.Advancing ||
                board.GetTile(new BoardCell(0, 0)) != 1)
            {
                throw new InvalidOperationException("A partial continuous rise mutated the board before completing a row.");
            }

            board.SetTile(new BoardCell(0, board.Height - 1), 5);
            riser.Reset();
            if (riser.Advance(board, new[] { 2, 3, 4 }, 0.25f) != RiseAdvanceResult.CeilingHit)
            {
                throw new InvalidOperationException("A top tile did not reach the ceiling after its travel window.");
            }
        }
    }
}
