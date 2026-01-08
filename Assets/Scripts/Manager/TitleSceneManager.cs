using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleSceneManager : Singleton<TitleSceneManager> {
    [SerializeField]
    private GameObject TitlePanel;
    [SerializeField]
    private GameObject editButton;
    [SerializeField]
    private GameObject editButtonLockImage;
    [SerializeField]
    private GameObject StageSelectPanel;
    [SerializeField]
    private RectTransform stageSelectButtons;
    [SerializeField]
    private GameObject leftPageButton;
    [SerializeField]
    private GameObject rightPageButton;
    [SerializeField]
    private int stageSelectMaxPage;
    private int currentPage;

    [SerializeField]
    private StageDataStrings stageDataStrings;

    [SerializeField]
    private ProgressData progressData;
    public int currentProgress { get; private set; }

    public AudioClip buttonSelectClip;

    private string stageName = "";
    // private string stage1Data = "QEWQf8WHu0jY9Q";

    protected override void OnAwake() {
        // TitlePanel.SetActive(true);
        // StageSelectPanel.SetActive(false);
        currentPage = 0;
        leftPageButton.SetActive(false);
        rightPageButton.SetActive(currentPage < stageSelectMaxPage - 1);
        currentProgress = progressData.GetCurrentProgress();
        bool editButtonEnable = currentProgress > 1;
        editButtonLockImage.SetActive(!editButtonEnable);
        Button button = editButton.GetComponent<Button>();
        if (button != null) button.interactable = editButtonEnable;
        ScaleByPointerUI scaleByPointerUI = editButton.GetComponent<ScaleByPointerUI>();
        if (scaleByPointerUI != null) scaleByPointerUI.locked = !editButtonEnable;
    }

    public void PlayButtonUsed() {
        SoundManager.Instance.Play(buttonSelectClip);
        // DebugUtility.Log("PlayButtonUsed");
        if (progressData.GetCurrentProgress() == 0) {
            TutorialButtonUsed();
        } else {
            TitlePanel.SetActive(false);
            StageSelectPanel.SetActive(true);
        }
    }
    public void EditButtonUsed() {
        Invoke(nameof(EditSceneLoad), buttonSelectClip.length);
        SoundManager.Instance.Play(buttonSelectClip);
    }
    private void EditSceneLoad() {
        SceneManager.sceneLoaded += EditSceneLoaded;
        // DebugUtility.Log(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene("EditScene");
    }
    public void QuitButtonUsed() {
        Invoke(nameof(QuitGame), buttonSelectClip.length);
        SoundManager.Instance.Play(buttonSelectClip);
    }
    public void QuitGame() {
        DOTween.Clear();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void BackToTitleButtonUsed() {
        SoundManager.Instance.Play(buttonSelectClip);
        StageSelectPanel.SetActive(false);
        TitlePanel.SetActive(true);
    }
    public void LoadStage(string stageName) {
        this.stageName = stageName;
        // this.stageName = stageDataStrings.GetDataString(stageName);
        // DebugUtility.Log("StageSelect", stageName, stageData);
        if (stageName != "") {
            SceneManager.sceneLoaded += PlaySceneLoaded;
            SceneManager.LoadScene("PlayScene");
        } else {
            Debug.LogWarning("無効なstageName: " + stageName);
        }
    }
    public void TutorialButtonUsed() {
        Invoke(nameof(LoadTutorial), buttonSelectClip.length);
        SoundManager.Instance.Play(buttonSelectClip);
    }
    public void LoadTutorial() {
        SceneManager.sceneLoaded += TutorialSceneLoaded;
        // DebugUtility.Log(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene("TutorialScene");
    }
    public void PageLeft() {
        SoundManager.Instance.Play(buttonSelectClip);
        stageSelectButtons.DOMoveX(1920f, 0.5f).SetRelative(true).SetEase(Ease.OutQuad);
        currentPage--;
        leftPageButton.SetActive(currentPage > 0);
        rightPageButton.SetActive(true);
    }
    public void PageRight() {
        SoundManager.Instance.Play(buttonSelectClip);
        stageSelectButtons.DOMoveX(-1920f, 0.5f).SetRelative(true).SetEase(Ease.OutQuad);;
        currentPage++;
        leftPageButton.SetActive(true);
        rightPageButton.SetActive(currentPage < stageSelectMaxPage - 1);
    }

    private void EditSceneLoaded(Scene next, LoadSceneMode mode) {
        // GameManager.Instance.LoadStage(GameManager.Mode.Edit, "QEWQf8WHu0jY9Q");
        GameManager.Instance.LoadStage(GameManager.Mode.Edit, "EmptySmallStage");
        SceneManager.sceneLoaded -= EditSceneLoaded;
    }
    private void PlaySceneLoaded(Scene next, LoadSceneMode mode) {
        GameManager.Instance.LoadStage(GameManager.Mode.Play, stageName);
        SceneManager.sceneLoaded -= PlaySceneLoaded;
    }
    private void TutorialSceneLoaded(Scene next, LoadSceneMode mode) {
        // GameManager.Instance.LoadStage(GameManager.Mode.Edit, "QEWQf8WHu0jY9Q");
        GameManager.Instance.LoadStage(GameManager.Mode.Tutorial, "Tutorial1");
        SceneManager.sceneLoaded -= TutorialSceneLoaded;
    }
}
