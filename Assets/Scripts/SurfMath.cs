using UnityEngine;

// 移動の数式（Source エンジン準拠）。純粋な static 関数のみ。毎 FixedUpdate 呼ばれるので割り当てなし
public static class SurfMath
{
    // wishdir 方向の速度が wishspeed に届くまで加速する。空中は呼び出し側で wishspeed を絞る
    public static Vector3 Accelerate(Vector3 velocity, Vector3 wishdir, float wishspeed, float accel, float dt)
    {
        float addspeed = wishspeed - Vector3.Dot(velocity, wishdir);
        if (addspeed <= 0f) return velocity;
        float accelspeed = Mathf.Min(accel * wishspeed * dt, addspeed);
        return velocity + accelspeed * wishdir;
    }

    // 水平成分のみ摩擦をかける。Y はそのまま
    public static Vector3 Friction(Vector3 velocity, float friction, float stopSpeed, float dt)
    {
        var horizontal = new Vector3(velocity.x, 0f, velocity.z);
        float speed = horizontal.magnitude;
        if (speed < 0.1f) return new Vector3(0f, velocity.y, 0f);
        float drop = Mathf.Max(speed, stopSpeed) * friction * dt;
        float newspeed = Mathf.Max(speed - drop, 0f);
        float scale = newspeed / speed;
        return new Vector3(velocity.x * scale, velocity.y, velocity.z * scale);
    }

    // 面の法線方向の成分を取り除く（overbounce 1 で面に沿わせる）
    public static Vector3 ClipVelocity(Vector3 velocity, Vector3 normal, float overbounce)
    {
        return velocity - normal * (Vector3.Dot(velocity, normal) * overbounce);
    }
}
