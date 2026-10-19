using UnityEngine;

public enum ZoneKind { Start, Checkpoint, Goal }

// トリガー領域。プレイヤーの Rigidbody が入ると Entered を発火する
public class Zone : MonoBehaviour
{
    public ZoneKind kind;
    public Checkpoint data;
    public static System.Action<Zone> Entered;

    void OnTriggerEnter(Collider c) => Entered?.Invoke(this);
}
