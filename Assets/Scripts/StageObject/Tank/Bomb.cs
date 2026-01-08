using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour {
    private Tank owner;

    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private GameObject explodeCollider;
    [SerializeField]
    private List<Vector2> explodeCheckPoint;
    [SerializeField]
    private ParticleSystem explodeEffect;
    [SerializeField]
    private Sprite bombSprite;
    [SerializeField]
    private Sprite bombSpriteRed;
    [SerializeField]
    private float waitTime;
    private float elapsedTime;

    private bool exploded;
    private bool stop;

    [SerializeField]
    private AudioClip explode;

    public void Set(Tank owner) {
        this.owner = owner;
        spriteRenderer = GetComponent<SpriteRenderer>();
        explodeCollider.SetActive(false);
        elapsedTime = 0;
        exploded = false;
        stop = false;
        StageGrid.Instance.BombSet(Vector2Int.FloorToInt(transform.position));
    }

    private void Update() {
        if (stop) return;
        if (elapsedTime < waitTime) {
            elapsedTime += Time.deltaTime;
            if (Mathf.Sin(12 * Mathf.Pow(elapsedTime / waitTime, 3) * 2 * Mathf.PI) > 0) spriteRenderer.sprite = bombSprite;
            else spriteRenderer.sprite = bombSpriteRed;
        } else {
            if (!exploded) StartCoroutine(Explode());
        }
    }

    public IEnumerator Explode() {
        if (!exploded) {
            exploded = true;
            explodeEffect.Play();
            SoundManager.Instance.Play(explode);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 2);
            spriteRenderer.enabled = false;
            explodeCollider.SetActive(true);
            CheckWalls();
            owner.RestoreBomb(this);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 4);
            explodeCollider.SetActive(false);
            yield return new WaitForSeconds(explodeEffect.main.startLifetime.constant / 4);
            StageGrid.Instance.BombRemove(Vector2Int.FloorToInt(transform.position));
            Destroy(this.gameObject);
        }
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

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        foreach (Vector2 checkPoint in explodeCheckPoint) {
            Vector2 globalPoint = (Vector2)transform.position + checkPoint;
            Gizmos.DrawLine(globalPoint + 0.1f * Vector2.up, globalPoint + 0.1f * Vector2.down);
            Gizmos.DrawLine(globalPoint + 0.1f * Vector2.right, globalPoint + 0.1f * Vector2.left);
        }
    }

    public void StopMove() {
        stop = true;
    }

    public void Disappear() {
        owner.RestoreBomb(this);
        Destroy(this.gameObject);
    }
}
