using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TutorialManager : Singleton<TutorialManager> {
    [SerializeField]
    private FadeUI moveUI;
    [SerializeField]
    private Image moveUpCheck;
    [SerializeField]
    private Image moveLeftCheck;
    [SerializeField]
    private Image moveDownCheck;
    [SerializeField]
    private Image moveRightCheck;
    [SerializeField]
    private FadeUI shotUI;
    [SerializeField]
    private Text shotCountText;
    [SerializeField]
    private Image shotCountCheck;
    private int shotCount;
    [SerializeField]
    private FadeUI enemyUI;
    [SerializeField]
    private Text enemyCountText;
    [SerializeField]
    private Image enemyCountCheck;
    private int enemyCount;
    [SerializeField]
    private FadeUI bombUI;
    [SerializeField]
    private Text bombCountText;
    [SerializeField]
    private Image bombCountCheck;
    private int bombCount;
    [SerializeField]
    private FadeUI itemUI;
    [SerializeField]
    private Text itemCountText;
    [SerializeField]
    private Image itemCountCheck;
    private int itemCount;
    [SerializeField]
    private GameObject clearPanel;
    [SerializeField]
    private FadeUI fadePanel;
    [SerializeField]
    private string tutorialStage1;
    [SerializeField]
    private string tutorialStage2;
    [SerializeField]
    private string tutorialStage3;
    [SerializeField]
    private string tutorialStage4;

    [SerializeField]
    private ProgressData progressData;

    [SerializeField]
    private Text FPS;

    private int phase;
    // 0: 移動
    // 1: 射撃
    // 2: 敵
    // 3: 爆弾
    // 4: アイテム

    private bool started;

    private bool isFading;

    Player player;
    Player Player {
        get {
            if (player == null) {
                player = GameManager.Instance.playerObject.GetComponent<Player>();
            }
            return player;
        }
        set { player = value; }
    }
    protected override void OnAwake() {
        started = false;
    }

    public void TutorialStart() {
        if (started) return;
        started = true;

        moveUI.SetUIAlpha(0f, 0f);
        shotUI.SetUIAlpha(0f, 0f);
        enemyUI.SetUIAlpha(0f, 0f);
        bombUI.SetUIAlpha(0f, 0f);
        itemUI.SetUIAlpha(0f, 0f);
        moveUpCheck.enabled = false;
        moveLeftCheck.enabled = false;
        moveDownCheck.enabled = false;
        moveRightCheck.enabled = false;
        shotCountText.text = "0/3";
        shotCountCheck.enabled = false;
        shotCount = 0;
        enemyCountText.text = "0/1";
        enemyCountCheck.enabled = false;
        enemyCount = 0;
        bombCountText.text = "0/1";
        bombCountCheck.enabled = false;
        bombCount = 0;
        itemCountText.text = "0/1";
        itemCountCheck.enabled = false;
        itemCount = 0;
        clearPanel.SetActive(false);
        phase = 0;
        isFading = false;

        TweenCallback moveUIDisplay = (() => {
            moveUI.UIFade(1f, 1f, 0.2f);
        });
        GameManager.Instance.DisplayStartPanel(moveUIDisplay);
    }

    private void MoveUIChange(Vector2 moveInput) {
        if (moveInput.x > 0f) moveRightCheck.enabled = true;
        else if (moveInput.x < 0f) moveLeftCheck.enabled = true;
        if (moveInput.y > 0f) moveUpCheck.enabled = true;
        else if (moveInput.y < 0f) moveDownCheck.enabled = true;
        if (moveUpCheck.enabled && moveLeftCheck.enabled && moveDownCheck.enabled && moveRightCheck.enabled) {
            phase = 1;
            StartCoroutine(ChangeTutorialText(moveUI, shotUI));
        }
    }

    private void ShotUIChange() {
        shotCount++;
        shotCountText.text = shotCount + "/3";
        if (shotCount >= 3) {
            shotCountCheck.enabled = true;
            phase = 2;
            StartCoroutine(ChangeStage(tutorialStage2, shotUI, enemyUI));
        }
    }

    public void EnemyBroken() {
        if (phase == 2) {
            enemyCount++;
            enemyCountText.text = enemyCount + "/1";
            if (enemyCount >= 1) {
                enemyCountCheck.enabled = true;
                phase = 3;
                StartCoroutine(ChangeStage(tutorialStage3, enemyUI, bombUI));
            }
        } else if (phase == 3) {
            bombCount++;
            bombCountText.text = bombCount + "/1";
            if (bombCount >= 1) {
                bombCountCheck.enabled = true;
                phase = 4;
                StartCoroutine(ChangeStage(tutorialStage4, bombUI, itemUI));
            }
        } else if (phase == 4) {
            itemCount++;
            itemCountText.text = itemCount + "/1";
            if (itemCount >= 1) {
                itemCountCheck.enabled = true;
                phase = 5;
                Invoke(nameof(TutorialClear), 0.5f);
            }
        }
    }

    private void TutorialClear() {
        foreach (IStageObject stageObject in GameManager.Instance.stageObjects) {
            stageObject.StopMoveFromManager();
        }
        itemUI.SetUIAlpha(0f, 0f);
        clearPanel.SetActive(true);
        progressData.setProgress(1);
    }

    public void PlayerBroken() {
        string currentStage = (phase == 0 || phase == 1) ? tutorialStage1 :
                              (phase == 2) ? tutorialStage2 :
                              (phase == 3) ? tutorialStage3 :
                              tutorialStage4;
        StartCoroutine(ChangeStage(currentStage, null, null));
    }

    private IEnumerator ChangeTutorialText(FadeUI beforeUI, FadeUI afterUI) {
        isFading = true;
        yield return new WaitForSeconds(0.2f);
        beforeUI.UIFade(0f, 0f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        afterUI.UIFade(1f, 1f, 0.2f);
        isFading = false;
    }

    private IEnumerator ChangeStage(string stageName, FadeUI beforeUI, FadeUI afterUI) {
        isFading = true;
        yield return new WaitForSeconds(0.2f);
        fadePanel.UIFade(1f, 0.9f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        // ここでステージ変更
        GameManager.Instance.LoadStage(GameManager.Mode.Tutorial, stageName);
        if (beforeUI != null) beforeUI.SetUIAlpha(0f, 0f);
        if (afterUI != null) afterUI.SetUIAlpha(1f, 1f);
        fadePanel.UIFade(0f, 0f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        isFading = false;
    }

    public void PlayerMove(InputAction.CallbackContext context) {
        if (isFading) return;
        if (phase != 0) return;
        // DebugUtility.Log("PlayerMove");
        MoveUIChange(context.ReadValue<Vector2>());
    }

    public void PlayerShot(InputAction.CallbackContext context) {
        if (isFading) return;
        if (phase != 1) return;
        if (!context.canceled) return;
        // DebugUtility.Log("PlayerShot");
        ShotUIChange();
    }

    public void LoadTitleScene() {
        SceneManager.sceneLoaded += StageSelectSceneLoaded;
        SceneManager.LoadScene("TitleScene");
    }

    private void StageSelectSceneLoaded(Scene next, LoadSceneMode mode) {
        TitleSceneManager.Instance.PlayButtonUsed();
        SceneManager.sceneLoaded -= StageSelectSceneLoaded;
    }

    private void Update() {
        FPS.text = Time.deltaTime.ToString();
    }
}
