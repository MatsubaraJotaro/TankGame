using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class StageGrid : Singleton<StageGrid> {

    private Dictionary<string, Tilemap> tilemaps = new Dictionary<string, Tilemap>();
    // private Vector2Int stageSize;
    private Vector2Int[,] nearBlank;
    private bool nearBlankCalculated;

    public int[,] stageGridForASterSearch { get;  private set; }
    public int[,] bombCheck { get; private set; }

    [HideInInspector]
    public SelectedTile selectedTile;

    [SerializeField]
    private TileBase wallTile;
    [SerializeField]
    private TileBase fragileWallTile;
    [SerializeField]
    private TileBase holeTile;

    [SerializeField]
    private LineRenderer gridRenderer;

    protected override void OnAwake() {
        for (int i = 0; i < transform.childCount; i++) {
            GameObject child = transform.GetChild(i).gameObject;
            Tilemap tilemap = transform.GetChild(i).gameObject.GetComponent<Tilemap>();
            if (tilemap != null && child.tag != "Untagged") tilemaps.Add(child.tag, tilemap);
        }
        selectedTile = GetComponentInChildren<SelectedTile>();
        gridRenderer = GetComponent<LineRenderer>();
    }
    public void StageSizeChange(bool setSmall) {
        // DebugUtility.Log(stageSize, newSize);
        Vector2Int beforeSize = !setSmall ? new Vector2Int(26, 14) : new Vector2Int(35, 20);
        Vector2Int newSize = setSmall ? new Vector2Int(26, 14) : new Vector2Int(35, 20);

        for (int x = 0; x < beforeSize.x; x++) {
            for (int y = 0; y < beforeSize.y; y++) {
                if (x >= newSize.x || y >= newSize.y) RemoveTile(new Vector2Int(x, y), false);
            }
        }

        for (int x = -1; x <= beforeSize.x; x++) {
            RemoveTile(new Vector2Int(x, -1), false);
            RemoveTile(new Vector2Int(x, beforeSize.y), false);
        }
        for (int y = -1; y <= beforeSize.y; y++) {
            RemoveTile(new Vector2Int(-1, y), false);
            RemoveTile(new Vector2Int(beforeSize.x, y), false);
        }
        for (int x = -1; x < newSize.x + 1; x++) {
            SetTile(new Vector2Int(x, -1), wallTile);
            SetTile(new Vector2Int(x, newSize.y), wallTile);
        }
        for (int y = 0; y < newSize.y; y++) {
            SetTile(new Vector2Int(-1, y), wallTile);
            SetTile(new Vector2Int(newSize.x, y), wallTile);
        }
    }
    public void SetStageGridLine() {
        // DebugUtility.Log("SetStageGridLine");
        Vector2Int stageSize = GameManager.Instance.stageSize;
        gridRenderer.enabled = true;
        int offset = 8;
        gridRenderer.positionCount = (stageSize.x + stageSize.y + 4 * offset + 2) * 2;
        Vector3[] linePositions = new Vector3[(stageSize.x + stageSize.y + 4 * offset + 2) * 2];
        int index = 0;
        for (int i = -offset; i <= stageSize.x + offset; i++) {
            if (i % 2 == 0) {
                linePositions[index] = new Vector3(i, -offset);
                linePositions[index + 1] = new Vector3(i, stageSize.y + offset);
            } else {
                linePositions[index] = new Vector3(i, stageSize.y + offset);
                linePositions[index + 1] = new Vector3(i, -offset);
            }
            index += 2;
        }
        for (int i = -offset; i <= stageSize.y + offset; i++) {
            if ((i + offset) % 2 == 0) {
                linePositions[index] = new Vector3(stageSize.x + offset, i);
                linePositions[index + 1] = new Vector3(-offset, i);
            } else {
                linePositions[index] = new Vector3(-offset, i);
                linePositions[index + 1] = new Vector3(stageSize.x + offset, i);
            }
            index += 2;
        }
        gridRenderer.SetPositions(linePositions);
    }
    public void DisappearStageGridLine() {
        gridRenderer.enabled = false;
    }

    public string GetTile(Vector2Int position) {
        TileBase tileBase = tilemaps["Wall"].GetTile((Vector3Int)position);
        if (tileBase == null) tileBase = tilemaps["Hole"].GetTile((Vector3Int)position);
        return (tileBase == null) ? "null" : tileBase.name;
    }
    public TileBase GetTileBase(Vector2Int position) {
        TileBase tileBase = tilemaps["Wall"].GetTile((Vector3Int)position);
        if (tileBase == null) tileBase = tilemaps["Hole"].GetTile((Vector3Int)position);
        return tileBase;
    }

    public void RemoveTile(Vector2Int position, bool initAStarSearch = true) {
        if (initAStarSearch) InitStageGridForAStarSearch();
        foreach (Tilemap tilemap in tilemaps.Values) {
            tilemap.SetTile((Vector3Int)position, null);
            // DebugUtility.Log("remove", tilemap.name);
        }
    }
    public void RemoveTile(Vector2Int position, string tag) {
        tilemaps[tag].SetTile((Vector3Int)position, null);
    }

    public void SetTile(Vector2Int position, TileBase tile) {
        nearBlankCalculated = false;
        if (tile == null) RemoveTile(position);
        else if (tile.name == "Hole") {
            tilemaps["Hole"].SetTile((Vector3Int)position, tile);
            tilemaps["Wall"].SetTile((Vector3Int)position, null);
        } else {
            tilemaps["Wall"].SetTile((Vector3Int)position, tile);
            tilemaps["Hole"].SetTile((Vector3Int)position, null);
        }
    }
    public void SetTile(Vector2Int position, string tag, TileBase tile) {
        nearBlankCalculated = false;
        tilemaps[tag].SetTile((Vector3Int)position, tile);
    }

    public int[,] GetAllTileData() {
        Vector2Int stageSize = GameManager.Instance.stageSize;
        int[,] allData = new int[stageSize.x, stageSize.y];
        for (int x = 0; x < allData.GetLength(0); x++) {
            for (int y = 0; y < allData.GetLength(1); y++) {
                int data = 0;
                switch (GetTile(new Vector2Int(x, y))) {
                    case "null":
                        data = 0;
                        break;
                    case "Wall":
                        data = 1;
                        break;
                    case "FragileWall":
                        data = 2;
                        break;
                    case "Hole":
                        data = 3;
                        break;
                }
                allData[x, y] = data;
            }
        }
        return allData;
    }

    public void InitAllTile(int[,] gridData){
        foreach (Tilemap tilemap in tilemaps.Values) {
            tilemap.ClearAllTiles();
        }
        Vector2Int stageSize = GameManager.Instance.stageSize;
        for (int x = 0; x < stageSize.x; x++) {
            for (int y = 0; y < stageSize.y; y++) {
                TileBase tile = null;
                if (gridData[x, y] == 1) tile = wallTile;
                else if (gridData[x, y] == 2) tile = fragileWallTile;
                else if (gridData[x, y] == 3) tile = holeTile;
                // DebugUtility.Log(x, y, gridData[x, y], tile);
                SetTile(new Vector2Int(x, y), tile);
            }
        }
        for (int x = -1; x < stageSize.x + 1; x++) {
            SetTile(new Vector2Int(x, -1), wallTile);
            SetTile(new Vector2Int(x, stageSize.y), wallTile);
        }
        for (int y = 0; y < stageSize.y; y++) {
            SetTile(new Vector2Int(-1, y), wallTile);
            SetTile(new Vector2Int(stageSize.x, y), wallTile);
        }
    }

    public void TryCalculateNearBlank() {
        // DebugUtility.Log("TryCalculateNearBlank", nearBlankCalculated);
        if (nearBlankCalculated) return;
        Vector2Int stageSize = GameManager.Instance.stageSize;
        nearBlank = new Vector2Int[stageSize.x, stageSize.y];
        for (int x = 0; x < nearBlank.GetLength(0); x++) {
            for (int y = 0; y < nearBlank.GetLength(1); y++) {
                nearBlank[x, y] = -Vector2Int.one;
            }
        }
        int calculated = 0;
        for (int i = 0; i < nearBlank.Length; i++) {
            Vector2Int[,] temp = new Vector2Int[nearBlank.GetLength(0), nearBlank.GetLength(1)];
            Array.Copy(nearBlank, temp, nearBlank.Length);
            for (int x = 0; x < nearBlank.GetLength(0); x++) {
                for (int y = 0; y < nearBlank.GetLength(1); y++) {
                    if (i == 0) {
                        string tile = GetTile(new Vector2Int(x, y));
                        if (tile == "null") {
                            nearBlank[x, y] = new Vector2Int(x, y);
                            calculated++;
                        }
                    } else {
                        if(nearBlank[x, y].x >= 0) continue;
                        if(x > 1 && nearBlank[x - 1, y].x >= 0) {
                            temp[x, y] = nearBlank[x - 1, y];
                            calculated++;
                        } else if(x < nearBlank.GetLength(0) - 1 && nearBlank[x + 1, y].x >= 0) {
                            temp[x, y] = nearBlank[x + 1, y];
                            calculated++;
                        } else if(y > 1 && nearBlank[x, y - 1].x >= 0) {
                            temp[x, y] = nearBlank[x, y - 1];
                            calculated++;
                        } else if(y < nearBlank.GetLength(1) - 1 && nearBlank[x, y + 1].x >= 0) {
                            temp[x, y] = nearBlank[x, y + 1];
                            calculated++;
                        }
                    }
                }
            }
            if (i != 0) Array.Copy(temp, nearBlank, nearBlank.Length);
            // DebugUtility.Log(i, calculated);
            if (calculated == 0){
                Debug.Log("unexecutable");
                break;
            }
        }
        nearBlankCalculated = true;
        return;
    }
    public Vector2Int GetNearBlank(Vector2Int position) {
        return nearBlank[position.x, position.y];
    }

    public void CheckTankOverlap(List<Vector2Int> positions) {
        // DebugUtility.Log("CheckTankOverlap");
        List<Transform> overlapTanks = new List<Transform>();
        foreach(Vector2Int position in positions) {
            Collider2D[] hitColliders = Physics2D.OverlapPointAll(position + 0.5f * Vector2.one);
            // DebugUtility.Log(hitColliders.Length, (position + 0.5f * Vector2.one).ToString());
            foreach(Collider2D collider in hitColliders) {
                Tank tank = collider.gameObject.GetComponent<Tank>();
                if(tank != null) overlapTanks.Add(tank.transform);
            }
        }
        if(overlapTanks.Count > 0) {
            TryCalculateNearBlank();
            foreach(Transform tank in overlapTanks) {
                // DebugUtility.Log(overlapTanks.Count, tank.transform.position, GetNearBlank(Vector2Int.FloorToInt(tank.transform.position)));
                tank.transform.position = GetNearBlank(Vector2Int.FloorToInt(tank.transform.position)) + 0.5f * Vector2.one;
            }
        }
    }

    public void InitStageGridForAStarSearch() {
        Vector2Int stageSize = GameManager.Instance.stageSize;
        stageGridForASterSearch = new int[stageSize.x, stageSize.y];
        bombCheck = new int[stageSize.x, stageSize.y];
        for (int x = 0; x < stageGridForASterSearch.GetLength(0); x++) {
            for (int y = 0; y < stageGridForASterSearch.GetLength(1); y++) {
                TileBase tileBase = GetTileBase(new Vector2Int(x, y));
                TileBase rightTileBase = GetTileBase(new Vector2Int(x + 1, y));
                TileBase leftTileBase = GetTileBase(new Vector2Int(x - 1, y));
                TileBase upTileBase = GetTileBase(new Vector2Int(x, y + 1));
                TileBase downTileBase = GetTileBase(new Vector2Int(x, y - 1));
                if (tileBase != null) stageGridForASterSearch[x, y] = 1;
                else if (leftTileBase != null && rightTileBase != null) stageGridForASterSearch[x, y] = 1;
                else if (upTileBase != null && downTileBase != null) stageGridForASterSearch[x, y] = 1;
            }
        }
    }

    public void BombSet(Vector2Int bombPosition) {
        Vector2Int stageSize = GameManager.Instance.stageSize;
        for (int x = -2; x < 3; x++) {
            for (int y = -2; y < 3; y++) {
                if (Mathf.Abs(x * y) >= 4) continue;
                if (bombPosition.x + x < 0 || stageSize.x <= bombPosition.x + x || bombPosition.y + y < 0 || stageSize.y <= bombPosition.y + y) continue;
                bombCheck[bombPosition.x + x, bombPosition.y + y] += 1;
            }
        }
    }
    public void BombRemove(Vector2Int bombPosition) {
        Vector2Int stageSize = GameManager.Instance.stageSize;
        for (int x = -2; x < 3; x++) {
            for (int y = -2; y < 3; y++) {
                if (Mathf.Abs(x * y) >= 4) continue;
                if (bombPosition.x + x < 0 || stageSize.x <= bombPosition.x + x || bombPosition.y + y < 0 || stageSize.y <= bombPosition.y + y) continue;
                bombCheck[bombPosition.x + x, bombPosition.y + y] -= 1;
            }
        }
    }

    //debug
    public void GetSize() {
        DebugUtility.Log("size: ", tilemaps["Wall"].size);
    }
}
