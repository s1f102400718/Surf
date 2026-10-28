using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 起動・リスポーン・タイマー・HUD・マップ切替をまとめて持つ
public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance;
    public const float Gravity = 700f;   // Source の sv_gravity 相当。800 が CS 既定、少し軽めにしている

    public float Timer { get; private set; }
    public bool Cleared { get; private set; }
    public Checkpoint LastCheckpoint { get; private set; }   // null ならスタートへ戻る

    MapData map;
    SurfMovement player;

    // シーンに何も置かずに Play を押すと、ここで全部組み立てる
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        // PlayMode テストランナーは "InitTestScene…" という仮シーンで Play に入る。テストは GameFlow を自分で作る
        if (Instance != null || SceneManager.GetActiveScene().name.StartsWith("InitTestScene")) return;
        if (Camera.main != null) Object.Destroy(Camera.main.gameObject);   // シーン既定の Main Camera がプレイヤーのカメラと二重に描画しないよう消す
        new GameObject("GameFlow").AddComponent<GameFlow>().LoadMap(0);
    }

    void Awake()
    {
        Instance = this;
        Physics.gravity = new Vector3(0, -GameFlow.Gravity, 0);
        Time.fixedDeltaTime = 0.01f;
    }

    void OnEnable() => Zone.Entered += OnZoneEntered;
    void OnDisable() => Zone.Entered -= OnZoneEntered;
    void OnDestroy() { if (Instance == this) Instance = null; }

    public void LoadMap(int index)
    {
        if (index < 0 || index >= Maps.All.Length) return;
        map = Maps.All[index];
        MapBuilder.Build(map);
        if (player == null) player = PlayerFactory.Create();
        ResetRun();
    }

    public void ResetRun()
    {
        LastCheckpoint = null;
        Timer = 0f;
        Cleared = false;
        player.Teleport(map.startPos, map.startYaw);
    }

    public void Respawn()
    {
        var c = LastCheckpoint;
        if (c == null) player.Teleport(map.startPos, map.startYaw);
        else player.Teleport(c.respawnPos, c.respawnYaw);
    }

    public void ForceCheckpoint(Checkpoint c) => LastCheckpoint = c;

    // shortcut: 当たった Collider を見ずに全部プレイヤーとみなす。シーンの Rigidbody がプレイヤーだけのうちは正しい。敵や物理オブジェクトを足したら Zone 側で絞る
    void OnZoneEntered(Zone z)
    {
        if (z.kind == ZoneKind.Checkpoint) LastCheckpoint = z.data;
        else if (z.kind == ZoneKind.Goal) Cleared = true;
    }

    // R キー: クリア後は最初から、途中ならチェックポイントへ
    public void OnResetPressed() { if (Cleared) ResetRun(); else Respawn(); }

    void Update()
    {
        if (player == null) return;
        var pos = player.transform.position;

        // Start ゾーンの中ではタイマー 0。出たら走り出し、ゴールで止まる（トリガーの Exit ではなく箱の内外で判定）
        if (!Cleared) Timer = new Bounds(map.start.center, map.start.size).Contains(pos) ? 0f : Timer + Time.deltaTime;

        if (pos.y < map.killY) { if (Cleared) ResetRun(); else Respawn(); }

        var k = Keyboard.current;
        if (k == null) return;   // バッチモードのテストではキーボードが無い
        if (k.rKey.wasPressedThisFrame) OnResetPressed();
        if (k.digit1Key.wasPressedThisFrame) LoadMap(0);
        if (k.digit2Key.wasPressedThisFrame) LoadMap(1);
    }

    void OnGUI()
    {
        if (player == null) return;
        GUI.skin.label.fontSize = 32;
        GUI.skin.label.alignment = TextAnchor.MiddleCenter;
        float w = Screen.width, h = Screen.height;
        GUI.Label(new Rect(0, h - 60, w, 50), $"{player.HorizontalSpeed:F0} u/s");
        GUI.Label(new Rect(0, 10, w, 50), $"{Timer:F2}");
        if (Cleared) GUI.Label(new Rect(0, h / 2 - 25, w, 50), $"CLEAR {Timer:F2}");
    }
}
