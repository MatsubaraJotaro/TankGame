using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBulletChange : MonoBehaviour, IStageObject, IItem {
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
            if (this == null) return null;
            else return this.gameObject;
        }
    }

    private Tank owner;
    public Tank Owner {
        get { return owner; }
        set { owner = value; }
    }

    public Sprite ItemSprite {
        get { return spriteRenderer.sprite; }
    }

    [SerializeField]
    private GameObject bulletPrefab;
    public string bulletName {
        get {
            Bullet bullet = bulletPrefab.GetComponent<Bullet>();
            // DebugUtility.Log("bullet.GetType().FullName", bullet.GetType().FullName);
            if (bullet == null) return "";
            else return bullet.GetType().FullName;
        }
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

    void Update() {
        GameManager.Mode mode = GameManager.Instance.currentMode;
        if (mode == GameManager.Mode.Edit) {
            EditModeUpdate();
        } else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) {
            PlayModeUpdate();
        }
    }

    public void EditModeUpdate() { }

    public void PlayModeUpdate() { }

    public void ModeChange(GameManager.Mode mode) {
        if (mode == GameManager.Mode.Edit) EditModeStart();
        else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) PlayModeStart();
    }

    public void EditMove(bool isMoved) {
        if (isMoved) {
            transform.localScale = 0.7f * Vector2.one;
            spriteRenderer.sortingOrder = 30;
            boxCollider.enabled = false;
        } else {
            transform.localScale = 0.9f * Vector2.one;
            spriteRenderer.sortingOrder = 5;
            boxCollider.enabled = true;
        }
    }

    protected virtual void Enable() {
        spriteRenderer.enabled = true;
        itemCollider2d.enabled = true;
    }
    protected virtual void Disable() {
        spriteRenderer.enabled = false;
        itemCollider2d.enabled = false;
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
        owner.Shot(bulletPrefab);
    }
}
