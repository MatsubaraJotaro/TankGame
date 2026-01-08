using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ScaleByPointerUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    [HideInInspector]
    public bool locked;
    public void OnPointerEnter(PointerEventData eventData) {
        if (locked) return;
        transform.DOScale(1.1f, 0.1f).SetEase(Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData) {
        if (locked) return;
        transform.DOScale(1f, 0.1f).SetEase(Ease.OutQuad);
    }

    public void ResetSize() {
        transform.localScale = Vector3.one;
    }
}
