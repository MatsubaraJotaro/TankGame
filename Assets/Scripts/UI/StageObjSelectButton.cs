using UnityEngine;
using UnityEngine.Tilemaps;

public class StageObjSelectButton : MonoBehaviour {
    [SerializeField]
    private GameObject targetObject;
    public IStageObject targetObjectInterface;
    public TileBase targetTile;

    private bool isSelected;

    public void OnUsed(){
        if(isSelected) return;
        SetSelect(true);
        // if (targetObject != null) {
        //     if (targetObjectInterface == null) targetObjectInterface = targetObject.GetComponent<IStageObject>();
        //     GameManager.Instance.SelectByButton(targetObjectInterface); // todo
        // } else if (targetTile != null) GameManager.Instance.SelectByButton(targetTile);
    }

    public void SetSelect(bool isSelected) {
        this.isSelected = isSelected;
        transform.localScale = isSelected ? new Vector3(1.1f, 1.1f, 1f) : new Vector3(0.9f, 0.9f, 1f);
    }
}
