using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageObjectId", menuName = "ScriptableObjects/CreateStageObjectIdData")]
public class StageObjectId : ScriptableObject {
    [System.Serializable]
    public class StageObjectAndId {
        public GameObject prefab;
        public int id;
        [HideInInspector]
        public IStageObject script;
    }

    [SerializeField]
    private List<StageObjectAndId> stageObjectAndIds = new List<StageObjectAndId>();

    public GameObject GetStageObjectPrefab(int id) {
        foreach (StageObjectAndId stageObjectAndId in stageObjectAndIds) {
            // DebugUtility.Log(stageObjectAndId.id, stageObjectAndId.prefab);
            if (stageObjectAndId.id == id) return stageObjectAndId.prefab;
        }
        return null;
    }
    public int GetStageObjectId(IStageObject stageObject) {
        if (stageObject != null) {
            foreach (StageObjectAndId stageObjectAndId in stageObjectAndIds) {
                if (stageObjectAndId.script == null) {
                    // DebugUtility.Log("set script of id " + stageObjectAndId.id);
                    stageObjectAndId.script = stageObjectAndId.prefab.GetComponent<IStageObject>();
                }
                // DebugUtility.Log(stageObjectAndId.prefab.name, stageObjectAndId.script.GameObject.name, stageObject.GameObject.name);
                if ((stageObject is ItemBulletChange itemBulletChange) && (stageObjectAndId.script is ItemBulletChange itemBulletChangeId)) {
                    if (itemBulletChangeId.bulletName == itemBulletChange.bulletName) return stageObjectAndId.id;
                } else if (stageObjectAndId.script.GetType().FullName == stageObject.GetType().FullName) return stageObjectAndId.id;
                // if (stageObjectAndId.script.GameObject.name == stageObject.GameObject.name) return stageObjectAndId.id;
            }
        }
        return -1;
    }
}
