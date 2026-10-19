using UnityEngine;

public static class MapBuilder
{
    public static GameObject Build(MapData map)
    {
        var old = GameObject.Find("Map");
        if (old != null)
        {
            if (Application.isPlaying)
            {
                old.name = "Map (old)"; // Destroy は遅延されるので先に名前を変える
                Object.Destroy(old);
            }
            else Object.DestroyImmediate(old);
        }

        var root = new GameObject("Map");
        var physMat = PlayerFactory.FrictionlessMaterial();
        for (int i = 0; i < map.blocks.Count; i++)
        {
            var b = map.blocks[i];
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"{b.type}{i}";
            go.transform.SetParent(root.transform, false);
            go.transform.SetPositionAndRotation(b.center, Quaternion.Euler(0, b.yaw, b.tilt));
            go.transform.localScale = b.size;
            go.GetComponent<Collider>().sharedMaterial = physMat;
            go.GetComponent<MeshRenderer>().sharedMaterial = Colored(b.type == BlockType.Ramp ? Color.red : b.type == BlockType.Floor ? Color.gray : Color.white);
        }

        MakeZone(root, "Start", ZoneKind.Start, map.start);
        for (int i = 0; i < map.checkpoints.Count; i++) MakeZone(root, $"Checkpoint{i}", ZoneKind.Checkpoint, map.checkpoints[i]);
        MakeZone(root, "Goal", ZoneKind.Goal, map.goal);
        return root;
    }

    static void MakeZone(GameObject root, string name, ZoneKind kind, Checkpoint data)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        go.transform.position = data.center;
        var box = go.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = data.size;
        var zone = go.AddComponent<Zone>();
        zone.kind = kind;
        zone.data = data;
    }

    static Material Colored(Color c)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        return new Material(shader) { color = c };
    }
}
