using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class StageSelectButton : MonoBehaviour, IPointerDownHandler/*, IPointerEnterHandler, IPointerExitHandler*/ {
    [SerializeField]
    private string stageName;
    [SerializeField]
    private GameObject lockImage;
    [SerializeField]
    private int unlockProgress;
    private bool locked;
    private ScaleByPointerUI scaleByPointerUI;

    void Start() {
        locked = TitleSceneManager.Instance.currentProgress < unlockProgress;
        lockImage.SetActive(locked);
        scaleByPointerUI = GetComponent<ScaleByPointerUI>();
        if (scaleByPointerUI != null) scaleByPointerUI.locked = locked;
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (locked) return;
        SoundManager.Instance.Play(TitleSceneManager.Instance.buttonSelectClip);
        transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack).OnComplete(() => TitleSceneManager.Instance.LoadStage(stageName));
    }
}
