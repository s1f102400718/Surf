using UnityEngine;

// プレイヤーをコードで組み立てる（シーンやプレハブに頼らない）
public static class PlayerFactory
{
    // 摩擦 0・反発 0。プレイヤーとサーフ面の両方に付ける（Minimum なので片方だけでも効く）
    public static PhysicsMaterial FrictionlessMaterial()
    {
        return new PhysicsMaterial("Frictionless")
        {
            dynamicFriction = 0f, staticFriction = 0f, bounciness = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum,
        };
    }

    public static SurfMovement Create()
    {
        // 見た目のメッシュは小さいまま（一人称なので見えない）。当たり判定だけ直径 32・高さ 72
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        var capsule = player.GetComponent<CapsuleCollider>();
        capsule.radius = 16f;
        capsule.height = 72f;
        capsule.center = Vector3.zero;
        capsule.sharedMaterial = FrictionlessMaterial();

        var rb = player.AddComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        var movement = player.AddComponent<SurfMovement>();
        movement.yawSource = player.transform;
        player.AddComponent<PlayerInputReader>();

        // 目の高さ 64 = 足元(−36) + 64 → 中心から +28
        var cam = new GameObject("Camera");
        cam.tag = "MainCamera";
        cam.transform.SetParent(player.transform, false);
        cam.transform.localPosition = new Vector3(0f, 28f, 0f);
        cam.AddComponent<AudioListener>();   // Boot が既定の Main Camera（と AudioListener）を消すので自前で付ける
        cam.AddComponent<Camera>().farClipPlane = 20000f;
        cam.AddComponent<MouseLook>().yawTarget = player.transform;

        return movement;
    }
}
