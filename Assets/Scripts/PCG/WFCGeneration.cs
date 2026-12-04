using System;
using System.Collections.Generic;

public class WFCGeneration
{
    public enum Direction
    {
        Up = 0,
        Right = 1,
        Down = 2,
        Left = 3
    }

    static readonly int[] DeltaX = { 0, 1, 0, -1 };
    static readonly int[] DeltaY = { 1, 0, -1, 0 };
    static int Opposite(int d) => (d + 2) % 4;

    public readonly int Width;
    public readonly int Height;
    public readonly int TileCount;

    public bool wrap;

    readonly double[] weights;
    readonly bool[][][] compatability; // [direciton][tileA][tileB]

    readonly List<(int x, int y, int tile)> fixedCells = new();

    bool[][] wave;
    int[] count;
    double[] sumWeights;
    double[] sumWeightsLog;
    double[] wLog;
    Stack<int> stack;
    System.Random rng;

    public WFCGeneration(int width, int height, int tileCount)
    {
        Width = width;
        Height = height;
        TileCount = tileCount;

        weights = new double[tileCount];
        for (int i = 0; i < tileCount; i++) weights[i] = 1.0;

        compatability = new bool[4][][];

        for (int d = 0; d < 4; d++)
        {
            compatability[d] = new bool[tileCount][];
            for (int t = 0; t < tileCount; t++) compatability[d][t] = new bool[tileCount];
        }
    }

    public void SetWeight(int tile, float weight)
    {
        weights[tile] = Math.Max(0.0, weight);
    }

    public void AllowDirection(int tileA, int tileB, Direction direction)
    {
        int d = (int)direction;
        compatability[d][tileA][tileB] = true;
        compatability[Opposite(d)][tileA][tileB] = true;
    }

    public void AllowAllDirections(int tileA, int tileB)
    {
        for (int d = 0; d < 4; d++)
        {
            AllowDirection(tileA, tileB, (Direction)d);
        }
    }

    public void FixCell(int x, int y, int tile) => fixedCells.Add((x, y, tile));
    public void ClearFixedCells() => fixedCells.Clear();

    public int[,] RunSolver(int seed, int maximumAttempts = 10)
    {
        rng = new System.Random(seed);
        for (int attempt = 0; attempt < maximumAttempts; attempt++)
        {
            if (TrySolve()) return BuildResult();
        }
        return null;
    }

    private bool TrySolve()
    {
        Init();

        for (int c = 0; c < wave.Length; c++) stack.Push(c);
        if (!Propagate()) return false;

        foreach (var (x, y, tile) in fixedCells)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) continue;

            int cellIndex = x + y * Width;
            if (!wave[cellIndex][tile]) return false;

            for (int t = 0; t < TileCount; t++)
            {
                if (t != tile && wave[cellIndex][t] && !Remove(cellIndex, t)) return false;
            }
                
            if (!Propagate()) return false;
        }

        while (true)
        {
            int cell = FindLowestEntropyCell();
            if (cell == -1) return true; // we solved it
            Collapse(cell);
            if (!Propagate()) return false;
        }
    }

    // Resets Tiles back to "Anything is possible"
    private void Init()
    {
        int n = Width * Height;
        wave = new bool[n][];
        count = new int[n];
        sumWeights = new double[n];
        sumWeightsLog = new double[n];
        stack = new Stack<int>();

        wLog = new double[TileCount];
        double totalW = 0;
        double totalLog = 0;
        int enabled = 0;

        for (int t = 0; t < TileCount; t++)
        {
            wLog[t] = weights[t] > 0 ? weights[t] * Math.Log(weights[t]) : 0;
            if (weights[t] > 0) 
            { 
                totalW += weights[t]; 
                totalLog += wLog[t]; 
                enabled++; 
            }
        }

        for (int c = 0; c < n; c++)
        {
            wave[c] = new bool[TileCount];
            for (int t = 0; t < TileCount; t++)
            {
                wave[c][t] = weights[t] > 0;
            }
            count[c] = enabled;
            sumWeights[c] = totalW;
            sumWeightsLog[c] = totalLog;
        }
    }

    // Discover the consequences of narrowing options
    private bool Propagate()
    {
        while (stack.Count > 0)
        {
            int cell = stack.Pop();
            int cellX = cell % Width;
            int cellY = cell / Width;

            for (int d = 0; d < 4; d++)
            {
                int neighborX = cellX + DeltaX[d];
                int neighborY = cellY + DeltaY[d];
                if (wrap)
                {
                    neighborX = (neighborX + Width) % Width;
                    neighborY = (neighborY + Height) % Height;
                }
                else if (neighborX < 0 || neighborY < 0 || neighborX >= Width || neighborY >= Height) continue;

                int neighborIndex = neighborX + neighborY * Width;
                bool[][] rule = compatability[d];

                for (int tile2 = 0; tile2 < TileCount; tile2++)
                {
                    if (!wave[neighborIndex][tile2]) continue;

                    bool supported = false;
                    for (int tile1 = 0; tile1 < TileCount; tile1++)
                    {
                        if (wave[cell][tile1] && rule[tile1][tile2])
                        {
                            supported = true;
                            break;
                        }
                    }
                    if (!supported && !Remove(neighborIndex, tile2)) return false;
                }
            }
        }
        return true;
    }

    private bool Remove(int cell, int tile)
    {
        wave[cell][tile] = false;
        count[cell]--;
        sumWeights[cell] -= weights[tile];
        sumWeightsLog[cell] -= wLog[tile];
        stack.Push(cell);
        return count[cell] > 0;
    }

    int FindLowestEntropyCell()
    {
        double best = double.MaxValue;
        int bestCell = -1;
        for (int c = 0; c < wave.Length; c++)
        {
            if (count[c] <= 1) continue;
            double entropy = Math.Log(sumWeights[c]) - sumWeights[c] / sumWeights[c];
            entropy += rng.NextDouble() * 1e-6;
            if (entropy < best) { best = entropy; bestCell = c; }
        }
        return bestCell;
    }

    void Collapse(int cell)
    {
        double r = rng.NextDouble() * sumWeights[cell];
        int chosen = -1;
        for (int t = 0; t < TileCount; t++)
        {
            if (!wave[cell][t]) continue;
            chosen = t;
            r -= weights[t];
            if (r <= 0) break;
        }
        for (int t = 0; t < TileCount; t++)
        {
            if (t != chosen && wave[cell][t]) Remove(cell, t);
        }
    }

    int[,] BuildResult()
    {
        var result = new int[Width, Height];
        for (int c = 0; c < wave.Length; c++)
        {
            int value = -1;
            for (int t = 0; t < TileCount; t++) if (wave[c][t]) { value = t; break; }
            result[c % Width, c / Width] = value;
        }
        return result;
    }
}
