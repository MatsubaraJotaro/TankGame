using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class StageDataSaveLoad : Singleton<StageDataSaveLoad>
{
    protected override void OnAwake() {}

    // 1-0a-zA-z_.の64種類の文字で表す
    // stageのサイズを(x,y)とした時、x < 64, y < 64 と仮定する
    // 最初の二文字はstageのサイズのxとy(それぞれ6bit)
    // タイルの種類は3種類以下とする(空を含めて4種類)
    // この時あるタイルt(0~3)がn(1~4096)個連続しているという情報はtを表すのに2bit,nを表すのに12bitで合計14bitに収まる
    // タイルに関しては64個以上連続することはそこまで多くないと思われるので64個以上連続しているかどうかを表す1bitを一番最初につけて63個以下の時は6bitにする
    // プレイヤー、敵、アイテムの種類も合計で15種類以下とすると座標情報(0~4095)を含めて同じ様な感じで合計16bitに収まる
    public string StageDataToString(StageData stageData) {
        int[,] gridData = stageData.gridData;
        List<(int, Vector2Int)> stageObjects = stageData.stageObjects;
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
                        // DebugUtility.Log("save", currentTile, continueNum);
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
        foreach((int, Vector2Int) stageObject in stageObjects) {
            // int id = GameManager.Instance.GetStageObjectId(stageObject);
            int id = stageObject.Item1;
            if (id != -1) {
                // int pos = Mathf.FloorToInt(stageObject.transform.position.x) * stageSize.y + Mathf.FloorToInt(stageObject.transform.position.y);
                int pos = stageObject.Item2.x * stageSize.y + stageObject.Item2.y;
                data.AddRange(EncodeInt(id, 4));
                data.AddRange(EncodeInt(pos, 12));
                // DebugUtility.Log("save", id, pos);
            }
        }
        return BitToString(data);
    }
    // 読み取りのエラーが出たらnullを返す
    public StageData StringToStageData(string textData) {
        if (textData == null || textData.Length < 2) return null;
        Vector2Int size = new Vector2Int(DecodeCharToInt(textData[0]), DecodeCharToInt(textData[1]));
        // DebugUtility.Log("size", size.x, size.y);
        if (size.x <= 0 || size.y <= 0) return null;
        // DebugUtility.Log(textData);
        textData = textData.Substring(2);
        // DebugUtility.Log(textData);
        List<bool> bits = StringToBit(textData);
        List<int> gridList = new List<int>();
        int index = 0;
        int gridNum = 0;
        while (index + 9 < bits.Count) {
            int continueBitLength = bits[index] ? 12 : 6;
            if (bits[index] && (index + 12 >= bits.Count)) return null;
            int tileId = DecodeInt(bits, index + 1, 2);
            // if (bits[index + 1]) tileId += 2;
            // if (bits[index + 2]) tileId += 1;
            int continueNum = DecodeInt(bits, index + 3, continueBitLength);
            // for (int i = 0; i < continueBitLength; i++) {
            //     if (bits[index + 3 + i]) continueNum += (1 << (continueBitLength - i - 1));
            // }
            // DebugUtility.Log(tileId, continueNum, bits[index], bits[index + 1], bits[index + 2], bits[index + 3], bits[index + 4], bits[index + 5], bits[index + 6], bits[index + 7], bits[index + 8]);
            for (int i = 0; i < continueNum; i++) {
                gridList.Add(tileId);
            }
            gridNum += continueNum;
            index += 3 + continueBitLength;
            if (gridNum >= size.x * size.y) break;
        }
        if (gridList.Count != size.x * size.y) {
            Debug.LogWarning("stage size is not match: grid count = " + gridList.Count + ", size = (" + size.x + ", " + size.y + ")");
            return null;
        }
        List<(int, Vector2Int)> stageObjects= new List<(int, Vector2Int)>();
        while (index + 15 < bits.Count) {
            int stageObjectId = DecodeInt(bits, index, 4);
            int pos = DecodeInt(bits, index + 4, 12);
            Vector2Int stageObjectPos = new Vector2Int(pos / size.y, pos % size.y);
            if (stageObjectPos.x < 0 || size.x <= stageObjectPos.x || stageObjectPos.y < 0 || size.y <= stageObjectPos.y) return null;
            stageObjects.Add((stageObjectId, stageObjectPos));
            // DebugUtility.Log("load", stageObjectId, pos);
            index += 16;
        }
        int[,] gridData = new int[size.x, size.y];
        for (int x = 0; x < size.x; x++) {
            for (int y = 0; y < size.y; y++) {
                gridData[x, y] = gridList[x * size.y + y];
            }
        }
        return new StageData(gridData, stageObjects);
    }

    // inputの下位bitをboolのListにする
    private List<bool> EncodeInt(int input, int bit) {
        List<bool> encoded = new List<bool>();
        for (int i = 0; i < bit; i++) {
            encoded.Add(((input >> (bit - i - 1)) & 1) == 1);
        }
        return encoded;
    }
    // bitsのstart番目からlength bitを2進数としてintに変換する
    private int DecodeInt(List<bool> bits, int start, int length) {
        int decoded = 0;
        for (int i = 0; i < length; i++) {
            // DebugUtility.Log("decode", i, 1 << (length - i - 1), decoded);
            if (bits[start + i]) decoded += (1 << (length - i - 1));
        }
        return decoded;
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
    private List<bool> StringToBit(string str) {
        List<bool> bits = new List<bool>();
        for (int i = 0; i < str.Length; i++) {
            int decoded = DecodeCharToInt(str[i]);
            for (int j = 0; j < 6; j++) {
                bits.Add(((decoded >> (6 - j - 1)) & 1) == 1);
            }
        }
        return bits;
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
    private int DecodeCharToInt(char c){
        if (48 <= (int)c && c < 58) return (int)c - 48;
        else if (65 <= (int)c && c < 91) return (int)c - 55;
        else if (97 <= (int)c && c < 123) return (int)c - 61;
        else if (c == '_') return 62;
        else if (c == '.') return 63;
        else return -1;
    }
    public void DecodeEncodeTest() {
        for (int i = 0; i < 64; i++){
            if (DecodeCharToInt(EncodeIntUnder64(i)) != i) Debug.LogWarning("test " + i);
        }
    }
    public void StringBitTest(string s) {
        if (BitToString(StringToBit(s)) != s) {
            List<bool> bits = StringToBit(s);
            Debug.LogWarning("not equal before:" + s + ", after:" + BitToString(StringToBit(s)));
            DebugUtility.Log(bits[0], bits[1], bits[2], bits[3], bits[4], bits[5]);
        }
    }
}

public class StageData {
    public int[,] gridData;
    public List<(int, Vector2Int)> stageObjects;

    public StageData(int[,] gridData, List<(int, Vector2Int)> stageObjects) {
        this.gridData = gridData;
        this.stageObjects = stageObjects;
    }
}
