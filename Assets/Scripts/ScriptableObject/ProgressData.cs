using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ProgressData", menuName = "ScriptableObjects/CreateProgressData")]
public class ProgressData : ScriptableObject {
    [SerializeField]
    private int currentProgress;

    [SerializeField]
    private int editModeProgress;

    [System.Serializable]
    public class UnlockData {
        public int unlockProgress;
        public string[] unlockText;
        public Sprite[] unlockImage;
        public Sprite[] unlockHead;
    }
    [SerializeField]
    private List<UnlockData> unlockData;

    public int GetCurrentProgress() {
        return currentProgress;
    }
    public int GetEditModeProgress() {
        return editModeProgress;
    }
    public void IncreaseEditModeProgress() {
        editModeProgress++;
    }

    public void setProgress(int progress) {
        // DebugUtility.Log("setProgress", currentProgress, progress);
        if (currentProgress < progress) currentProgress = progress;
    }

    public UnlockData GetUnlockData(int progress) {
        foreach (UnlockData data in unlockData) {
            if (data.unlockProgress == progress) return data;
        }
        return null;
    }
}
