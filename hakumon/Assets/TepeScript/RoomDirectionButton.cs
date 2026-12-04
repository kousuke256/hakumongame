using System.Collections.Generic;
using UnityEngine;

public class RoomDirectionButton : MonoBehaviour
{
    [Header("回転方向を変えたい部屋")]
    public GravityRotatingRoom targetRoom;

    // 今ボタンに重なっているプレイヤーの当たり判定
    private readonly HashSet<Collider2D> contacts = new HashSet<Collider2D>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (targetRoom == null) return;
        if (other.GetComponentInParent<Player>() == null) return;

        // 誰も乗っていない状態から、最初に踏んだ瞬間だけ切り替える
        if (contacts.Add(other) && contacts.Count == 1)
        {
            targetRoom.RorL = !targetRoom.RorL;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        contacts.Remove(other);
    }

    void OnDisable()
    {
        contacts.Clear();
    }
}