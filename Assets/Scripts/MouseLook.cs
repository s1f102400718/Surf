using UnityEngine;
using UnityEngine.InputSystem;

// マウスで視点を回す。ヨーはプレイヤー本体（yawTarget）、ピッチは自身（カメラ）
public class MouseLook : MonoBehaviour
{
    public float sensitivity = 0.1f;   // 1 ピクセルあたりの回転角（度）
    public Transform yawTarget;        // プレイヤー本体

    public float Pitch { get; private set; }   // 正 = 上向き

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            // Esc で外した後は、クリックで再ロックするまで視点を回さない
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            return;
        }
        if (Mouse.current != null) AddLook(Mouse.current.delta.ReadValue());
    }

    public void AddLook(Vector2 delta)
    {
        yawTarget.Rotate(0f, delta.x * sensitivity, 0f, Space.World);
        Pitch = Mathf.Clamp(Pitch + delta.y * sensitivity, -89f, 89f);
        transform.localRotation = Quaternion.Euler(-Pitch, 0f, 0f);
    }
}
