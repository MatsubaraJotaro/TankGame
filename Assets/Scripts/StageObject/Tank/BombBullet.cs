using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombBullet : Bullet {
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private GameObject explodeCollider;
    [SerializeField]
    private List<Vector2> explodeCheckPoint;
    [SerializeField]
    private ParticleSystem explodeEffect;

    private bool exploded;

    [SerializeField]
    private AudioClip explode;

    void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public override void Shot(Vector2 direction, Tank owner) {
        explodeCollider.SetActive(false);
        base.Shot(direction, owner);
    }

    private void CheckWalls() {
        foreach (Vector2 checkPoint in explodeCheckPoint) {
            Vector2 point = checkPoint + (Vector2)transform.position;
            string tileName = StageGrid.Instance.GetTile(Vector2Int.FloorToInt(point));
            if (tileName == "FragileWall") {
                StageGrid.Instance.RemoveTile(Vector2Int.FloorToInt(point), "Wall");
            }
        }
    }

    public IEnumerator Explode() {
        if (!exploded) {
            exploded = true;
            StopMove();
            // DebugUtility.Log("effect play");
            explodeEffect.Play();
            SoundManager.Instance.Play(explode);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 2);
            spriteRenderer.enabled = false;
            explodeCollider.SetActive(true);
            CheckWalls();
            owner.RestoreBullet(this);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 4);
            explodeCollider.SetActive(false);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 4);
            StageGrid.Instance.BombRemove(Vector2Int.FloorToInt(transform.position));
            Destroy(this.gameObject);
        }
    }

    public override void Disappear(bool fromOwner = false) {
        if (!fromOwner) StartCoroutine(Explode());
        else Destroy(this.gameObject);
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        foreach (Vector2 checkPoint in explodeCheckPoint) {
            Vector2 globalPoint = (Vector2)transform.position + checkPoint;
            Gizmos.DrawLine(globalPoint + 0.1f * Vector2.up, globalPoint + 0.1f * Vector2.down);
            Gizmos.DrawLine(globalPoint + 0.1f * Vector2.right, globalPoint + 0.1f * Vector2.left);
        }
    }
}
