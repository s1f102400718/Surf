using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameFlowTests
{
    // Boot() が自前で GameFlow を作っていたら、テストが別のプレイヤーを掴んでしまう
    MapData[] savedMaps;   // Maps.All は static なので、差し替えたテスト後に戻す
    [SetUp] public void SetUp() { savedMaps = Maps.All; Assert.IsNull(Object.FindFirstObjectByType<GameFlow>(), "Boot() がテスト中に動いた"); }

    // GameFlow（OnDestroy で Zone.Entered の購読を外す）・プレイヤー・マップを消し、重力を戻す
    [UnityTearDown] public IEnumerator TearDown() {
        foreach (var gf in Object.FindObjectsByType<GameFlow>()) Object.Destroy(gf.gameObject);
        foreach (var p in Object.FindObjectsByType<SurfMovement>()) Object.Destroy(p.gameObject);
        var map = GameObject.Find("Map"); if (map != null) Object.Destroy(map);
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        Maps.All = savedMaps;
        yield return null; }

    // 床＋ランプ 1 枚＋チェックポイント＋ゴール。startPos は床の上（足元が床から 1 浮く）で Start ゾーンの中
    static MapData TestMap() => new MapData {
        name = "test", startPos = new Vector3(0, 16 + 36 + 1, -300), startYaw = 0, killY = -500,
        start = new Checkpoint { center = new Vector3(0, 60, -300), size = new Vector3(200, 120, 200) },
        goal = new Checkpoint { center = new Vector3(0, 60, 450), size = new Vector3(200, 120, 200) },
        checkpoints = new List<Checkpoint> {
            new Checkpoint { center = new Vector3(0, 60, 250), size = new Vector3(200, 120, 200), respawnPos = new Vector3(0, 60, 250), respawnYaw = 0 } },
        blocks = new List<Block> {
            new Block { type = BlockType.Floor, center = Vector3.zero, size = new Vector3(1024, 32, 1024) },
            new Block { type = BlockType.Ramp, center = new Vector3(400, 0, 0), size = new Vector3(512, 32, 1024), yaw = 90, tilt = 60 } } };

    static GameFlow MakeFlow() {
        Maps.All = new[] { TestMap() };
        return new GameObject("GameFlow").AddComponent<GameFlow>(); }

    [UnityTest] public IEnumerator FallingBelowKillYRespawnsAtCheckpoint() {
        var gf = MakeFlow(); gf.LoadMap(0);
        Physics.gravity = Vector3.zero;                           // 空中の respawnPos から落ちないよう、位置と速度を純粋に比べる
        var p = Object.FindFirstObjectByType<SurfMovement>();
        var rb = p.GetComponent<Rigidbody>();
        gf.ForceCheckpoint(Maps.All[0].checkpoints[0]);
        p.Teleport(new Vector3(0, Maps.All[0].killY - 10, 0), 0f);   // 補間 ON なので transform ではなく Teleport で動かす
        rb.linearVelocity = new Vector3(500, -500, 0);
        yield return null; yield return new WaitForFixedUpdate();
        Assert.That(Vector3.Distance(Maps.All[0].checkpoints[0].respawnPos, rb.position), Is.LessThan(0.01f));
        Assert.AreEqual(Vector3.zero, rb.linearVelocity); }
    [UnityTest] public IEnumerator ResetRunReturnsToStartWithZeroTimer() {
        var gf = MakeFlow(); gf.LoadMap(0);
        var p = Object.FindFirstObjectByType<SurfMovement>();
        gf.ForceCheckpoint(Maps.All[0].checkpoints[0]);
        p.Teleport(Maps.All[0].goal.center, 0f);
        yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
        Assert.IsTrue(gf.Cleared);
        gf.OnResetPressed();                                      // クリア後の R = ResetRun
        Assert.IsFalse(gf.Cleared);
        Assert.IsNull(gf.LastCheckpoint);
        Assert.AreEqual(0f, gf.Timer);
        Assert.That(Vector3.Distance(Maps.All[0].startPos, p.GetComponent<Rigidbody>().position), Is.LessThan(0.01f));   // 1 フレーム待つと重力で少し落ちるので直後に見る
        yield return null; }
    [UnityTest] public IEnumerator EnteringGoalSetsCleared() {
        var gf = MakeFlow(); gf.LoadMap(0);
        var p = Object.FindFirstObjectByType<SurfMovement>();
        p.Teleport(Maps.All[0].goal.center, 0f);
        yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
        Assert.IsTrue(gf.Cleared); }
}
