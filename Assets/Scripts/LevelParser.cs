using UnityEngine;

public class LevelParser : MonoBehaviour
{
    [Header("Level Data")]
    public TextAsset levelFile;

    [Header("Block Prefabs")]
    public GameObject rockPrefab;
    public GameObject brickPrefab;
    public GameObject questionPrefab;

    [Header("Materials")]
    public Material rockMaterial;
    public Material brickMaterial;
    public Material questionMaterial;

    [Header("Settings")]
    public float blockSize = 1f;

    [Header("Player Spawn")]
    public Transform player;
    public int spawnColumn = 3;

    Vector3 _playerSpawn;
    bool _spawnSet;

    void Start()
    {
        if (levelFile == null)
        {
            Debug.LogError("LevelParser: No level file assigned.");
            return;
        }
        ParseLevel(levelFile.text);

        if (player != null && _spawnSet)
            player.position = _playerSpawn;
    }

    void ParseLevel(string levelText)
    {
        string[] rows = levelText.Split('\n');
        int totalRows = rows.Length;

        for (int row = 0; row < totalRows; row++)
        {
            string line = rows[row].TrimEnd('\r');
            int groundRow = totalRows - 1 - row;

            for (int col = 0; col < line.Length; col++)
            {
                char tile = line[col];
                Vector3 position = new Vector3(col * blockSize, groundRow * blockSize, 0f);

                switch (tile)
                {
                    case 'R':
                        SpawnBlock(rockPrefab, rockMaterial, position);
                        if (!_spawnSet && col == spawnColumn)
                        {
                            _playerSpawn = new Vector3(col * blockSize, (groundRow + 1) * blockSize, 0f);
                            _spawnSet = true;
                        }
                        break;
                    case 'B':
                        SpawnBlock<BrickBlock>(brickPrefab, brickMaterial, position);
                        break;
                    case '?':
                        SpawnBlock<QuestionBlock>(questionPrefab, questionMaterial, position);
                        break;
                }
            }
        }
    }

    void SpawnBlock<T>(GameObject prefab, Material mat, Vector3 position) where T : Component
    {
        if (prefab == null)
            return;

        GameObject block = Instantiate(prefab, position, Quaternion.identity, transform);

        if (block.GetComponent<T>() == null)
            block.AddComponent<T>();

        ApplyMaterial(block, mat);
    }

    void SpawnBlock(GameObject prefab, Material mat, Vector3 position)
    {
        if (prefab == null)
            return;

        GameObject block = Instantiate(prefab, position, Quaternion.identity, transform);
        ApplyMaterial(block, mat);
    }

    void ApplyMaterial(GameObject block, Material mat)
    {
        if (mat == null) return;
        Renderer rend = block.GetComponent<Renderer>();
        if (rend != null) rend.material = mat;
    }
}