using System;
using System.Collections.Generic;
using UnityEngine;

public class WFCRegionGeneration : MonoBehaviour
{
    [Serializable]
    public class TileRule
    {
        public string name = "Tile";
        [Min(0)] public float weight = 1f;
        public bool canTouchSelf = true;
        public List<int> canTouch = new List<int>();
        public Color gizmoColor = Color.white;
    }

     [Header("Grid")]
    public int width = 30;
    public int height = 30;
    public bool wrap = false;
 
    [Header("Seed")]
    public bool randomSeed = true;
    public int seed = 12345;
    [Min(1)] public int maxAttempts = 20;
 
    [Header("Tiles")]
    public List<TileRule> tiles = new List<TileRule>();
 
    [Header("Spawning")]
    public List<GameObject> prefabs = new List<GameObject>();
    public float cellSize = 1f;
    public bool centerOnTransform = true;
    public Vector3 offset = Vector3.zero;
    public bool generateOnStart = true;
    public bool drawGizmos = true;
 
    public int[,] Grid { get; private set; }
    public int LastSeed { get; private set; }
 
    public int GetTile(int x, int y) => Grid[x, y];

    public T Pick<T>(IList<T> list, int x, int y) => list[Grid[x, y]];

    int GridWidth => Grid != null ? Grid.GetLength(0) : width;
    int GridHeight => Grid != null ? Grid.GetLength(1) : height;
 
    public Vector3 GridOrigin
    {
        get
        {
            Vector3 origin = transform.position + offset;
            if (centerOnTransform)
                origin -= new Vector3((GridWidth - 1) * cellSize * 0.5f, (GridHeight - 1) * cellSize * 0.5f, 0f);
            return origin;
        }
    }

    public Vector3 CellToWorld(int x, int y) =>
        GridOrigin + new Vector3(x * cellSize, y * cellSize, 0f);
 
    public bool TryGetCell(Vector3 worldPos, out Vector2Int cell)
    {
        Vector3 local = worldPos - GridOrigin;
        cell = new Vector2Int(
            Mathf.RoundToInt(local.x / cellSize),
            Mathf.RoundToInt(local.y / cellSize));
 
        int w = Grid != null ? Grid.GetLength(0) : width;
        int h = Grid != null ? Grid.GetLength(1) : height;
        return cell.x >= 0 && cell.y >= 0 && cell.x < w && cell.y < h;
    }
 
    public bool TryGetTileAt(Vector3 worldPos, out int tile)
    {
        tile = -1;
        if (Grid == null || !TryGetCell(worldPos, out var cell)) return false;
        tile = Grid[cell.x, cell.y];
        return true;
    }
 
    public bool TryPickAt<T>(IList<T> list, Vector3 worldPos, out T item)
    {
        item = default;
        if (!TryGetTileAt(worldPos, out int tile) || tile >= list.Count) return false;
        item = list[tile];
        return true;
    }
 
    void Start()
    {
        if (generateOnStart && Generate()) Spawn();
    }
 
    [ContextMenu("Generate")]
    public bool Generate()
    {
        if (tiles.Count == 0) { Debug.LogWarning("WFC: no tiles defined."); return false; }
 
        var wfc = new WFCGeneration(width, height, tiles.Count) { wrap = wrap };
 
        for (int i = 0; i < tiles.Count; i++)
        {
            wfc.SetWeight(i, tiles[i].weight);
            if (tiles[i].canTouchSelf) wfc.AllowAllDirections(i, i);
            foreach (int other in tiles[i].canTouch)
            {
                if (other < 0 || other >= tiles.Count) { Debug.LogWarning($"WFC: tile {i} lists invalid neighbor {other}."); continue; }
                wfc.AllowAllDirections(i, other);
            }
        }
 
        LastSeed = randomSeed ? UnityEngine.Random.Range(int.MinValue, int.MaxValue) : seed;
        Grid = wfc.RunSolver(LastSeed, maxAttempts);
 
        if (Grid == null)
        {
            Debug.LogWarning("WFC: failed to find a solution. Loosen the neighbor rules or raise maxAttempts.");
            return false;
        }
        return true;
    }
 
    [ContextMenu("Generate And Spawn")]
    public void GenerateAndSpawn()
    {
        if (Generate()) Spawn();
    }
 
    public void Spawn()
    {
        if (Grid == null || prefabs.Count == 0) return;
        Clear();
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            int index = Grid[x, y];
            if (index >= prefabs.Count || prefabs[index] == null) continue;
            var pos = CellToWorld(x, y);
            var go = Instantiate(prefabs[index], pos, Quaternion.identity, transform);
            go.name = $"{prefabs[index].name} ({x},{y})";
        }
    }
 
    [ContextMenu("Clear Spawned")]
    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
    }
 
    void OnDrawGizmos()
    {
        if (!drawGizmos || Grid == null) return;
        for (int x = 0; x < Grid.GetLength(0); x++)
        for (int y = 0; y < Grid.GetLength(1); y++)
        {
            int index = Grid[x, y];
            Gizmos.color = index < tiles.Count ? tiles[index].gizmoColor : Color.magenta;
            var pos = CellToWorld(x, y);
            Gizmos.DrawCube(pos, new Vector3(cellSize, cellSize, 0) * 0.95f);
        }
    }
}

