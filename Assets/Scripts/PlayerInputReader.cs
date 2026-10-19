using UnityEngine;
using UnityEngine.InputSystem;

// キーボード入力を SurfMovement に渡すだけ
[RequireComponent(typeof(SurfMovement))]
public class PlayerInputReader : MonoBehaviour
{
    SurfMovement movement;

    void Awake()
    {
        movement = GetComponent<SurfMovement>();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;   // バッチモードのテストではキーボードが無い
        float x = 0, y = 0;
        if (k.dKey.isPressed) x += 1;
        if (k.aKey.isPressed) x -= 1;
        if (k.wKey.isPressed) y += 1;
        if (k.sKey.isPressed) y -= 1;
        movement.moveInput = new Vector2(x, y);
        movement.jumpHeld = k.spaceKey.isPressed;
    }
}
