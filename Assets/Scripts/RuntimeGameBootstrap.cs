using UnityEngine;
using UnityEngine.SceneManagement;

public static class RuntimeGameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapCurrentScene()
    {
        EnsureCoreSceneObjects(SceneManager.GetActiveScene());
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureCoreSceneObjects(scene);
    }

    private static void EnsureCoreSceneObjects(Scene scene)
    {
        if (!scene.isLoaded)
        {
            return;
        }

        PreventCameraFreeFall(scene);

        if (Object.FindFirstObjectByType<GameUISetup>() == null)
        {
            GameObject setup = new GameObject("GameUISetup");
            setup.AddComponent<GameUISetup>();
        }

        if (scene.buildIndex == 0)
        {
            return;
        }

        PlayerMovement playerMovement = Object.FindFirstObjectByType<PlayerMovement>();
        GameObject playerObject = playerMovement != null ? playerMovement.gameObject : null;

        if (playerObject != null)
        {
            if (playerObject.GetComponent<PlayerCarryController>() == null)
            {
                playerObject.AddComponent<PlayerCarryController>();
            }

            if (playerObject.GetComponent<PlayerRescueInteractor>() == null)
            {
                playerObject.AddComponent<PlayerRescueInteractor>();
            }

            WallRunning wallRunning = playerObject.GetComponent<WallRunning>();
            if (wallRunning != null && wallRunning.wc == null)
            {
                wallRunning.wc = playerObject.GetComponent<WallClimbing>();
            }
        }

        if (Object.FindFirstObjectByType<PauseMenu>() == null)
        {
            GameObject pauseController = new GameObject("PauseMenuController");
            pauseController.AddComponent<PauseMenu>();
        }

        if (Object.FindFirstObjectByType<MissionManager>() == null)
        {
            GameObject missionController = new GameObject("MissionManager");
            missionController.AddComponent<MissionManager>();
        }

        if (Object.FindFirstObjectByType<MissionUI>() == null)
        {
            GameObject missionUi = new GameObject("MissionUI");
            missionUi.AddComponent<MissionUI>();
        }

        if (Object.FindFirstObjectByType<SafeZoneTrigger>() == null)
        {
            Debug.LogWarning("[RuntimeGameBootstrap] No SafeZoneTrigger found in gameplay scene. Civilians cannot be delivered.");
        }
    }

    private static void PreventCameraFreeFall(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Camera[] cameras = roots[i].GetComponentsInChildren<Camera>(true);
            for (int j = 0; j < cameras.Length; j++)
            {
                Rigidbody cameraBody = cameras[j].GetComponent<Rigidbody>();
                if (cameraBody == null)
                {
                    continue;
                }

                cameraBody.linearVelocity = Vector3.zero;
                cameraBody.angularVelocity = Vector3.zero;
                cameraBody.useGravity = false;
            }
        }
    }
}
