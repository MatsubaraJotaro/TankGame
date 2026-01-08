using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemThreeBullet : MonoBehaviour, IStageObject, IItem {
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D itemCollider2d;
    private BoxCollider2D boxCollider;
    private bool instantiated;
    public bool Instantiated {
        get => instantiated;
        set => instantiated = value;
    }
    public GameObject GameObject {
        get {
            // DebugUtility.Log(this);
            // DebugUtility.Log(this.gameObject);
            if (this == null) return null;
            else return this.gameObject;
        }
    }
    [SerializeField]
    private float shotAngle;

    private Tank owner;
    public Tank Owner {
        get { return owner; }
        set { owner = value; }
    }

    public Sprite ItemSprite {
        get { return spriteRenderer.sprite; }
    }

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        itemCollider2d = GetComponent<CircleCollider2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Start() {
        GameManager.Instance.AddStageObject(this);
    }

    public void EditModeStart() {
        Enable();
    }

    public void PlayModeStart() {
        boxCollider.enabled = false;
        Enable();
    }

    private void Update() {
        GameManager.Mode mode = GameManager.Instance.currentMode;
        if (mode == GameManager.Mode.Edit) {
            EditModeUpdate();
        } else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) {
            PlayModeUpdate();
        }
    }

    public void EditModeUpdate() {
        // if (stopEditorMove > 0) {
        //     // DebugUtility.Log(stopEditorMove, rigidbody2d.bodyType);
        //     stopEditorMove--;
        // } else {
        //     rigidbody2d.bodyType = RigidbodyType2D.Dynamic;
        // }
    }

    public void PlayModeUpdate() { }

    public void ModeChange(GameManager.Mode mode) {
        if (mode == GameManager.Mode.Edit) EditModeStart();
        else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) PlayModeStart();
    }

    public void EditMove(bool isMoved) {
        if (isMoved) {
            // duringEditMove = true;
            transform.localScale = 0.7f * Vector2.one;
            spriteRenderer.sortingOrder = 30;
            boxCollider.enabled = false;
            // DebugUtility.Log(isMoved, rigidbody2d.bodyType, name, collider2d.enabled);
        } else {
            // DebugUtility.Log("EditMove false");
            // duringEditMove = false;
            transform.localScale = 0.9f * Vector2.one;
            spriteRenderer.sortingOrder = 5;
            boxCollider.enabled = true;
            // rigidbody2d.bodyType = RigidbodyType2D.Kinematic;
            // stopEditorMove = 30;
        }
    }

    protected virtual void Enable() {
        spriteRenderer.enabled = true;
        itemCollider2d.enabled = true;
        // isBroken = false;
    }
    protected virtual void Disable() {
        spriteRenderer.enabled = false;
        itemCollider2d.enabled = false;
        // isBroken = true;
    }

    public void StopMoveFromManager() { }

    public void Destroy() {
        Destroy(this.gameObject);
    }

    public void OnTriggerEnter2D(Collider2D collision) {
        if (GameManager.Instance.currentMode == GameManager.Mode.Edit) return;
        if (collision.tag == "Player") {
            Player player = collision.GetComponent<Player>();
            owner = player;
            player.GetItem(this);
            Disable();
        }
    }

    public void ItemUsed() {
        // DebugUtility.Log("ItemThreeBullet", owner.GetCurrentBulletNum());
        if (owner.GetCurrentBulletNum() >= 3) {
            SoundManager.Instance.Play(owner.shot);
            owner.Shot(0f);
            owner.Shot(shotAngle);
            owner.Shot(-shotAngle);
        }
    }
}
