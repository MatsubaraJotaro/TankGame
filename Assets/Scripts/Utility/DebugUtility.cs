using UnityEngine;

static class DebugUtility {
    public static void Log(params object[] messages){
#if UNITY_EDITOR
        string message = string.Join(", ", messages);
        Debug.Log(message);
#endif
    }
}
