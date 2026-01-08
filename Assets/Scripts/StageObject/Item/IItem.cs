using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItem {
    Tank Owner { get; set; }
    Sprite ItemSprite { get; }
    void ItemUsed();

    void OnTriggerEnter2D(Collider2D collision);
}
