using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class EnemySensor : MonoBehaviour {
    // public float colliderRadius;
    public List<Bullet> nearBullets { get; private set; }

    private void Start() {
        nearBullets = new List<Bullet>();
        // GetComponent<CircleCollider2D>().radius = colliderRadius;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "Bullet") {
            Bullet bullet = collision.GetComponent<Bullet>();
            if (bullet != null) nearBullets.Add(bullet);
        }
    }
    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.tag == "Bullet") {
            Bullet bullet = collision.GetComponent<Bullet>();
            if (bullet != null) nearBullets.Add(bullet);
        }
    }
}
