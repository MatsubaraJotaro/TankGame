using UnityEngine;
using UnityEngine.Tilemaps;

public class SelectedTile : MonoBehaviour {
    private Tilemap tilemap;

    public TileBase selectTile;

    public Vector3Int currentPosition;

    private bool instantiated;
    public bool Instantiated {
        get => instantiated;
        set => instantiated = value;
    }

    public GameObject GameObject {
        get => this.gameObject;
    }

    void Start() {
        instantiated = true;
        //GameManager.Instance.AddStageObject(this); //todo
        GameManager.Mode mode = GameManager.Instance.currentMode;
        if (mode == GameManager.Mode.Edit) {
            EditModeStart();
        } else if (mode == GameManager.Mode.Play) {
            PlayModeStart();
        }
    }
    public void EditModeStart() {
        tilemap = GetComponent<Tilemap>();
        this.gameObject.SetActive(true);
    }
    public void PlayModeStart() {
        this.gameObject.SetActive(false);
    }

    // void Update() {
    //     GameManager.Mode mode = GameManager.Instance.currentMode;
    //     if (mode == GameManager.Mode.Edit) {
    //         EditModeUpdate();
    //     } else if (mode == GameManager.Mode.Play) {
    //         PlayModeUpdate();
    //     }
    // }
    // public void EditModeUpdate() {

    // }
    // public void PlayModeUpdate() {

    // }

    public void ModeChange(GameManager.Mode mode) {
        if (mode == GameManager.Mode.Edit) EditModeStart();
        else if (mode == GameManager.Mode.Play) PlayModeStart();
    }

    public void Select(TileBase tile) {
        this.selectTile = tile;
    }

    public void MoveSelectTile(Vector2Int position) {
        if (selectTile == null) return;
        if (position == (Vector2Int)currentPosition) return;
        tilemap.SetTile(currentPosition, null);
        tilemap.SetTile((Vector3Int)position, selectTile);
        currentPosition = (Vector3Int)position;
    }

    public bool PaintSelectTile(Vector2Int position) { // 返り値は新しいタイルを追加したか否か
        if (selectTile == null) return false;
        //DebugUtility.Log("paint tile");
        if (tilemap.GetTile((Vector3Int)position) != null) return false;
        tilemap.SetTile((Vector3Int)position, selectTile);
        return true;
    }

    public void CleanTilemap() {
        tilemap.ClearAllTiles();
        currentPosition = -1 * Vector3Int.one;
        // DebugUtility.Log("clean all");
    }
}
