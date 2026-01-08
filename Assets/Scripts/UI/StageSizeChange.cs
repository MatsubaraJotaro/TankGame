using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSizeChange : MonoBehaviour {
    [SerializeField]
    private StageSizeButton smallButton;
    [SerializeField]
    private StageSizeButton largeButton;
    [SerializeField]
    private GameObject lockImage;
    [SerializeField]
    private int unlockProgress;
    private bool locked;

    [SerializeField]
    private AudioClip buttonSelect;

    void Start() {
        // DebugUtility.Log("StageSizeChange Start", GameManager.Instance.currentMode);
        locked = GameManager.Instance.currentProgress < unlockProgress;
        if (GameManager.Instance.currentMode == GameManager.Mode.Edit) SetSize(true, false);
        lockImage.SetActive(locked);
    }

    public void SetSize(bool setSmall, bool playSound = true) {
        if (locked) return;
        if (playSound) SoundManager.Instance.Play(buttonSelect);
        // this.setSmall = setSmall;
        smallButton.SetButtonUI(setSmall);
        largeButton.SetButtonUI(setSmall);
        GameManager.Instance.EditStageSizeChange(setSmall);
    }
}
