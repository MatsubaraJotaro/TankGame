using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Tilemaps;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

public class GameManager : Singleton<GameManager> {
    public enum Mode {
        None,
        Edit,
        Play,
        Try,
        Tutorial
    }
    [HideInInspector]
    public Mode currentMode;

    private PlayerInput playerInput;
    private Vector2 dragInput;

    public enum EditAction {
        None,
        Move,
        Paint,
        Erase
    }
    private EditAction currentAction;
    private bool currentSelectIsTile;
    private IStageObject currentSelectedObject;
    private IStageObject beforeSelectedObject;
    private TileBase beforeSelectedTile;

    private bool isDragging;
    List<Vector2Int> dragAddTilePositions = new List<Vector2Int>();

    public List<IStageObject> stageObjects {get; private set;}

    private string currentStageData;
    public Vector2Int stageSize { get; private set; }

    [SerializeField]
    private StageDataStrings stageDataStrings;

    [SerializeField]
    private Transform stageObjectsParent;
    [SerializeField]
    private StageObjectId stageObjectIdData;
    [HideInInspector]
    public GameObject playerObject;
    private int enemyCount;

    [SerializeField]
    private RectTransform editPanelLeft;
    [SerializeField]
    private RectTransform editPanelUp;
    [SerializeField]
    private Transform tileButtonParent;
    private List<TileSelectButton> tileSelectButtons;
    [SerializeField]
    private Transform enemyButtonParent;
    [SerializeField]
    private Transform itemButtonParent;
    private List<ObjectSelectButton> objectSelectButtons;
    [SerializeField]
    private EraserButton eraserButton;
    private bool buttonDown = false;

    [SerializeField]
    private RectTransform retryPanel;

    [SerializeField]
    private RectTransform clearPanel;

    [SerializeField]
    private RectTransform startPanel;
    private Image startPanelImage;
    [SerializeField]
    private Text stageNameText;

    [SerializeField]
    private RectTransform itemPanel;
    [SerializeField]
    private Image itemImage;

    [SerializeField]
    private GameObject unlockPanel;
    [SerializeField]
    private Text unlockText;
    [SerializeField]
    private Image unlockImage;
    [SerializeField]
    private Image unlockHead;
    private int currentEditUnlockProgress;
    private int unlockCount;

    [SerializeField]
    private ProgressData progressData;
    public int currentProgress { get; private set; }

    private bool stageLoaded = false;
    private string currentStageName;

    [SerializeField]
    private AudioClip setObjectClip;
    [SerializeField]
    private AudioClip eraseObjectClip;
    [SerializeField]
    private AudioClip buttonSelectClip;

    [SerializeField]
    private Mode debugMode;
    [SerializeField]
    private string debugStageName;

    protected override void OnAwake() {
        // DebugUtility.Log("on awake");
        playerInput = GetComponent<PlayerInput>();
        stageObjects = new List<IStageObject>();
        enemyCount = 0;
        startPanelImage = startPanel.GetComponent<Image>();
        currentProgress = progressData.GetCurrentProgress();
    }
    private void Start() {
        // DebugUtility.Log("start", stageLoaded);
        if (stageLoaded) return;
        LoadStage(debugMode, debugStageName);
        // DebugLoadStage(debugMode, new Vector2Int(35, 20));
    }
    public void LoadStage(Mode mode, string stageName) {
        stageLoaded = true;
        currentMode = mode;
        currentStageName = stageName;
        string strStageData = stageDataStrings.GetDataString(stageName);
        // DebugUtility.Log(strStageData, strStageData == "", strStageData == null);
        if (strStageData != "") {
            StageData stageData = StageDataSaveLoad.Instance.StringToStageData(strStageData);
            currentStageData = strStageData;
            // DebugUtility.Log(stageData, strStageData);
            InitStageFromData(stageData);
            stageNameText.text = stageName.Contains("Tutorial") ? "チュートリアル" : stageName;
            ModeChange(currentMode);
        } else {
            Debug.LogWarning("無効なstageName: " + stageName);
        }
    }
    private void DebugLoadStage(Mode mode, Vector2Int stageSize) {
        stageLoaded = true;
        currentMode = mode;
        this.stageSize = stageSize;
        stageObjects = new List<IStageObject>();
        enemyCount = 0;
        CameraMove(currentMode, true);
        ModeChange(currentMode);
    }
    private void EditModeStart() {
        currentMode = Mode.Edit;
        currentAction = EditAction.None;
        playerInput.ActivateInput();
        tileSelectButtons = new List<TileSelectButton>();
        for (int i = 0; i < tileButtonParent.childCount; i++) {
            TileSelectButton button = tileButtonParent.GetChild(i).GetComponent<TileSelectButton>();
            if (button == null) continue;
            tileSelectButtons.Add(button);
        }
        objectSelectButtons = new List<ObjectSelectButton>();
        for (int i = 0; i < enemyButtonParent.childCount; i++) {
            ObjectSelectButton button = enemyButtonParent.GetChild(i).GetComponent<ObjectSelectButton>();
            if (button == null) continue;
            objectSelectButtons.Add(button);
        }
        for (int i = 0; i < itemButtonParent.childCount; i++) {
            ObjectSelectButton button = itemButtonParent.GetChild(i).GetComponent<ObjectSelectButton>();
            if (button == null) continue;
            objectSelectButtons.Add(button);
        }
        // DebugUtility.Log("objectSelectButtons count", objectSelectButtons.Count);
        StageGrid.Instance.SetStageGridLine();
        // DebugUtility.Log("EditModeStart", tileSelectButtons);
        EditModeDisplayUnlockPanel();
    }
    private void PlayModeStart() {
        // DebugUtility.Log("PlayModeStart");
        currentMode = Mode.Play;
        playerInput.DeactivateInput();
        StageGrid.Instance.InitStageGridForAStarSearch();
    }

    private void TryModeStart() {
        StageData stageData = GetCurrentStageData();
        currentStageData = StageDataSaveLoad.Instance.StageDataToString(stageData);
        InitStageFromData(stageData);
        currentMode = Mode.Try;
        playerInput.DeactivateInput();
        StageGrid.Instance.InitStageGridForAStarSearch();
        StageGrid.Instance.DisappearStageGridLine();
    }

    private void TutorialModeStart() {
        playerInput.DeactivateInput();
        StageGrid.Instance.InitStageGridForAStarSearch();
        StageGrid.Instance.DisappearStageGridLine();
        TutorialManager.Instance.TutorialStart();
    }

    private void InitStageFromData(StageData stageData) {
        foreach (IStageObject stageObject in stageObjects) {
            if(stageObject != null) stageObject.Destroy();
        }
        stageSize = new Vector2Int(stageData.gridData.GetLength(0), stageData.gridData.GetLength(1));
        StageGrid.Instance.InitAllTile(stageData.gridData);
        stageObjects = new List<IStageObject>();
        enemyCount = 0;
        // DebugUtility.Log("InitStageFromData", stageSize, stageData.stageObjects.Count);
        foreach ((int, Vector2Int) stageObject in stageData.stageObjects) {
            GameObject gameObject = stageObjectIdData.GetStageObjectPrefab(stageObject.Item1);
            Vector2 position = stageObject.Item2 + 0.5f * Vector2.one;
            // DebugUtility.Log(position.x, position.y);
            GameObject instantiated = Instantiate(gameObject, position, Quaternion.identity);
            instantiated.transform.parent = stageObjectsParent;
            AddStageObject(instantiated.GetComponent<IStageObject>());
        }
        // DebugUtility.Log("InitStageFromData playerObject", playerObject.GetInstanceID());
        CameraMove(currentMode, true);
    }

    public void AddStageObject(IStageObject stageObject) {
        if (stageObjects.Contains(stageObject)) return;
        stageObjects.Add(stageObject);
        if (stageObject is Player) playerObject = stageObject.GameObject;
            else if (stageObject.GameObject.tag == "Enemy") {
                // DebugUtility.Log(stageObject.GameObject.name, enemyCount);
                enemyCount++;
            }
    }

    private void CleanStageObjectList() {
        List<IStageObject> nullObjects = new List<IStageObject>();
        foreach (IStageObject stageObject in stageObjects) {
            if (stageObject == null || stageObject.GameObject == null) nullObjects.Add(stageObject);
        }
        foreach (IStageObject nullObject in nullObjects) {
            stageObjects.Remove(nullObject);
        }
    }

    private void ModeChange(Mode mode) {
        // DebugUtility.Log("ModeChange", mode);
        itemPanel.gameObject.SetActive(false);
        unlockPanel.SetActive(false);
        CameraMove(mode);
        EditPanelMove(mode);
        if (mode == Mode.Play) {
            retryPanel.gameObject.SetActive(false);
            clearPanel.gameObject.SetActive(false);
            StageGrid.Instance.DisappearStageGridLine();
            TweenCallback playModeStart = (() => {
                PlayModeStart();
                // CleanStageObjectList();
                foreach (IStageObject stageObject in stageObjects) {
                    if (stageObject == null || stageObject.GameObject == null) {
                        continue;
                    }
                    // DebugUtility.Log("ModeChange", stageObject.GameObject.name);
                    stageObject.ModeChange(mode);
                }
            });
            DisplayStartPanel(playModeStart);
        } else {
            if (mode == Mode.Edit) {
                EditModeStart();
            } else if (mode == Mode.Try) {
                TryModeStart();
            } else if (mode == Mode.Tutorial) {
                TutorialModeStart();
            }
            foreach (IStageObject stageObject in stageObjects) {
                if (stageObject == null || stageObject.GameObject == null) {
                    continue;
                }
                // DebugUtility.Log("ModeChange", stageObject.GameObject.name);
                stageObject.ModeChange(mode);
            }
        }
        Input.ResetInputAxes();
    }

    public void DisplayStartPanel(TweenCallback onComplete) {
        startPanel.gameObject.SetActive(true);
        // DebugUtility.Log(stageNameText.rectTransform.position);
        float stageNameTextCenterPoint = stageNameText.rectTransform.position.x;
        stageNameText.rectTransform.position = new Vector2(stageNameTextCenterPoint - 1300, stageNameText.rectTransform.position.y);
        Sequence sequence = DOTween.Sequence();
        float duration = 0.5f;
        sequence.Join(startPanelImage.DOColor(new Color(1f, 1f, 1f, 0.8f), duration));
        sequence.Join(stageNameText.DOColor(new Color(0f, 0f, 0f, 1f), duration));
        sequence.Join(stageNameText.rectTransform.DOMoveX(stageNameTextCenterPoint, duration));
        sequence.AppendInterval(1f);
        sequence.Append(startPanelImage.DOColor(new Color(1f, 1f, 1f, 0f), duration));
        sequence.Join(stageNameText.DOColor(new Color(0f, 0f, 0f, 0f), duration));
        sequence.Join(stageNameText.rectTransform.DOMoveX(stageNameTextCenterPoint + 1300, duration)
        .OnComplete(onComplete));
        sequence.OnComplete(() => {
            // DebugUtility.Log("DisplayStartPanel complete");
            stageNameText.rectTransform.position = new Vector2(stageNameTextCenterPoint, stageNameText.rectTransform.position.y);
            startPanel.gameObject.SetActive(false);
        }).Play();
    }

    private void CameraMove(Mode mode, bool immediately = false) {
        // DebugUtility.Log("CameraMove", mode, stageSize, immediately);
        Sequence sequence = DOTween.Sequence();
        float duration = (!immediately) ? 0.5f : 0f;
        if (mode == Mode.Play || mode == Mode.Tutorial) {
            float orthoSize = (stageSize.y > 14) ? 11f : 8f;
            Vector3 position = (stageSize.y > 14) ? new Vector3(17.5f, 10f, -10f) : new Vector3(13f, 7f, -10f);
            sequence.Join(Camera.main.DOOrthoSize(orthoSize, 0f));
            sequence.Join(Camera.main.transform.DOMove(position, 0f));
        } else if (mode == Mode.Try) {
            float orthoSize = (stageSize.y > 14) ? 11f : 8f;
            Vector3 position = (stageSize.y > 14) ? new Vector3(17.5f, 10f, -10f) : new Vector3(13f, 7f, -10f);
            sequence.Join(Camera.main.DOOrthoSize(orthoSize, duration));
            sequence.Join(Camera.main.transform.DOMove(position, duration));
        } else if (mode == Mode.Edit) {
            // DebugUtility.Log("CameraMove", mode, stageSize, immediately, duration);
            float orthoSize = (stageSize.y > 14) ? 13f : 10f;
            Vector3 position = (stageSize.y > 14) ? new Vector3(13f, 12f, -10f) : new Vector3(10f, 8f, -10f);
            sequence.Join(Camera.main.DOOrthoSize(orthoSize, duration));
            sequence.Join(Camera.main.transform.DOMove(position, duration));
            // DebugUtility.Log("camera move play");
        }
        sequence.SetEase(Ease.InOutSine).Play();
    }
    private void EditPanelMove(Mode mode, bool immediately = false) {
        Sequence sequence = DOTween.Sequence();
        float duration = (!immediately) ? 0.5f : 0f;
        if (mode == Mode.Play || mode == Mode.Tutorial) {
            sequence.Join(editPanelLeft.DOAnchorPosX(-1200f, 0f)).OnComplete(() => editPanelLeft.gameObject.SetActive(false));
            sequence.Join(editPanelUp.DOAnchorPosY(645f, 0f)).OnComplete(() => editPanelUp.gameObject.SetActive(false));
        } else if (mode == Mode.Try) {
            sequence.Join(editPanelLeft.DOAnchorPosX(-1200f, duration)).OnComplete(() => editPanelLeft.gameObject.SetActive(false));
            sequence.Join(editPanelUp.DOAnchorPosY(645f, duration)).OnComplete(() => editPanelUp.gameObject.SetActive(false));
        } else if (mode == Mode.Edit) {
            // DebugUtility.Log("EditPanelMove", mode);
            editPanelLeft.gameObject.SetActive(true);
            editPanelUp.gameObject.SetActive(true);
            sequence.Join(editPanelLeft.DOAnchorPosX(-775f, duration));
            sequence.Join(editPanelUp.DOAnchorPosY(465f, duration));
        }
        sequence.SetEase(Ease.OutSine).Play();
    }

    public void EditActionChange(EditAction action) {
        currentAction = action;
        if (action == EditAction.Erase) {
            foreach (TileSelectButton tileSelectButton in tileSelectButtons) {
                tileSelectButton.SetButtonUI(false);
            }
            foreach (ObjectSelectButton objectSelectButton in objectSelectButtons) {
                objectSelectButton.SetButtonUI(false);
            }
        }
    }

    public void EditStageSizeChange(bool setSmall) {
        stageSize = setSmall ? new Vector2Int(26, 14) : new Vector2Int(35, 20);
        StageGrid.Instance.StageSizeChange(setSmall);
        StageGrid.Instance.SetStageGridLine();
        CleanStageObjectList();
        foreach (IStageObject stageObject in stageObjects) {
            if (stageObject == null) continue;
            GameObject obj = stageObject.GameObject;
            Vector2Int position = Vector2Int.FloorToInt(obj.transform.position);
            if (position.x >= stageSize.x || position.y >= stageSize.y) {
                if (obj == playerObject) {
                    obj.transform.position = new Vector2Int(Mathf.Clamp(position.x, 0, stageSize.x - 1), Mathf.Clamp(position.y, 0, stageSize.y - 1)) + 0.5f * Vector2.one;
                } else {
                    Destroy(stageObject.GameObject);
                }
            }
        }
        CameraMove(currentMode);
    }

    public void SetItemPanel(Sprite itemSprite) {
        itemPanel.gameObject.SetActive(true);
        itemImage.sprite = itemSprite;
    }

    public void PlayerBroken() {
        if (currentMode == Mode.Try) Invoke(nameof(GameOver), 0.8f);
        else GameOver();
    }
    public void EnemyBroken() {
        if (currentMode == Mode.Tutorial) {
            TutorialManager.Instance.EnemyBroken();
        } else {
            enemyCount--;
            // DebugUtility.Log("EnemyBroken", enemyCount);
            if (enemyCount == 0) {
                if (currentMode == Mode.Try) Invoke(nameof(GameClear), 0.8f);
                else GameClear();
            }
        }
    }

    private void GameOver() {
        if (retryPanel.gameObject.activeSelf || clearPanel.gameObject.activeSelf) return;
        if (currentMode == Mode.Try) {
            ModeChange(Mode.Edit);
            StageData stageData = StageDataSaveLoad.Instance.StringToStageData(currentStageData);
            if (stageData != null) InitStageFromData(stageData);
        } else if (currentMode == Mode.Play) {
            CleanStageObjectList();
            foreach (IStageObject stageObject in stageObjects) {
                stageObject.StopMoveFromManager();
            }
            retryPanel.gameObject.SetActive(true);
        } else if (currentMode == Mode.Tutorial) {
            TutorialManager.Instance.PlayerBroken();
        }
    }

    private void GameClear() {
        if (retryPanel.gameObject.activeSelf || clearPanel.gameObject.activeSelf) return;
        if (currentMode == Mode.Try) {
            ModeChange(Mode.Edit);
            StageData stageData = StageDataSaveLoad.Instance.StringToStageData(currentStageData);
            if (stageData != null) InitStageFromData(stageData);
        } else if (currentMode == Mode.Play) {
            int beforeProgress = progressData.GetCurrentProgress();
            int progress = stageDataStrings.GetClearProgress(currentStageName);
            progressData.setProgress(progress);
            CleanStageObjectList();
            foreach (IStageObject stageObject in stageObjects) {
                stageObject.StopMoveFromManager();
            }
            if (stageDataStrings.GetNextStageName(currentStageName) != "") clearPanel.gameObject.SetActive(true);
            else retryPanel.gameObject.SetActive(true);
            // DebugUtility.Log(progress, progressData.GetCurrentProgress());
            if (beforeProgress == 1 && progress == 2) DisplayEditModeUnlockPanel();
        }
    }

    private void EditModeDisplayUnlockPanel() {
        unlockCount = 0;
        int editProgress = progressData.GetEditModeProgress();
        for (int i = editProgress; i <= progressData.GetCurrentProgress(); i++) {
            // DebugUtility.Log("i", i, progressData.GetCurrentProgress());
            currentEditUnlockProgress = i;
            progressData.IncreaseEditModeProgress();
            if (DisplayUnlockPanel(currentEditUnlockProgress)) break;
            unlockPanel.SetActive(false);
        }
    }
    private void DisplayEditModeUnlockPanel() {
        unlockPanel.SetActive(true);
        unlockText.text = "ステージ1をクリアしたことで\n「つくる」が解放されました\nタイトルから選べます";
        unlockImage.gameObject.SetActive(false);
        unlockHead.gameObject.SetActive(false);
        unlockCount = -1;
    }
    private bool DisplayUnlockPanel(int progress) {
        unlockPanel.SetActive(true);
        ProgressData.UnlockData unlockData = progressData.GetUnlockData(progress);
        // DebugUtility.Log(progress, unlockData == null);
        if (unlockData == null) return false;

        unlockText.text = unlockData.unlockText[unlockCount];

        Sprite sprite = (unlockData.unlockImage.Length > unlockCount) ? unlockData.unlockImage[unlockCount] : null;
        if (sprite != null) {
            unlockImage.gameObject.SetActive(true);
            unlockImage.sprite = sprite;
        } else unlockImage.gameObject.SetActive(false);

        Sprite head = (unlockData.unlockHead.Length > unlockCount) ? unlockData.unlockHead[unlockCount] : null;
        if (head != null) {
            unlockHead.gameObject.SetActive(true);
            unlockHead.sprite = head;
        } else unlockHead.gameObject.SetActive(false);

        unlockCount++;
        return true;
    }
    public void UnlockPanelOKButton() {
        SoundManager.Instance.Play(buttonSelectClip);
        if (unlockCount == -1) {
            unlockPanel.SetActive(false);
        } else if (unlockCount < progressData.GetUnlockData(currentEditUnlockProgress).unlockText.Length) {
            DisplayUnlockPanel(currentEditUnlockProgress);
        } else {
            unlockPanel.SetActive(false);
            EditModeDisplayUnlockPanel();
        }
    }

    public void OnDrag(InputAction.CallbackContext context) {
        if (unlockPanel.activeSelf) return;
        if (((InputSystemUIInputModule)EventSystem.current.currentInputModule).GetLastRaycastResult(Pointer.current.deviceId).isValid) return; //ボタンの上ならreturn
        dragInput = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
        //DebugUtility.Log("drag: " + dragInput, context.phase, beforeSelected);
        if (context.started) { //押し始め
            buttonDown = false;
            //DebugUtility.Log("drug start");
            if (currentAction == EditAction.None || currentAction == EditAction.Move || currentAction == EditAction.Paint) {
                if (currentSelectIsTile) {
                    beforeSelectedObject = null;
                    beforeSelectedTile = StageGrid.Instance.selectedTile.selectTile;
                } else {
                    beforeSelectedObject = currentSelectedObject;
                    beforeSelectedTile = null;
                }
                TileBase tileBase = null;
                if (0 < dragInput.x && dragInput.x < stageSize.x && 0 < dragInput.y && dragInput.y < stageSize.y) tileBase = StageGrid.Instance.GetTileBase(Vector2Int.FloorToInt(dragInput));
                if (tileBase != null) {
                    currentSelectIsTile = true;
                    currentAction = EditAction.Move;
                    StageGrid.Instance.selectedTile.Select(tileBase);
                    StageGrid.Instance.selectedTile.MoveSelectTile(Vector2Int.FloorToInt(dragInput));
                    StageGrid.Instance.RemoveTile(Vector2Int.FloorToInt(dragInput));
                } else {
                    Collider2D[] hitColliders = Physics2D.OverlapPointAll(dragInput);
                    bool selectInstantiatedObject = false;
                    foreach (Collider2D collider in hitColliders) {
                        IStageObject stageObject = collider.gameObject.GetComponent<IStageObject>();
                        if (stageObject != null) {
                            currentSelectedObject = stageObject;
                            selectInstantiatedObject = true;
                            break;
                        }
                    }
                    //DebugUtility.Log("select tank", selectInstantiatedTank, dragInput);
                    if (selectInstantiatedObject) {
                        currentSelectIsTile = false;
                        currentAction = EditAction.Move;
                        currentSelectedObject.EditMove(true);
                        StageGrid.Instance.TryCalculateNearBlank();
                    } else if (!currentSelectIsTile && currentSelectedObject != null) {
                        Vector2 limitedPoint = new Vector2(Mathf.Clamp(dragInput.x, 0, stageSize.x - 1), Mathf.Clamp(dragInput.y, 0, stageSize.y - 1));
                        Vector2Int gridPoint = Vector2Int.FloorToInt(limitedPoint);
                        IStageObject instantiated = Instantiate(currentSelectedObject.GameObject, gridPoint + 0.5f * Vector2.one, Quaternion.identity).GetComponent<IStageObject>();
                        instantiated.GameObject.transform.parent = stageObjectsParent;
                        currentAction = EditAction.Move;
                        currentSelectedObject = instantiated;
                        currentSelectedObject.EditMove(true);
                        // DebugUtility.Log(currentSelectedObject.GameObject.GetComponent<Collider2D>().enabled, "started");
                        StageGrid.Instance.TryCalculateNearBlank();
                    } else if (StageGrid.Instance.selectedTile.selectTile != null) {
                        currentAction = EditAction.Paint;
                        dragAddTilePositions = new List<Vector2Int>();
                    }
                }
            }
        } else if (context.performed && !buttonDown) { //押している間
            isDragging = true;
            if (currentAction == EditAction.Move) {
                Vector2 unlimitedPoint = dragInput;
                Vector2 limitedPoint = new Vector2(Mathf.Clamp(unlimitedPoint.x, 0, stageSize.x - 1), Mathf.Clamp(unlimitedPoint.y, 0, stageSize.y - 1));
                Vector2Int gridPoint = Vector2Int.FloorToInt(limitedPoint);
                if (!currentSelectIsTile) {
                    // DebugUtility.Log(currentSelectedObject.GameObject.GetComponent<Collider2D>().enabled);
                    currentSelectedObject.GameObject.transform.position = gridPoint + 0.5f * Vector2.one;
                } else {
                    StageGrid.Instance.selectedTile.MoveSelectTile(gridPoint);
                }
            } else if (currentAction == EditAction.Paint) {
                if (!currentSelectIsTile) return;
                Vector2 unlimitedPoint = dragInput;
                Vector2 limitedPoint = new Vector2(Mathf.Clamp(unlimitedPoint.x, 0, stageSize.x - 1), Mathf.Clamp(unlimitedPoint.y, 0, stageSize.y - 1));
                Vector2Int gridPoint = Vector2Int.FloorToInt(limitedPoint);
                if (StageGrid.Instance.selectedTile.PaintSelectTile(gridPoint)) {
                    SoundManager.Instance.Play(setObjectClip);
                    dragAddTilePositions.Add(gridPoint);
                }
            } else if (currentAction == EditAction.Erase) {
                    if (0 < dragInput.x && dragInput.x < stageSize.x && 0 < dragInput.y && dragInput.y < stageSize.y && StageGrid.Instance.GetTileBase(Vector2Int.FloorToInt(dragInput)) != null) {
                        SoundManager.Instance.Play(eraseObjectClip);
                        StageGrid.Instance.RemoveTile(Vector2Int.FloorToInt(dragInput));
                    }
                    Collider2D[] hitColliders = Physics2D.OverlapPointAll(dragInput);
                    foreach (Collider2D collider in hitColliders) {
                        IStageObject stageObject = collider.gameObject.GetComponent<IStageObject>();
                        if (stageObject != null && stageObject is not Player) {
                            SoundManager.Instance.Play(eraseObjectClip);
                            Destroy(stageObject.GameObject);
                        }
                    }
                }
        } else if (context.canceled) { //離した時
            isDragging = false;
            // DebugUtility.Log(buttonDown);
            if (!buttonDown) {
                if (currentAction == EditAction.Move) {
                    SoundManager.Instance.Play(setObjectClip);
                    if (!currentSelectIsTile) {
                        Vector2Int gridPoint = Vector2Int.FloorToInt(currentSelectedObject.GameObject.transform.position);
                        currentSelectedObject.EditMove(false);
                        if (StageGrid.Instance.GetTile(gridPoint) != "null") {
                            Vector2Int nearBlank = StageGrid.Instance.GetNearBlank(gridPoint);
                            // DebugUtility.Log(gridPoint, nearBlank);
                            if (nearBlank.x >= 0) currentSelectedObject.GameObject.transform.position = nearBlank + 0.5f * Vector2.one;
                        }
                        // SoundManager.Instance.Play(setObject);
                    } else {
                        Vector2Int setPosition = (Vector2Int)StageGrid.Instance.selectedTile.currentPosition;
                        StageGrid.Instance.SetTile(setPosition, StageGrid.Instance.selectedTile.selectTile);
                        dragAddTilePositions = new List<Vector2Int> { setPosition };
                        StageGrid.Instance.CheckTankOverlap(dragAddTilePositions);
                        StageGrid.Instance.selectedTile.CleanTilemap();
                        // SoundManager.Instance.Play(setObject);
                    }
                    // DebugUtility.Log(beforeSelectedObject, beforeSelectedTile);
                    if (beforeSelectedObject != null) {
                        currentSelectedObject = beforeSelectedObject;
                        currentSelectIsTile = false;
                        currentAction = EditAction.Move;
                    } else if (beforeSelectedTile != null) {
                        StageGrid.Instance.selectedTile.Select(beforeSelectedTile);
                        currentSelectIsTile = true;
                        currentAction = EditAction.Paint;
                    } else {
                        currentSelectedObject = null;
                        StageGrid.Instance.selectedTile.Select(null);
                        currentAction = EditAction.None;
                    }
                } else if (currentAction == EditAction.Paint) {
                    if (!currentSelectIsTile) return;
                    foreach (Vector2Int paintedPoint in dragAddTilePositions) {
                        StageGrid.Instance.SetTile(paintedPoint, StageGrid.Instance.selectedTile.selectTile);
                    }
                    StageGrid.Instance.CheckTankOverlap(dragAddTilePositions);
                    StageGrid.Instance.selectedTile.CleanTilemap();
                }
            }
            buttonDown = false;
        }
    }
    // public void OnSelect(InputAction.CallbackContext context) {}
    // public void OnMouseMove(InputAction.CallbackContext context) {}
    // public void OnMenu(InputAction.CallbackContext context) {
    //     if (!context.performed) return;
    //     Debug.Log("menu");
    // }
    public void SelectByButton(ObjectSelectButton selectButton) {
        if (isDragging) return;
        foreach (TileSelectButton tileSelectButton in tileSelectButtons) {
            tileSelectButton.SetButtonUI(false);
        }
        foreach (ObjectSelectButton objectSelectButton in objectSelectButtons) {
            if (objectSelectButton != selectButton) objectSelectButton.SetButtonUI(false);
        }
        eraserButton.SetButtonUI(false);

        currentAction = EditAction.Move;
        currentSelectedObject = selectButton.targetObject;
        currentSelectIsTile = false;
        buttonDown = true;
        // DebugUtility.Log(currentSelectedObject.GameObject.name);
    }
    public void SelectByButton(TileSelectButton selectButton) {
        if (isDragging) return;
        foreach (TileSelectButton tileSelectButton in tileSelectButtons) {
            if (tileSelectButton != selectButton) tileSelectButton.SetButtonUI(false);
        }
        foreach (ObjectSelectButton objectSelectButton in objectSelectButtons) {
            objectSelectButton.SetButtonUI(false);
        }
        eraserButton.SetButtonUI(false);

        currentAction = EditAction.Paint;
        StageGrid.Instance.selectedTile.Select(selectButton.targetTile);
        currentSelectIsTile = true;
        buttonDown = true;
    }

    private StageData GetCurrentStageData() {
        // DebugUtility.Log("get current stage data");
        int[,] gridData = StageGrid.Instance.GetAllTileData();
        List<(int, Vector2Int)> idAndPositions = new List<(int, Vector2Int)>();
        CleanStageObjectList();
        foreach (IStageObject obj in stageObjects) {
            if (obj == null || obj.GameObject == null) {
                continue;
            }
            int id = stageObjectIdData.GetStageObjectId(obj);
            if (id == -1) continue;
            // DebugUtility.Log(obj.GameObject.name, Vector2Int.FloorToInt(obj.GameObject.transform.position), id);
            idAndPositions.Add((id, Vector2Int.FloorToInt(obj.GameObject.transform.position)));
        }
        return new StageData(gridData, idAndPositions);
    }
    public void OnTryButtonUsed() {
        SoundManager.Instance.Play(buttonSelectClip);
        ModeChange(Mode.Try);
    }
    public void LoadNextStage() {
        SoundManager.Instance.Play(buttonSelectClip);
        string nextStageName = stageDataStrings.GetNextStageName(currentStageName);
        LoadStage(currentMode, nextStageName);
    }
    public void RetryGamePlay() {
        // DebugUtility.Log("RetryGamePlay", currentStageData);
        SoundManager.Instance.Play(buttonSelectClip);
        StageData stageData = StageDataSaveLoad.Instance.StringToStageData(currentStageData);
        InitStageFromData(stageData);
        ModeChange(Mode.Play);
    }
    public void LoadTitleScene() {
        Invoke(nameof(LoadTitle), buttonSelectClip.length);
        SoundManager.Instance.Play(buttonSelectClip);
    }
    private void LoadTitle() {
        SceneManager.LoadScene("TitleScene");
    }

    public void OnDebug(InputAction.CallbackContext context) {
#if UNITY_EDITOR
        if (!context.performed) return;
        DebugUtility.Log("debug button");

        // string stageDataText = "QE7I18Q38O4G88884G88884G888848B8884888G84888G84888G8DG84G88G84G88G84G88884GB8884G88884G888848888848888848Q688w0BqH10";
        // StageData stageData = new StageData(StageGrid.Instance.GetAllTileData(), new List<(int, Vector2Int)>());
        // string stageDataText = StageDataSaveLoad.Instance.StageDataToString(stageData);
        // StageData stageData = StageDataSaveLoad.Instance.StringToStageData(currentStageData);
        // if (stageData != null) InitStageFromData(stageData);

        // DebugUtility.Log(currentSelected, GetStageObjectId(currentSelected));

        // GameObject gameObject1 = stageObjectIdData.GetStageObjectPrefab(0);
        // GameObject gameObject2 = stageObjectIdData.GetStageObjectPrefab(0);
        // GameObject instance = Instantiate(gameObject1);
        // instance.GetComponent<StageObject>().instantiated = true;
        // DebugUtility.Log(gameObject1.GetInstanceID(), gameObject2.GetInstanceID(), instance.GetInstanceID(), gameObject1.GetComponent<StageObject>().instantiated);
        // DebugUtility.Log("test", test);
        DebugUtility.Log(StageDataSaveLoad.Instance.StageDataToString(GetCurrentStageData()));
#endif
    }
}
