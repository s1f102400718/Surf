using System.Collections.Generic;
using UnityEngine;

// マップ間で共通の部品（ランプ・屋根・チェックポイント）。各マップは自分の数値と区間の並びだけを持つ
internal static class MapParts
{
    public const float Tilt = 60f;              // ランプの傾き（45° を超えると地面扱いされず滑る）
    public const float Thickness = 8f;          // ランプの板厚。屋根の稜線で高い側の端面が両脇の面から飛び出す量になる
    public const float RespawnLift = 64f;       // リスポーン位置をランプ上端から法線方向に浮かせる距離
    public const float ZoneDepth = 128f, ZoneHeadroom = 800f;

    public static readonly float Sin = Mathf.Sin(Tilt * Mathf.Deg2Rad), Cos = Mathf.Cos(Tilt * Mathf.Deg2Rad);

    public static Block Box(BlockType type, Vector3 center, Vector3 size) => new Block { type = type, center = center, size = size };

    // 上面の高い側の辺（稜線）が edge を通るランプ 1 枚。tilt>0 なら高い辺は箱の +X 端、tilt<0 なら -X 端
    public static void Ramp(List<Block> blocks, Vector3 edge, float length, float width, float tilt)
    {
        float hx = width / 2 * Cos - Thickness / 2 * Sin, hy = width / 2 * Sin + Thickness / 2 * Cos;
        blocks.Add(new Block { type = BlockType.Ramp, center = edge - new Vector3(Mathf.Sign(tilt) * hx, hy, 0), size = new Vector3(width, Thickness, length), tilt = tilt });
    }

    // 稜線を共有する 2 枚で屋根を作る（左面は -X へ、右面は +X へ下る）
    public static void Roof(List<Block> blocks, Vector3 peak, float length, float width)
    {
        Ramp(blocks, peak, length, width, Tilt);
        Ramp(blocks, peak, length, width, -Tilt);
    }

    // +Tilt 面の上端（x, y）から法線 (-sin, cos) 方向に浮かせた点。区間の頭から少し入った Z に置く
    public static Vector3 Hover(float x, float y, float zStart) => new Vector3(x - RespawnLift * Sin, y + RespawnLift * Cos, zStart + ZoneDepth / 2);

    // 区間の頭のチェックポイント。上は区間の上端 + ZoneHeadroom（前の区間から飛んでくる高さ）、下は区間の下端まで
    public static Checkpoint Cp(float zStart, float width, float top, float bottom, Vector3 respawn) => new Checkpoint {
        center = new Vector3(0, (top + ZoneHeadroom + bottom) / 2, zStart + ZoneDepth / 2),
        size = new Vector3(width, top + ZoneHeadroom - bottom, ZoneDepth),
        respawnPos = respawn, respawnYaw = 0 };

    // 回転した箱の一番低い点
    public static float Bottom(Block b)
    {
        var m = Matrix4x4.Rotate(Quaternion.Euler(0, b.yaw, b.tilt));
        return b.center.y - (Mathf.Abs(m.m10) * b.size.x + Mathf.Abs(m.m11) * b.size.y + Mathf.Abs(m.m12) * b.size.z) / 2;
    }
}
