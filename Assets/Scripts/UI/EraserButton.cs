using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EraserButton : MonoBehaviour, IPointerDownHandler {
    private bool isUsed;
    private Image image;

    [SerializeField]
    private AudioClip buttonSelect;

    void Start() {
        image = GetComponent<Image>();
        SetButtonUI(false);
    }

    public void OnPointerDown(PointerEventData eventData) {
        // DebugUtility.Log("pointer down");
        SoundManager.Instance.Play(buttonSelect);
        SetButtonUI(!isUsed);
        GameManager.Instance.EditActionChange(isUsed ? GameManager.EditAction.Erase : GameManager.EditAction.None);
    }

    public void SetButtonUI(bool used) {
        isUsed = used;
        image.color = used ? Color.gray : Color.white;
    }
}
