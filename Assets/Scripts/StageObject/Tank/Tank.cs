using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tank : MonoBehaviour, IStageObject {
    protected Rigidbody2D rigidbody2d;
    protected Collider2D collider2d;

    [SerializeField]
    protected Transform head;
    private SpriteRenderer headRenderer;
    // [SerializeField]
    // protected Transform body;
    private SpriteRenderer bodyRenderer;
    [SerializeField]
    protected GameObject bulletPrefab;
    [SerializeField]
    protected GameObject bombPrefab;
    [SerializeField]
    protected ParticleSystem destroyedEffect;

    [SerializeField]
    protected float moveSpeed;
    [SerializeField]
    protected float turnSpeed;
    [SerializeField]
    protected float barrelLength;
    [SerializeField]
    protected int bulletNum;
    [SerializeField]
    protected int bombNum;

    protected Vector2 forwardDirection;
    protected Vector2 aimDirection;
    protected List<Bullet> shotBullets = new List<Bullet>();
    protected List<Bomb> setBombs = new List<Bomb>();

    protected bool isBroken;
    protected bool canMove;

    private int stopEditorMove;
    private bool duringEditMove;

    private bool instantiated;
    public bool Instantiated {
        get => instantiated;
        set => instantiated = value;
    }

    public AudioClip shot;
    [SerializeField]
    private AudioClip setBomb;
    [SerializeField]
    private AudioClip broken;

    public GameObject GameObject {
        get {
            // DebugUtility.Log(this);
            // DebugUtility.Log(this.gameObject);
            if (this == null) return null;
            else return this.gameObject;
        }
    }

    void Awake() {
        rigidbody2d = GetComponent<Rigidbody2D>();
        collider2d = GetComponent<Collider2D>();
        headRenderer = head.GetComponent<SpriteRenderer>();
        bodyRenderer = GetComponent<SpriteRenderer>();
        Instantiated = true;
        // shotBullets = new List<Bullet>();
        // setBombs = new List<Bomb>();
    }

    void Start() {
        // if (rigidbody2d != null) return;
        // DebugUtility.Log("Tank Start");
        GameManager.Instance.AddStageObject(this);
        // GameManager.Mode mode = GameManager.Instance.currentMode;
        // if (mode == GameManager.Mode.Edit) {
        //     EditModeStart();
        // } else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try) {
        //     PlayModeStart();
        // }
    }
    public virtual void EditModeStart() {
        Enable();
    }
    public virtual void PlayModeStart() {
        Enable();
        forwardDirection = transform.up;
        canMove = true;
    }
    // public void CallStart() {
    //     Start();
    // }

    void Update() {
        GameManager.Mode mode = GameManager.Instance.currentMode;
        if (mode == GameManager.Mode.Edit) {
            EditModeUpdate();
        } else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) {
            PlayModeUpdate();
        }
    }
    public virtual void EditModeUpdate() {
        if (stopEditorMove > 0) {
            // DebugUtility.Log(stopEditorMove, rigidbody2d.bodyType);
            stopEditorMove--;
        } else {
            rigidbody2d.bodyType = RigidbodyType2D.Dynamic;
        }
    }
    public virtual void PlayModeUpdate() { }

    public void ModeChange(GameManager.Mode mode) {
        if (mode == GameManager.Mode.Edit) EditModeStart();
        else if (mode == GameManager.Mode.Play || mode == GameManager.Mode.Try || mode == GameManager.Mode.Tutorial) PlayModeStart();
    }

    public void EditMove(bool isMoved) {
        //DebugUtility.Log("edit move");
        if (isMoved) {
            duringEditMove = true;
            collider2d.enabled = false;
            transform.localScale = 0.7f * Vector2.one;
            headRenderer.sortingOrder = 40;
            bodyRenderer.sortingOrder = 30;
            // DebugUtility.Log(isMoved, rigidbody2d.bodyType, name, collider2d.enabled);
        } else {
            // DebugUtility.Log("EditMove false");
            duringEditMove = false;
            collider2d.enabled = true;
            transform.localScale = 0.9f * Vector2.one;
            headRenderer.sortingOrder = 20;
            bodyRenderer.sortingOrder = 10;
            rigidbody2d.bodyType = RigidbodyType2D.Kinematic;
            stopEditorMove = 30;
        }
    }

    protected virtual void Move(Vector2 moveDirection, float moveSpeed) {
        if (isBroken || !canMove) return;
        if (moveDirection != Vector2.zero) {
            float angle = Vector2.SignedAngle(forwardDirection, moveDirection);
            if (Mathf.Abs(angle) < turnSpeed * Time.deltaTime) {
                forwardDirection = moveDirection;
            } else {
                forwardDirection = Quaternion.Euler(0, 0, Mathf.Sign(angle) * turnSpeed * Time.deltaTime) * forwardDirection;
            }
            rigidbody2d.velocity = moveSpeed * forwardDirection;
        } else {
            rigidbody2d.velocity = Vector2.zero;
        }
        transform.rotation = Quaternion.FromToRotation(Vector2.up, forwardDirection);
    }

    protected virtual void RotateHead(Vector2 aimPosition) {
        if (isBroken || !canMove) return;
        aimDirection = (aimPosition - (Vector2)transform.position).normalized;
        head.transform.rotation = Quaternion.FromToRotation(Vector2.up, aimDirection);
    }
    protected virtual void RotateHeadByDirection(Vector2 direction) {
        if (isBroken || !canMove) return;
        aimDirection = direction;
        head.transform.rotation = Quaternion.FromToRotation(Vector2.up, aimDirection);
    }

    protected bool CheckHitPlayer(int bounceNum) {
        // int bounceNum = 1;
        Vector2 rayOrigin = transform.position;
        Vector2 rayDirection = aimDirection;
        for (int i = 0; i < bounceNum + 1; i++) {
            RaycastHit2D[] raycastHits = Physics2D.RaycastAll(rayOrigin, rayDirection, 100f); //ステージは64*64以下なので100でいいはず
            // DebugUtility.Log("raycastHits.Length " + raycastHits.Length, "i " + i);
            foreach (RaycastHit2D raycastHit in raycastHits) {
                // DebugUtility.Log(raycastHit.collider.tag);
                if (raycastHit.collider.tag == "Player") return true;
                else if (raycastHit.collider.tag == "Wall" || (raycastHit.collider.tag == "Enemy" && raycastHit.collider != collider2d)) {
                    rayOrigin = raycastHit.point;
                    rayDirection = rayDirection - 2 * Vector2.Dot(raycastHit.normal, rayDirection) * raycastHit.normal;
                    break;
                }
            }
        }
        return false;
    }

    protected virtual void Shot() {
        if (isBroken || !canMove) return;
        if (bulletNum == 0) return;
        Vector3 shotPosition = transform.position + barrelLength * (Vector3)aimDirection;
        string shotPositionTile = StageGrid.Instance.GetTile(Vector2Int.FloorToInt(shotPosition));
        if (shotPositionTile == "Wall" || shotPositionTile == "FragileWall") return;
        Bullet bullet = Instantiate(bulletPrefab, shotPosition, Quaternion.identity).GetComponent<Bullet>();
        bullet.Shot(aimDirection, this);
        bulletNum--;
        shotBullets.Add(bullet);
        SoundManager.Instance.Play(shot);
        // DebugUtility.Log("shot bullet");
    }
    public void Shot(float angleOffset, bool playSound = false) {
        if (isBroken || !canMove) return;
        if (bulletNum == 0) return;
        Vector3 shotPosition = transform.position + barrelLength * (Vector3)aimDirection;
        string shotPositionTile = StageGrid.Instance.GetTile(Vector2Int.FloorToInt(shotPosition));
        if (shotPositionTile == "Wall" || shotPositionTile == "FragileWall") return;
        Bullet bullet = Instantiate(bulletPrefab, shotPosition, Quaternion.identity).GetComponent<Bullet>();
        bullet.Shot(Quaternion.Euler(0f, 0f, angleOffset) * aimDirection, this);
        bulletNum--;
        shotBullets.Add(bullet);
        if (playSound) SoundManager.Instance.Play(shot);
    }
    public void Shot(GameObject bulletPrefab) {
        if (isBroken || !canMove) return;
        if (bulletNum == 0) return;
        Vector3 shotPosition = transform.position + barrelLength * (Vector3)aimDirection;
        string shotPositionTile = StageGrid.Instance.GetTile(Vector2Int.FloorToInt(shotPosition));
        if (shotPositionTile == "Wall" || shotPositionTile == "FragileWall") return;
        Bullet bullet = Instantiate(bulletPrefab, shotPosition, Quaternion.identity).GetComponent<Bullet>();
        bullet.Shot(aimDirection, this);
        bulletNum--;
        shotBullets.Add(bullet);
        SoundManager.Instance.Play(shot);
    }
    public void RestoreBullet(Bullet bullet) {
        bulletNum++;
        shotBullets.Remove(bullet);
        // DebugUtility.Log("restore bullet");
    }
    public int GetCurrentBulletNum() {
        return bulletNum;
    }

    protected virtual void SetBomb() {
        if (isBroken || !canMove) return;
        if (bombNum == 0) return;
        Bomb bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity).GetComponent<Bomb>();
        bomb.Set(this);
        bombNum--;
        setBombs.Add(bomb);
        SoundManager.Instance.Play(setBomb);
    }
    public void RestoreBomb(Bomb bomb) {
        bombNum++;
        setBombs.Remove(bomb);
    }

    public virtual IEnumerator BrokenCoroutine() {
        // Debug.Log("destroyed " + name);
        if (!isBroken) {
            isBroken = true;
            Broken();
            destroyedEffect.Play();
            SoundManager.Instance.Play(broken);
            yield return new WaitForSeconds(destroyedEffect.main.startLifetime.constant / 2);
            Disable();
            yield return new WaitForSeconds(destroyedEffect.main.startLifetime.constant / 2);
            yield return new WaitForSeconds(0.5f);
            AfterBroken();
        }
    }
    protected virtual void Broken() {}
    protected virtual void AfterBroken() {}

    protected virtual void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "BombBlast" && collider2d.IsTouching(collision)) {
            StartCoroutine(BrokenCoroutine());
        }
    }

    protected virtual void Disable() {
        headRenderer.enabled = false;
        bodyRenderer.enabled = false;
        collider2d.enabled = false;
        isBroken = true;
    }
    protected virtual void Enable() {
        headRenderer.enabled = true;
        bodyRenderer.enabled = true;
        if (!duringEditMove) collider2d.enabled = true;
        // DebugUtility.Log("enable");
        isBroken = false;
    }

    public void StopMoveFromManager() {
        if (!canMove) return;
        canMove = false;
        rigidbody2d.velocity = Vector2.zero;
        foreach (Bullet bullet in shotBullets) {
            bullet.StopMove();
        }
        foreach (Bomb bomb in setBombs) {
            bomb.StopMove();
        }
    }

    public void Destroy() {
        List<Bullet> tmpBulletList = new List<Bullet>(shotBullets);
        foreach (Bullet bullet in tmpBulletList) {
            bullet.Disappear(true);
        }
        List<Bomb> tmpBombList = new List<Bomb>(setBombs);
        foreach (Bomb bomb in tmpBombList) {
            bomb.Disappear();
        }
        Destroy(this.gameObject);   
    }

    // public void OnDestroy() {
    //     GameManager.Instance.RemoveStageObject(this);
    // }
}
