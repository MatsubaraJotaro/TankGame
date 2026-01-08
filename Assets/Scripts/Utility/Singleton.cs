using Unity.VisualScripting;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T> {
    private static T instance;
    public static T Instance {
        get {
            if (instance == null) {
                Object T_Object = FindObjectOfType(typeof(T));
                if (T_Object != null) instance = T_Object.GetComponent<T>();
                else instance = new GameObject(typeof(T).ToString()).AddComponent<T>() as T;
                instance.GetComponent<Singleton<T>>().Awake();
            }

            return instance;
        }
    }

    private void Awake() {
        T t_component = GetComponent<T>();
        if (t_component == null) return;

        if (instance == null) {
            instance = t_component;
            OnAwake();
        } else if (instance != t_component) {
            DestroyImmediate(this.gameObject);
        }
    }

    protected virtual void OnAwake() { }
}
