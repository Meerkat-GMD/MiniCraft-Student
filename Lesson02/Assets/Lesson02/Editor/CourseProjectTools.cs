using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiniCraft.Course.Editor
{
    public static class CourseProjectTools
    {
        private static string LessonName => new DirectoryInfo(Application.dataPath).Parent.Name;
        private static string LessonRoot => "Assets/" + LessonName;
        private static string ScenePath => LessonRoot + "/Scenes/MiniCraft.unity";

        [Serializable]
        private sealed class CourseProfile
        {
            public int day;
            public string role;
            public string title;
            public string featureLevel;
            public int expectedTodoCount;
            public string controls;
        }

        public static void ConfigureAndValidate()
        {
            var profile = LoadProfile();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            ConfigureScene(scene, profile);
            ValidateScene(scene);
            ValidateTodos(profile);
            ValidateFeatureContract(profile);
            ValidateNoExternalReferences();
            Debug.Log($"COURSE_PROJECT_VALIDATION_PASSED role={profile.role} day={profile.day}");
        }

        private static CourseProfile LoadProfile()
        {
            if (!Regex.IsMatch(LessonName, @"^Lesson0[1-5]$", RegexOptions.CultureInvariant))
            {
                throw new BuildFailedException("Project folder must be named Lesson01 through Lesson05");
            }

            var profileProjectPath = LessonRoot + "/CourseProfile.json";
            var path = ToAbsolutePath(profileProjectPath);
            if (!File.Exists(path))
            {
                throw new BuildFailedException("Missing " + profileProjectPath);
            }

            var profile = JsonUtility.FromJson<CourseProfile>(File.ReadAllText(path));
            if (profile == null
                || profile.day < 1
                || profile.day > 5
                || (profile.role != "Teacher" && profile.role != "Student"))
            {
                throw new BuildFailedException("Course profile is invalid");
            }

            return profile;
        }

        private static void ConfigureScene(Scene scene, CourseProfile profile)
        {
            var instruction = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Text>(true))
                .FirstOrDefault(text => text.gameObject.name == "Instructions");
            if (instruction == null)
            {
                throw new BuildFailedException("Instructions UI was not found");
            }

            instruction.text = $"Lesson {profile.day}: {profile.title}\n{profile.controls}";
            if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
            {
                Camera.main.gameObject.AddComponent<AudioListener>();
            }
            PlayerSettings.productName = $"MiniCraft Lesson{profile.day:00} {profile.role}";
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static void ValidateScene(Scene scene)
        {
            var violations = new List<string>();
            var roots = scene.GetRootGameObjects();
            var requiredRoots = new[] { "Player", "Block World", "Game UI", "MiniCraft Game" };
            foreach (var required in requiredRoots)
            {
                if (!roots.Any(root => root.name == required))
                {
                    violations.Add("Missing Scene root: " + required);
                }
            }

            foreach (var root in roots)
            {
                ValidateNoMissingScripts(root, violations);
            }

            if (violations.Count > 0)
            {
                throw new BuildFailedException(string.Join("\n", violations));
            }
        }

        private static void ValidateNoMissingScripts(GameObject gameObject, List<string> violations)
        {
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gameObject) > 0)
            {
                violations.Add("Missing script on: " + gameObject.name);
            }

            foreach (Transform child in gameObject.transform)
            {
                ValidateNoMissingScripts(child.gameObject, violations);
            }
        }

        private static void ValidateTodos(CourseProfile profile)
        {
            var scriptRoot = ToAbsolutePath(LessonRoot + "/Scripts");
            var scripts = Directory.GetFiles(scriptRoot, "*.cs", SearchOption.AllDirectories);
            var markerPattern = new Regex(@"TODO (?:Day|Lesson) ([1-5])", RegexOptions.CultureInvariant);
            var count = 0;
            var violations = new List<string>();

            foreach (var path in scripts)
            {
                var lines = File.ReadAllLines(path);
                for (var index = 0; index < lines.Length; index++)
                {
                    var match = markerPattern.Match(lines[index]);
                    if (!match.Success)
                    {
                        continue;
                    }

                    count++;
                    if (int.Parse(match.Groups[1].Value) != profile.day)
                    {
                        violations.Add($"Wrong Lesson TODO in {ToProjectPath(path)} line {index + 1}");
                    }

                    var hints = string.Join("\n", lines.Skip(index + 1).Take(4));
                    if (!hints.Contains("Hint 1:")
                        || !hints.Contains("Hint 2:")
                        || !hints.Contains("Hint 3:"))
                    {
                        violations.Add($"Incomplete hints in {ToProjectPath(path)} line {index + 1}");
                    }
                }
            }

            var expected = profile.role == "Teacher" ? 0 : profile.expectedTodoCount;
            if (count != expected)
            {
                violations.Add($"Expected {expected} TODO markers, found {count}");
            }

            if (violations.Count > 0)
            {
                throw new BuildFailedException(string.Join("\n", violations));
            }
        }

        private static void ValidateNoExternalReferences()
        {
            var forbiddenTeacher = "MiniCraft_" + "Teacher";
            var forbiddenStudent = "MiniCraft_" + "Student";
            var roots = new[]
            {
                ToAbsolutePath("Assets"),
                ToAbsolutePath("Packages"),
                ToAbsolutePath("ProjectSettings")
            };
            var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".cs", ".json", ".asset", ".unity", ".prefab", ".md", ".asmdef"
            };

            foreach (var path in roots.SelectMany(root => Directory.GetFiles(root, "*", SearchOption.AllDirectories)))
            {
                if (!extensions.Contains(Path.GetExtension(path)))
                {
                    continue;
                }

                var content = File.ReadAllText(path);
                if (content.Contains(forbiddenTeacher, StringComparison.OrdinalIgnoreCase)
                    || content.Contains(forbiddenStudent, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BuildFailedException("External master reference in " + ToProjectPath(path));
                }
            }
        }

        private static void ValidateFeatureContract(CourseProfile profile)
        {
            var player = File.ReadAllText(ToAbsolutePath(
                LessonRoot + "/Scripts/Player/FirstPersonController.cs"));
            var interaction = File.ReadAllText(ToAbsolutePath(
                LessonRoot + "/Scripts/Interaction/BlockInteractor.cs"));
            var inventory = File.ReadAllText(ToAbsolutePath(
                LessonRoot + "/Scripts/Inventory/InventoryModel.cs"));
            var hotbar = File.ReadAllText(ToAbsolutePath(
                LessonRoot + "/Scripts/UI/HotbarView.cs"));
            var violations = new List<string>();

            if ((profile.role == "Teacher" || profile.day > 1)
                && !player.Contains("Input.GetAxisRaw(\"Horizontal\")"))
            {
                violations.Add("Completed movement contract is missing");
            }

            if ((profile.role == "Teacher" && profile.day >= 2
                    || profile.role == "Student" && profile.day >= 3)
                && !interaction.Contains("Physics.Raycast"))
            {
                violations.Add("Completed targeting contract is missing");
            }

            if ((profile.role == "Teacher" && profile.day >= 3
                    || profile.role == "Student" && profile.day >= 4)
                && (!inventory.Contains("Changed?.Invoke()")
                    || !hotbar.Contains("inventory.Select(index)")))
            {
                violations.Add("Completed inventory contract is missing");
            }

            if ((profile.role == "Teacher" && profile.day >= 4
                    || profile.role == "Student" && profile.day >= 5)
                && (!interaction.Contains("Instantiate(prefab")
                    || !interaction.Contains("IsPlacementBlocked(position)")))
            {
                violations.Add("Completed placement contract is missing");
            }

            if (profile.day == 5
                && (!interaction.Contains("PlayFeedback(true, hit.point, block.gameObject)")
                    || !interaction.Contains("PlayFeedback(false, position, placed)")))
            {
                violations.Add("Day5 feedback routing contract is missing");
            }

            if (profile.role == "Teacher" && profile.day == 5
                && (!interaction.Contains("feedback.PlayMine")
                    || !interaction.Contains("feedback.PlayPlace")))
            {
                violations.Add("Teacher Day5 completed feedback contract is missing");
            }

            if (violations.Count > 0)
            {
                throw new BuildFailedException(string.Join("\n", violations));
            }
        }

        private static string ToAbsolutePath(string projectPath)
        {
            var root = Directory.GetParent(Application.dataPath)?.FullName
                ?? throw new InvalidOperationException("Unity project root was not found");
            return Path.GetFullPath(Path.Combine(root, projectPath));
        }

        private static string ToProjectPath(string absolutePath)
        {
            var root = Directory.GetParent(Application.dataPath)?.FullName
                ?? throw new InvalidOperationException("Unity project root was not found");
            return Path.GetRelativePath(root, absolutePath).Replace('\\', '/');
        }
    }
}
