using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStopNBullet : Tank {
    // private Transform player;

    [SerializeField]
    private float rotateHeadSpeed;
    private int rotateHeadDirection = 1;
    [SerializeField]
    private float shotInterval;
    private float shotElapsedTime;

    public override void PlayModeStart() {
        base.PlayModeStart();
        // player = GameObject.FindGameObjectWithTag("Player").transform;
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
                Shot();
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
        // if (GameManager.Instance.currentMode == GameManager.Mode.Play) GameManager.Instance.EnemyBroken();
        GameManager.Instance.EnemyBroken();
    }
    protected override void AfterBroken() {
        // if (GameManager.Instance.currentMode == GameManager.Mode.Try) GameManager.Instance.EnemyBroken();
    }
}
