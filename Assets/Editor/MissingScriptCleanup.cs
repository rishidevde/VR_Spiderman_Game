using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MissingScriptCleanup
{
    [MenuItem("Tools/Cleanup/Find Missing Scripts In Open Scenes")]
    public static void FindMissingScriptsInOpenScenes()
    {
        int sceneObjectCount = 0;
        int missingCount = 0;

        foreach (GameObject root in GetOpenSceneRoots())
        {
            ScanHierarchy(root, ref sceneObjectCount, ref missingCount);
        }

        Debug.Log($"Missing script scan complete. Checked {sceneObjectCount} GameObjects in open scenes. Missing components found: {missingCount}.");
    }

    [MenuItem("Tools/Cleanup/Remove Missing Scripts In Open Scenes And Prefabs")]
    public static void RemoveMissingScriptsInOpenScenesAndPrefabs()
    {
        int removedFromScenes = RemoveMissingScriptsFromOpenScenes();
        int removedFromPrefabs = RemoveMissingScriptsFromPrefabs();

        AssetDatabase.SaveAssets();

        Debug.Log($"Missing script cleanup complete. Removed {removedFromScenes} from open scenes and {removedFromPrefabs} from prefabs.");
    }

    private static int RemoveMissingScriptsFromOpenScenes()
    {
        int removedTotal = 0;

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded)
            {
                continue;
            }

            bool sceneChanged = false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                int removed = RemoveFromHierarchy(root);
                if (removed > 0)
                {
                    removedTotal += removed;
                    sceneChanged = true;
                }
            }

            if (sceneChanged)
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }

        return removedTotal;
    }

    private static int RemoveMissingScriptsFromPrefabs()
    {
        int removedTotal = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);

            try
            {
                int removed = RemoveFromHierarchy(prefabRoot);
                if (removed > 0)
                {
                    PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                    removedTotal += removed;
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        return removedTotal;
    }

    private static int RemoveFromHierarchy(GameObject root)
    {
        int removed = 0;
        Stack<Transform> stack = new Stack<Transform>();
        stack.Push(root.transform);

        while (stack.Count > 0)
        {
            Transform current = stack.Pop();
            removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(current.gameObject);

            for (int i = 0; i < current.childCount; i++)
            {
                stack.Push(current.GetChild(i));
            }
        }

        return removed;
    }

    private static void ScanHierarchy(GameObject root, ref int objectCount, ref int missingCount)
    {
        Stack<Transform> stack = new Stack<Transform>();
        stack.Push(root.transform);

        while (stack.Count > 0)
        {
            Transform current = stack.Pop();
            objectCount++;
            missingCount += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(current.gameObject);

            for (int i = 0; i < current.childCount; i++)
            {
                stack.Push(current.GetChild(i));
            }
        }
    }

    private static IEnumerable<GameObject> GetOpenSceneRoots()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded)
            {
                continue;
            }

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                yield return root;
            }
        }
    }
}
