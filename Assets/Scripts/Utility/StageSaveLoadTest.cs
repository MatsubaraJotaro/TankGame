using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class StageSaveLoadTest : MonoBehaviour {
    [System.Serializable]
    private class JsonData{
        public string stageCSV;
        public Vector2 playerPosition;
    }

    private void Start() {
        // Save();
    }

    private void Save() {
        // string dataPath = "Assets/StageData/test";
        string compressionPath = "Assets/StageData/test_compression";

        // JsonData jsonData = new JsonData();
        // jsonData.playerPosition = new Vector2(13, 7);
        // jsonData.stageCSV = StageToCSV(StageGrid.Instance.GetAllTileData());
        // string json = JsonUtility.ToJson(jsonData);
        // File.WriteAllText(dataPath + ".json", json);

        string compressionData = StageToCompressionData(StageGrid.Instance.GetAllTileData(), GameManager.Instance.stageObjects);
        File.WriteAllText(compressionPath + ".txt", compressionData);
    }

    // public void SaveStage(StageData stageData, string path, string fileName) {
    //     string compressionPath = path + "/" + fileName;
    //     string compressionData = StageToCompressionData(stageData.gridData, stageData.stageObjects);
    //     File.WriteAllText(compressionPath + ".txt", compressionData);
    // }

    public string LoadStage() {
        string compressionPath = "Assets/StageData/test_compression.txt";
        string data = File.ReadAllText(compressionPath);
        return data;
    }

    // private string StageToCSV(int[,] stageData) {
    //     string csvData = "";
    //     for (int x = 0; x < stageData.GetLength(0); x++){
    //         for (int y = 0; y < stageData.GetLength(1); y++){
    //             csvData += stageData[x,y].ToString() + ',';
    //         }
    //         csvData = csvData.TrimEnd(',') + "\n";
    //     }
    //     return csvData;
    // }

    // 1-0a-zA-z_.の64種類の文字で表す
    // stageのサイズを(x,y)とした時、x < 64, y < 64 と仮定する
    // 最初の二文字はstageのサイズのxとy(それぞれ6bit)
    // タイルの種類は3種類以下とする(空を含めて4種類)
    // この時あるタイルt(0~3)がn(1~4096)個連続しているという情報はtを表すのに2bit,nを表すのに12bitで合計14bitに収まる
    // タイルに関しては64個以上連続することはそこまで多くないと思われるので64個以上連続しているかどうかを表す1bitを一番最初につけて63個以下の時は6bitにする
    // プレイヤー、敵、アイテムの種類も合計で15種類以下とすると座標情報(0~4095)を含めて同じ様な感じで合計16bitに収まる
    private string StageToCompressionData(int[,] gridData, List<IStageObject> stageObjects) {
        List<bool> data = new List<bool>();
        Vector2Int stageSize = new Vector2Int(gridData.GetLength(0), gridData.GetLength(1));
        if (stageSize.x >= 64 || stageSize.y >= 64) {
            Debug.LogWarning("stage size is too large (" + stageSize.x + ", " + stageSize.y + ")");
            return "";
        }
        data.AddRange(EncodeInt(stageSize.x, 6));
        data.AddRange(EncodeInt(stageSize.y, 6));
        int currentTile = -1;
        int continueNum = 0;
        for (int x = 0; x < stageSize.x; x++) {
            for (int y = 0; y < stageSize.y; y++) {
                if(currentTile != gridData[x,y]) {
                    if (continueNum > 0) {
                        data.Add(continueNum >= 64);
                        data.AddRange(EncodeInt(currentTile, 2));
                        if (continueNum >= 64) data.AddRange(EncodeInt(continueNum, 12));
                        else data.AddRange(EncodeInt(continueNum, 6));
                    }
                    currentTile = gridData[x,y];
                    continueNum = 1;
                } else {
                    continueNum++;
                }
            }
        }
        data.Add(continueNum >= 64);
        data.AddRange(EncodeInt(currentTile, 2));
        if (continueNum >= 64) data.AddRange(EncodeInt(continueNum, 12));
        else data.AddRange(EncodeInt(continueNum, 6));
        foreach(IStageObject stageObject in stageObjects) {
            // int id = GameManager.Instance.GetStageObjectId(stageObject);
            int id = -1;
            if (id != -1) {
                int pos = Mathf.FloorToInt(stageObject.GameObject.transform.position.x) * stageSize.y + Mathf.FloorToInt(stageObject.GameObject.transform.position.y);
                data.AddRange(EncodeInt(id, 4));
                data.AddRange(EncodeInt(pos, 12));
            }
        }
        return BitToString(data);
    }
    // inputの下位bitをboolのListにする
    private List<bool> EncodeInt(int input, int bit) {
        List<bool> encoded = new List<bool>();
        for (int i = 0; i < bit; i++) {
            encoded.Add(((input >> (bit - i - 1)) & 1) == 1);
        }
        return encoded;
    }
    private string BitToString(List<bool> data) {
        int addNum = (6 - (data.Count % 6)) % 6;
        for (int i = 0; i < addNum; i++) {
            data.Add(false);
        }
        string decodedString = "";
        for (int j = 0; j < data.Count; j += 6) {
            int i = 0;
            if (data[j]) i += 32;
            if (data[j + 1]) i += 16;
            if (data[j + 2]) i += 8;
            if (data[j + 3]) i += 4;
            if (data[j + 4]) i += 2;
            if (data[j + 5]) i += 1;
            decodedString += EncodeIntUnder64(i);
        }
        return decodedString;
    }
    private char EncodeIntUnder64(int i) {
        if (i < 10) return (char)(i + 48);
        else if (i < 36) return (char)(i + 55);
        else if (i < 62) return (char)(i + 61);
        else if (i == 62) return '_';
        else if (i == 63) return '.';
        Debug.LogWarning("argument error: i = " + i);
        return (char)0;
    }
}
