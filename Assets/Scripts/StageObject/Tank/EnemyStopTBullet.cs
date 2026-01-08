using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStopTBullet : Tank {
    [SerializeField]
    private float rotateHeadSpeed;
    private int rotateHeadDirection = 1;
    [SerializeField]
    private float shotInterval;
    private float shotElapsedTime;

    [SerializeField]
    private float shotAngle;

    public override void PlayModeStart() {
        base.PlayModeStart();
        // DebugUtility.Log("EnemyStopNBullet PlayModeStart", player, player.gameObject.GetInstanceID());
        aimDirection = Vector2.up;
        shotElapsedTime = shotInterval - 2f;
        rotateHeadDirection = Random.Range(0, 2);
        if (rotateHeadDirection == 0) rotateHeadDirection = -1;
    }

    public override void PlayModeUpdate() {
        if (isBroken || !canMove) return;
        rigidbody2d.velocity = Vector2.zero;
        RotateHeadByDirection(GetNextAimDirection());
        if (shotElapsedTime < shotInterval) {
            shotElapsedTime += Time.deltaTime;
        } else {
            if (CheckHitPlayer(1)) {
                // DebugUtility.Log("enemy shot");
                if (GetCurrentBulletNum() >= 3) {
                    Shot(0f);
                    Shot(shotAngle);
                    Shot(-shotAngle);
                }
                shotElapsedTime = 0f;
            }
        }
    }

    private Vector2 GetNextAimDirection() {
        // DebugUtility.Log(player.gameObject.GetInstanceID(), transform, GameObject.FindGameObjectWithTag("Player").GetInstanceID());
        Vector2 toPlayer = GameManager.Instance.playerObject.transform.position - transform.position;
        float angleToPlayer = Vector2.SignedAngle(aimDirection, toPlayer);
        if (angleToPlayer * rotateHeadDirection < -60f) rotateHeadDirection *= -1;
        Vector2 nextDirection = Quaternion.Euler(0f, 0f, rotateHeadDirection * rotateHeadSpeed * Time.deltaTime) * (Vector3)aimDirection;
        // DebugUtility.Log(angleToPlayer, rotateHeadDirection, rotateHeadDirection * rotateHeadSpeed * Time.deltaTime, aimDirection, nextDirection);
        return nextDirection;
    }

    protected override void Broken() {
        GameManager.Instance.EnemyBroken();
    }
    protected override void AfterBroken() {}
}
