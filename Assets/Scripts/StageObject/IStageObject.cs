using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStageObject {
    bool Instantiated { get; set; }
    GameObject GameObject { get; }

    //void Start();
    void EditModeStart();
    void PlayModeStart();

    //void Update();
    void EditModeUpdate();
    void PlayModeUpdate();

    void EditMove(bool start);

    void ModeChange(GameManager.Mode mode);

    void StopMoveFromManager();

    void Destroy();

    // void OnDestroy();
}
