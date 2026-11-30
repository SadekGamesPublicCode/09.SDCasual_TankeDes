using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class VersionInfo
{
    public string latestVersion;
    public string minRequiredVersion;
    public string storeUrl;
    public string releaseNotes;
}

public class UpdateCheckerSC : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string versionJsonUrl = "https://sadekgamespubliccode.github.io/game-versions/SDC9/sdc9-version.json";
    [SerializeField] GeneralSC genCtr;
    private void Start()
    {
        print("Start check Update");
        StartCoroutine(CheckForUpdates());
    }

    private IEnumerator CheckForUpdates()
    {
        print("In start to check Update");
        // Append a timestamp query parameter to bypass aggressive CDN/browser caching
        string urlWithNoCache = $"{versionJsonUrl}?t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        using (UnityWebRequest request = UnityWebRequest.Get(urlWithNoCache))
        {
            request.timeout = 10;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Update check failed: {request.error}");
                yield break;
            }

            try
            {
                VersionInfo remoteInfo = JsonUtility.FromJson<VersionInfo>(request.downloadHandler.text);
                EvaluateVersion(remoteInfo);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to parse version JSON: {ex.Message}");
            }
        }
    }

    private void EvaluateVersion(VersionInfo remote)
    {
        // Ensure Application.version uses Major.Minor.Build format (e.g., "1.0.0")
        Version currentVersion = new Version(Application.version);
        Version latestVersion = new Version(remote.latestVersion);
        Version minVersion = new Version(remote.minRequiredVersion);

        if (currentVersion < minVersion)
        {
            // Force Update: Block gameplay and hide the "Later" button
            ShowUpdatePopup(remote, isForced: true);
        }
        else if (currentVersion < latestVersion)
        {
            // Optional Update: Allow the player to dismiss the prompt
            ShowUpdatePopup(remote, isForced: false);
        }
        else
        {
            Debug.Log("App is up Updated.");
        }
    }

    private void ShowUpdatePopup(VersionInfo info, bool isForced)
    {
        print("app need update");
        genCtr.OnShowNotify();
        Debug.Log($"Update available ({info.latestVersion}). Forced: {isForced}. Notes: {info.releaseNotes}");
        // Activate your UI panel here and wire the "Update" button to:
        // Application.OpenURL(info.storeUrl);
    }
}
