using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using DG.Tweening;

public class TileSelectButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler {
    public TileBase targetTile;
    [SerializeField]
    private GameObject lockImage;
    [SerializeField]
    private int unlockProgress;
    private bool selected;
    private bool locked;

    private void Start() {
        locked = GameManager.Instance.currentProgress < unlockProgress;
        lockImage.SetActive(locked);
    }

    public void OnPointerEnter(PointerEventData eventData) {
        if (selected || locked) return;
        transform.DOScale(1.05f, 0.1f).SetEase(Ease.OutQuad);
    }
    public void OnPointerExit(PointerEventData eventData) {
        if (selected || locked) return;
        transform.DOScale(1f, 0.1f).SetEase(Ease.OutQuad);
    }
    public void OnPointerDown(PointerEventData eventData) {
        if (selected || locked) return;
        SetButtonUI(true);
        GameManager.Instance.SelectByButton(this);
    }

    public void SetButtonUI(bool selected) {
        this.selected = selected;
        transform.localScale = selected ? new Vector3(1.1f, 1.1f, 1f) : new Vector3(0.9f, 0.9f, 1f);
    }
}
