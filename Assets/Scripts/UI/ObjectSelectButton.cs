using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ObjectSelectButton : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler {
    // private Image image;
    [SerializeField]
    private GameObject target;
    public IStageObject targetObject { get; private set; }
    [SerializeField]
    private GameObject headImage;
    [SerializeField]
    private GameObject lockImage;
    [SerializeField]
    private int unlockProgress;
    private bool selected;
    private bool locked;

    private void Start() {
        locked = GameManager.Instance.currentProgress < unlockProgress;
        lockImage.SetActive(locked);
        if (headImage != null) headImage.SetActive(!locked);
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
        // DebugUtility.Log("object select button", name);
        if (selected || locked) return;
        SetButtonUI(true);
        if (targetObject == null) targetObject = target.GetComponent<IStageObject>();
        GameManager.Instance.SelectByButton(this);
    }

    public void SetButtonUI(bool selected) {
        this.selected = selected;
        transform.localScale = selected ? new Vector3(1.1f, 1.1f, 1f) : new Vector3(0.9f, 0.9f, 1f);
    }
}
