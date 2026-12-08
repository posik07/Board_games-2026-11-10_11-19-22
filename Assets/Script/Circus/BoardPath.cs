using UnityEngine;
using TMPro;

public enum TileType { Normal, Good, Bad, Start, Finish }

public class BoardPath : MonoBehaviour
{
    [Header("Путь")]
    public int gridSize = 7;          // 7x7 по краю = 24 клетки
    public float spacing = 1.4f;
    public float tileSize = 1.2f;
    public float surfaceY = 0.45f;    // верх Board: 0.2 + 0.5/2
    public float characterYOffset = 0.1f;

    [Header("Особые клетки")]
    public int[] goodTiles = { 4, 9, 14, 19 };
    public int[] badTiles = { 6, 11, 17, 21 };
    public int goodBonus = 3;
    public int badPenalty = 3;

    const float TileHeight = 0.04f;

    // Материал клеток. Лежит в Assets/Resources/TileMaterial.mat (URP Lit), поэтому его шейдер
    // попадает в build. Раньше клетки брали стандартный материал примитива, у которого в build
    // шейдер отсутствовал -> лиловые клетки.
    static Material baseTileMaterial;

    static Material CreateTileMaterial(Color color)
    {
        if (baseTileMaterial == null)
            baseTileMaterial = Resources.Load<Material>("TileMaterial");

        Material m;
        if (baseTileMaterial != null)
        {
            m = new Material(baseTileMaterial);
        }
        else
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            if (s == null) s = Shader.Find("Sprites/Default");
            m = new Material(s);
        }
        m.color = color;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        return m;
    }

    Vector3[] positions;
    TileType[] types;
    public int TileCount => positions.Length;

    void Awake()
    {
        Build();
    }

    void Build()
    {
        // порядок клеток по краю квадрата
        var cells = new System.Collections.Generic.List<Vector2Int>();
        int n = gridSize;
        for (int x = 0; x < n; x++) cells.Add(new Vector2Int(x, 0));
        for (int z = 1; z < n; z++) cells.Add(new Vector2Int(n - 1, z));
        for (int x = n - 2; x >= 0; x--) cells.Add(new Vector2Int(x, n - 1));
        for (int z = n - 2; z >= 1; z--) cells.Add(new Vector2Int(0, z));

        positions = new Vector3[cells.Count];
        types = new TileType[cells.Count];
        Transform parent = new GameObject("Tiles").transform;
        float half = (n - 1) / 2f;

        for (int i = 0; i < cells.Count; i++)
        {
            positions[i] = new Vector3(
                (cells[i].x - half) * spacing,
                surfaceY + TileHeight + characterYOffset,
                (cells[i].y - half) * spacing);

            types[i] = TileType.Normal;
            if (System.Array.IndexOf(goodTiles, i) >= 0) types[i] = TileType.Good;
            if (System.Array.IndexOf(badTiles, i) >= 0) types[i] = TileType.Bad;
        }
        types[0] = TileType.Start;
        types[cells.Count - 1] = TileType.Finish;

        for (int i = 0; i < cells.Count; i++)
            CreateTileVisual(i, parent);
    }

    void CreateTileVisual(int i, Transform parent)
    {
        GameObject root = new GameObject("Tile_" + i);
        root.transform.SetParent(parent, false);
        root.transform.position = new Vector3(positions[i].x, surfaceY, positions[i].z);

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(cube.GetComponent<Collider>());   // чтобы не мешал кубику
        cube.transform.SetParent(root.transform, false);
        cube.transform.localPosition = new Vector3(0, TileHeight / 2f, 0);
        cube.transform.localScale = new Vector3(tileSize, TileHeight, tileSize);

        Color color; string label = "";
        switch (types[i])
        {
            case TileType.Good: color = new Color(0.3f, 0.8f, 0.35f); label = "+" + goodBonus; break;
            case TileType.Bad: color = new Color(0.85f, 0.25f, 0.25f); label = "-" + badPenalty; break;
            case TileType.Start: color = new Color(0.3f, 0.5f, 0.9f); label = "START"; break;
            case TileType.Finish: color = new Color(1f, 0.82f, 0.2f); label = "FINISH"; break;
            default: color = new Color(0.85f, 0.85f, 0.9f); break;
        }
        cube.GetComponent<Renderer>().sharedMaterial = CreateTileMaterial(color);

        if (label != "")
        {
            try
            {
                GameObject lg = new GameObject("Label");
                lg.transform.SetParent(root.transform, false);
                lg.transform.localPosition = new Vector3(0, TileHeight + 0.01f, 0);
                lg.transform.localRotation = Quaternion.Euler(90, 0, 0);
                var tmp = lg.AddComponent<TextMeshPro>();
                tmp.text = label;
                tmp.fontSize = 4;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.black;
                tmp.rectTransform.sizeDelta = new Vector2(tileSize, tileSize);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("BoardPath: подпись клетки не создана: " + e.Message);
            }
        }
    }

    public TileType GetTileType(int tile) => types[Mathf.Clamp(tile, 0, TileCount - 1)];

    // slot = номер игрока, чтобы фигуры на одной клетке не слипались
    public Vector3 GetPlayerPosition(int tile, int slot)
    {
        Vector3 p = positions[Mathf.Clamp(tile, 0, TileCount - 1)];
        p.x += ((slot % 3) - 1) * 0.28f;
        p.z += (slot / 3) * 0.28f - 0.1f;
        return p;
    }
}