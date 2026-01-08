using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StageSizeButton : MonoBehaviour, IPointerDownHandler {
    [SerializeField]
    private StageSizeChange stageSizeButton;
    [SerializeField]
    private bool setSmall;
    private Image image;
    private bool isUsed;

    private void Awake() {
        image = GetComponent<Image>();
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (isUsed) return;
        stageSizeButton.SetSize(setSmall);
    }

    public void SetButtonUI(bool setSmall) {
        if (setSmall == this.setSmall) {
            isUsed = true;
            image.color = Color.gray;
        } else {
            isUsed = false;
            image.color = Color.white;
        }
    }
}
