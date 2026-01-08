using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour {
    protected Tank owner;

    [SerializeField]
    private float speed;
    [SerializeField]
    private int bounceNum;
    [SerializeField]
    private float bulletWidth;

    public Vector2 direction { get; private set; }

    private bool nextFrameDisappear;
    protected bool stop;

    [SerializeField]
    private AudioClip reflectBullet;

    private Collider2D collider2d;
    private List<Collider2D> firstOverlapBullets;

    public void Shot(float speed, Vector2 direction, int bounceNum, Tank owner) {
        this.speed = speed;
        this.bounceNum = bounceNum;
        Shot(direction, owner);
    }
    public virtual void Shot(Vector2 direction, Tank owner) {
        this.direction = direction;
        this.owner = owner;
        stop = false;
        collider2d = GetComponent<Collider2D>();
        firstOverlapBullets = null;
        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        // DebugUtility.Log("init", GetInstanceID());
        nextFrameDisappear = false;
    }

    private void Update() {
        if (nextFrameDisappear) Disappear();
        if (stop) return;

        if (firstOverlapBullets == null) {
            firstOverlapBullets = new List<Collider2D>();
            Collider2D[] overlapColliders = new Collider2D[5];
            collider2d.OverlapCollider(new ContactFilter2D().NoFilter(), overlapColliders);
            foreach (Collider2D collider in overlapColliders) {
                if (collider == null) continue;
                if (collider.tag == "Bullet") firstOverlapBullets.Add(collider);
            }
        } else if (firstOverlapBullets.Count != 0 && collider2d != null) {
            List<Collider2D> tempList = new List<Collider2D>(firstOverlapBullets);
            foreach (Collider2D collider in tempList) {
                if (!collider2d.bounds.Intersects(collider.bounds)) firstOverlapBullets.Remove(collider);
            }
        }

        RaycastHit2D[] raycastHits = Physics2D.RaycastAll(transform.position, direction, speed * Time.deltaTime + bulletWidth);
        float distance = speed * Time.deltaTime;
        Vector2 normal = Vector2.zero;
        nextFrameDisappear = false;
        foreach (RaycastHit2D raycastHit in raycastHits) {
            if (raycastHit.collider.tag == "Bullet") {
                if (raycastHit.collider.gameObject == this.gameObject) continue;
                else if (firstOverlapBullets.Contains(raycastHit.collider)) continue;
                // DebugUtility.Log("hit bullet", GetInstanceID(), raycastHit.collider.GetInstanceID(), firstOverlapBullets.Count);
                distance = raycastHit.distance - bulletWidth;
                raycastHit.collider.GetComponent<Bullet>().Disappear();
                nextFrameDisappear = true;
                break;
            } else if (raycastHit.collider.tag == "Wall") {
                distance = raycastHit.distance - bulletWidth;
                normal = raycastHit.normal;
                break;
            } else if (raycastHit.collider.tag == "Bomb") {
                distance = raycastHit.distance - bulletWidth;
                nextFrameDisappear = true;
                Bomb bomb = raycastHit.collider.gameObject.GetComponent<Bomb>();
                bomb.StartCoroutine(bomb.Explode());
                break;
            } else if (raycastHit.collider.tag == "Player" || raycastHit.collider.tag == "Enemy") {
                distance = raycastHit.distance - bulletWidth;
                nextFrameDisappear = true;
                Tank tank = raycastHit.collider.gameObject.GetComponent<Tank>();
                tank.StartCoroutine(tank.BrokenCoroutine());
                // DebugUtility.Log("bullet", owner, GetInstanceID(), raycastHit.collider.name, raycastHit.collider.GetInstanceID());
                break;
            }
        }

        transform.position += distance * (Vector3)direction;
        if (normal != Vector2.zero) {
            if (bounceNum == 0) {
                nextFrameDisappear = true;
            } else {
                // DebugUtility.Log(transform.up, direction);
                direction = direction - 2 * Vector2.Dot(normal, direction) * normal;
                transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
                // DebugUtility.Log(transform.up, direction);
                bounceNum--;
                SoundManager.Instance.Play(reflectBullet);
            }
        }
    }

    public void StopMove() {
        stop = true;
    }

    public virtual void Disappear(bool fromOwner = false) {
        // DebugUtility.Log("destroy", GetInstanceID());
        owner.RestoreBullet(this);
        Destroy(this.gameObject);
    }
}
