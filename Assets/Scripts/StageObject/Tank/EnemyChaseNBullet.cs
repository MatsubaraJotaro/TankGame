using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChaseNBullet : Tank {
    [SerializeField]
    private float rotateHeadSpeed;
    private int rotateHeadDirection = 1;
    [SerializeField]
    private float shotInterval;
    private float shotElapsedTime;

    [SerializeField]
    private float nearDistance;

    [SerializeField]
    private EnemySensor sensor;
    [SerializeField]
    private float sensorCheckInterval;
    private bool dodgeBullet;
    private Vector2 dodgeDirection;
    private float sensorElapsedTime;

    private Vector2 nextDestination;

    public override void PlayModeStart() {
        base.PlayModeStart();
        aimDirection = Vector2.up;
        shotElapsedTime = shotInterval - 2f;
        rotateHeadDirection = Random.Range(0, 2);
        if (rotateHeadDirection == 0) rotateHeadDirection = -1;
        nextDestination = transform.position;
        dodgeBullet = false;
        dodgeDirection = Vector2.zero;
        sensorElapsedTime = 0f;
    }

    public override void PlayModeUpdate() {
        if (isBroken || !canMove) return;
        rigidbody2d.velocity = Vector2.zero;

        if (sensorElapsedTime > sensorCheckInterval) {
            dodgeDirection = SensorCheck();
            sensorElapsedTime = 0f;
        } else {
            sensorElapsedTime += Time.deltaTime;
        }
        if (!dodgeBullet) {
            if ((nextDestination - (Vector2)transform.position).magnitude < 0.2f) {
                if ((GameManager.Instance.playerObject.transform.position - transform.position).magnitude < nearDistance) {
                    nextDestination = RandomDestination();
                } else {
                    nextDestination = AStarSearch.GetNextDestination(Vector2Int.FloorToInt(transform.position), Vector2Int.FloorToInt(GameManager.Instance.playerObject.transform.position), StageGrid.Instance.stageGridForASterSearch);
                    if ((nextDestination == 100 * Vector2.one) || (Random.Range(0, 3) < 1)) nextDestination = RandomDestination();
                }
                // DebugUtility.Log("GetNextDestination", Vector2Int.FloorToInt(transform.position), Vector2Int.FloorToInt(GameManager.Instance.playerObject.transform.position), nextDestination);
            }
            int rayWallHit = RayWallHit();
            if (rayWallHit != 0) {
                // DebugUtility.Log(rayWallHit);
                nextDestination = (Vector2)(Quaternion.Euler(0f, 0f, rayWallHit * 45f) * ((Vector3)nextDestination - transform.position) + transform.position);
            }
            Move((nextDestination - (Vector2)transform.position).normalized, moveSpeed);
        } else {
            Vector2 modifiedDodgeDirection = dodgeDirection;
            if (dodgeDirection.x < 0 && (Mathf.FloorToInt(transform.position.x) - 1 < 0 || StageGrid.Instance.stageGridForASterSearch[Mathf.FloorToInt(transform.position.x) - 1, Mathf.FloorToInt(transform.position.y)] == 1)) {
                modifiedDodgeDirection.x = 0;
            } else if (dodgeDirection.x > 0 && (Mathf.FloorToInt(transform.position.x) + 1 >= StageGrid.Instance.stageGridForASterSearch.GetLength(0) || StageGrid.Instance.stageGridForASterSearch[Mathf.FloorToInt(transform.position.x) + 1, Mathf.FloorToInt(transform.position.y)] == 1)) {
                modifiedDodgeDirection.x = 0;
            } else if (dodgeDirection.y < 0 && (Mathf.FloorToInt(transform.position.y) - 1 < 0 || StageGrid.Instance.stageGridForASterSearch[Mathf.FloorToInt(transform.position.x), Mathf.FloorToInt(transform.position.y) - 1] == 1)) {
                modifiedDodgeDirection.y = 0;
            } else if (dodgeDirection.y > 0 && (Mathf.FloorToInt(transform.position.y) + 1 >= StageGrid.Instance.stageGridForASterSearch.GetLength(1) || StageGrid.Instance.stageGridForASterSearch[Mathf.FloorToInt(transform.position.x), Mathf.FloorToInt(transform.position.y) + 1] == 1)) {
                modifiedDodgeDirection.y = 0;
            }
            Move(modifiedDodgeDirection.normalized, moveSpeed);
        }
        // DebugUtility.Log("dodgeBullet: " + dodgeBullet, "nearPlayer: " + ((GameManager.Instance.playerObject.transform.position - transform.position).magnitude < 4f));

        RotateHeadByDirection(GetNextAimDirection());

        if (shotElapsedTime < shotInterval) {
            shotElapsedTime += Time.deltaTime;
        } else {
            if (CheckHitPlayer(1)) {
                Shot();
                shotElapsedTime = 0f;
            }
        }
    }

    private Vector2 SensorCheck() {
        Vector2 _dodgeDirection = Vector2.zero;
        dodgeBullet = false;
        foreach (Bullet bullet in sensor.nearBullets) {
            if (bullet == null) continue;
            Vector2 bulletToEnemy = transform.position - bullet.transform.position;
            RaycastHit2D[] raycastHits = Physics2D.RaycastAll(bullet.transform.position, bulletToEnemy, bulletToEnemy.magnitude);
            foreach (RaycastHit2D raycastHit in raycastHits) {
                if (raycastHit.collider.tag == "Wall") break;
                if (raycastHit.collider == collider2d) {
                    // float magnitude = bulletToEnemy.magnitude;
                    float dot = Vector2.Dot(bullet.direction, bulletToEnemy.normalized);
                    if ((dot <= 0) && (bulletToEnemy.magnitude > 0.7f)) continue;
                    Vector2 normal = Vector2.Perpendicular(bullet.direction).normalized * Mathf.Max(dot, 0);
                    if (Vector2.Dot(normal, bulletToEnemy) < 0) normal = -1f * normal;
                    _dodgeDirection += normal;
                    dodgeBullet = true;
                }
            }
        }
        return _dodgeDirection;
    }

    private Vector2 RandomDestination() {
        // DebugUtility.Log("random");
        int randomOffset = Random.Range(0, 9);
        for (int i = 0; i < 9; i++) {
            int direction = (i + randomOffset) % 9;
            Vector2Int offset = new Vector2Int((direction % 3) - 1, (direction / 3) - 1);
            Vector2Int checkPosition = Vector2Int.FloorToInt(transform.position) + offset;
            // DebugUtility.Log("random", checkPosition, StageGrid.Instance.stageGridForAsterSearch.GetLength(0), StageGrid.Instance.stageGridForAsterSearch.GetLength(1));
            // DebugUtility.Log(StageGrid.Instance.stageGridForAsterSearch[checkPosition.x, checkPosition.y]);
            if (checkPosition.x < 0 || StageGrid.Instance.stageGridForASterSearch.GetLength(0) <= checkPosition.x || checkPosition.y < 0 || StageGrid.Instance.stageGridForASterSearch.GetLength(1) <= checkPosition.y) continue;
            if (StageGrid.Instance.stageGridForASterSearch[checkPosition.x, checkPosition.y] == 1) continue;
            if (offset.x < 0 && offset.y < 0 && (StageGrid.Instance.stageGridForASterSearch[checkPosition.x, checkPosition.y + 1] == 1 || StageGrid.Instance.stageGridForASterSearch[checkPosition.x + 1, checkPosition.y] == 1)) continue;
            if (offset.x > 0 && offset.y < 0 && (StageGrid.Instance.stageGridForASterSearch[checkPosition.x, checkPosition.y + 1] == 1 || StageGrid.Instance.stageGridForASterSearch[checkPosition.x - 1, checkPosition.y] == 1)) continue;
            if (offset.x < 0 && offset.y > 0 && (StageGrid.Instance.stageGridForASterSearch[checkPosition.x, checkPosition.y - 1] == 1 || StageGrid.Instance.stageGridForASterSearch[checkPosition.x + 1, checkPosition.y] == 1)) continue;
            if (offset.x > 0 && offset.y > 0 && (StageGrid.Instance.stageGridForASterSearch[checkPosition.x, checkPosition.y - 1] == 1 || StageGrid.Instance.stageGridForASterSearch[checkPosition.x - 1, checkPosition.y] == 1)) continue;
            return new Vector2(checkPosition.x, checkPosition.y) + 0.5f * Vector2.one;
        }
        return transform.position;
    }

    private int RayWallHit() {
        RaycastHit2D[] rightCornerRaycastHits = Physics2D.RaycastAll(transform.position + 0.5f * (transform.up + transform.right), nextDestination - (Vector2)transform.position, 0.1f);
        foreach (RaycastHit2D raycastHit in rightCornerRaycastHits) {
            if (raycastHit.collider.tag == "Wall" || raycastHit.collider.tag == "Hole") {
                return 1;
            }
        }
        RaycastHit2D[] leftCornerRaycastHits = Physics2D.RaycastAll(transform.position + 0.5f * (transform.up - transform.right), nextDestination - (Vector2)transform.position, 0.1f);
        foreach (RaycastHit2D raycastHit in leftCornerRaycastHits) {
            if (raycastHit.collider.tag == "Wall" || raycastHit.collider.tag == "Hole") {
                return -1;
            }
        }
        return 0;
    }

    private Vector2 GetNextAimDirection() {
        Vector2 toPlayer = GameManager.Instance.playerObject.transform.position - transform.position;
        float angleToPlayer = Vector2.SignedAngle(aimDirection, toPlayer);
        if (angleToPlayer * rotateHeadDirection < -60f) rotateHeadDirection *= -1;
        Vector2 nextDirection = Quaternion.Euler(0f, 0f, rotateHeadDirection * rotateHeadSpeed * Time.deltaTime) * (Vector3)aimDirection;
        return nextDirection;
    }

    protected override void Broken() {
        // if (GameManager.Instance.currentMode == GameManager.Mode.Play) GameManager.Instance.EnemyBroken();
        // DebugUtility.Log("Broken", isBroken);
        GameManager.Instance.EnemyBroken();
    }
    protected override void AfterBroken() {
        // if (GameManager.Instance.currentMode == GameManager.Mode.Try) GameManager.Instance.EnemyBroken();
    }
}
