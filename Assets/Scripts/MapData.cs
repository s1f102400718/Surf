using System.Collections.Generic;
using UnityEngine;

public enum BlockType { Ramp, Floor, Wall }

// Ramp は size=(幅, 32, 長さ) の箱を Z 軸まわり tilt 度で傾ける。回転は Euler(0, yaw, tilt)
[System.Serializable]
public class Block
{
    public BlockType type;
    public Vector3 center;
    public Vector3 size;
    public float yaw;
    public float tilt;
}

// start / goal では respawnPos・respawnYaw は未使用
[System.Serializable]
public class Checkpoint
{
    public Vector3 center;
    public Vector3 size;
    public Vector3 respawnPos;
    public float respawnYaw;
}

[System.Serializable]
public class MapData
{
    public string name;
    public Vector3 startPos;
    public float startYaw;
    public Checkpoint start;
    public Checkpoint goal;
    public List<Checkpoint> checkpoints;
    public List<Block> blocks;
    public float killY;
}
