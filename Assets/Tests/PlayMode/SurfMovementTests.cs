using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SurfMovementTests
{
    [SetUp] public void SetUp() { Time.fixedDeltaTime = 0.01f; }

    // 生成物（コライダーを持つもの＝プレイヤー・ランプ・床）を消し、重力を戻す。Destroy は遅延なので 1 フレーム待つ
    [UnityTearDown] public IEnumerator TearDown() {
        foreach (var c in Object.FindObjectsByType<Collider>()) Object.Destroy(c.gameObject);
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        yield return null; }

    static GameObject MakeRamp(Vector3 center) {
        var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.transform.position = center;
        ramp.transform.localScale = new Vector3(512, 32, 1024);
        ramp.transform.rotation = Quaternion.Euler(0, 0, 60);
        ramp.GetComponent<Collider>().sharedMaterial = PlayerFactory.FrictionlessMaterial();
        return ramp; }

    [UnityTest] public IEnumerator Ramp60KeepsAtLeast95PercentOfTangentialSpeed() {
        Physics.gravity = Vector3.zero;                       // 理論値を純粋に比べる
        var ramp = MakeRamp(Vector3.zero);
        var p = PlayerFactory.Create();
        var n = ramp.transform.rotation * Vector3.up;
        p.transform.position = n * 200f + new Vector3(0, 0, 0);   // 面の中央から法線方向に 200 離す
        var v0 = -n * 300f + Vector3.forward * 100f;           // 面に向かって斜めに入射
        p.GetComponent<Rigidbody>().linearVelocity = v0;
        var expected = SurfMath.ClipVelocity(v0, n, 1f);
        for (int i = 0; i < 120; i++) yield return new WaitForFixedUpdate();   // 1.2 秒。200/300 ≈ 0.67 秒で面に当たる
        var v = p.GetComponent<Rigidbody>().linearVelocity;
        Debug.Log($"[Ramp60] expected={expected.magnitude:F3} measured={v.magnitude:F3} dot(v,n)={Vector3.Dot(v, n):F3} v={v} distFromRampCenterAlongN={Vector3.Dot(p.GetComponent<Rigidbody>().position, n):F2}");
        Assert.GreaterOrEqual(v.magnitude, expected.magnitude * 0.95f, "面に沿う速度が 95% 未満");
        Assert.LessOrEqual(Vector3.Dot(v, n), 5f, "面から跳ねている");
        // 当たらずに v0 のまま素通りしても上の 2 つは通るので、実際に面へ乗ったことを縛る
        Assert.AreEqual(0f, Vector3.Dot(v, n), 5f, "面に当たっていない（法線方向の速度が残っている）");
        Assert.AreEqual(42f, Vector3.Dot(p.GetComponent<Rigidbody>().position, n), 1f, "面の上に乗っていない"); }
    [UnityTest] public IEnumerator Ramp60IsNotGrounded() {
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        var ramp = MakeRamp(Vector3.zero);
        var p = PlayerFactory.Create();
        var n = ramp.transform.rotation * Vector3.up;
        p.transform.position = n * 40f;
        p.GetComponent<PlayerInputReader>().enabled = false;   // キーボードがある環境で jumpHeld を上書きさせない
        p.jumpHeld = true;                                     // 60° 面ではジャンプ速度を得てはいけない
        for (int i = 0; i < 30; i++) yield return new WaitForFixedUpdate();
        Assert.IsFalse(p.IsGrounded);
        Assert.Less(p.GetComponent<Rigidbody>().linearVelocity.y, 250f); }
    // 名前が Ramp で始まる面は 45° 未満でも接地しない（対照: FlatFloor テストの床は名前 "Cube" のまま接地する）
    [UnityTest] public IEnumerator Ramp30NamedRampIsNotGrounded() {
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        var ramp = MakeRamp(Vector3.zero); ramp.name = "Ramp0"; ramp.transform.rotation = Quaternion.Euler(0, 0, 30);
        var p = PlayerFactory.Create();
        p.transform.position = ramp.transform.rotation * Vector3.up * 50f;   // 面の中央から法線方向に 50（足元が面から少し浮く）
        for (int i = 0; i < 30; i++) yield return new WaitForFixedUpdate();
        Assert.IsFalse(p.IsGrounded); }
    [UnityTest] public IEnumerator FlatFloorIsGroundedAndSpaceJumps() {
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.transform.localScale = new Vector3(1024, 32, 1024);
        var p = PlayerFactory.Create(); p.transform.position = new Vector3(0, 16 + 36 + 1, 0);
        p.GetComponent<PlayerInputReader>().enabled = false;   // キーボードがある環境で jumpHeld を上書きさせない
        for (int i = 0; i < 30; i++) yield return new WaitForFixedUpdate();
        Assert.IsTrue(p.IsGrounded);
        p.jumpHeld = true; yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
        Assert.Greater(p.GetComponent<Rigidbody>().linearVelocity.y, 250f); }
}
