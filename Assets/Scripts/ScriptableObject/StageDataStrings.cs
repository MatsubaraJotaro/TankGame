using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageDataStrings", menuName = "ScriptableObjects/CreateStageStringData")]
public class StageDataStrings : ScriptableObject {
    [System.Serializable]
    public class StageDataString {
        public string stageName;
        [TextArea(1, 6)]
        public string stringData;
        public string nextStageName;
        public int progress;
    }

    [SerializeField]
    private List<StageDataString> stageDataStringList = new List<StageDataString>();

    public string GetDataString(string stageName) {
        if (stageName == "Edit") return "QEWQf8WHu0jY9Q";
        foreach (StageDataString stageDataString in stageDataStringList) {
            if (stageDataString.stageName == stageName) return stageDataString.stringData;
        }
        return "";
    }

    public string GetNextStageName(string stageName) {
        foreach (StageDataString stageDataString in stageDataStringList) {
            if (stageDataString.stageName == stageName) return stageDataString.nextStageName;
        }
        return "";
    }

    public int GetClearProgress(string stageName) {
        foreach (StageDataString stageDataString in stageDataStringList) {
            if (stageDataString.stageName == stageName) return stageDataString.progress;
        }
        return 0;
    }
}
