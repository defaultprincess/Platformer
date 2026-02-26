using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelParser : MonoBehaviour
{
    public TextAsset levelFile;
    public Transform levelRoot;

    [Header("Prefabs")]
    public GameObject rockPrefab;
    public GameObject brickPrefab;
    public GameObject questionBoxPrefab;
    public GameObject strongPrefab;
    public GameObject waterPrefab;
    public GameObject goalPrefab;
    public GameObject coinPrefab;

    [Header("Materials")]
    public Material rockMaterial;
    public Material brickMaterial;
    public Material questionMaterial;
    public Material strongMaterial;
    public Material waterMaterial;
    public Material goalMaterial;

    [Header("Player Spawn")]
    public Transform player;

    Vector3 _playerSpawn;
    bool _spawnSet;

    void Start()
    {
        LoadLevel();

        if (player != null && _spawnSet)
        {
            player.position = _playerSpawn;
            PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();
            if (respawn != null)
                respawn.SetSpawn(_playerSpawn);
        }
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
            ReloadLevel();
    }

    void LoadLevel()
    {
        _spawnSet = false;

        Stack<string> levelRows = new Stack<string>();

        foreach (string line in levelFile.text.Split('\n'))
            levelRows.Push(line);

        int row = 0;
        while (levelRows.Count > 0)
        {
            string rowString = levelRows.Pop().TrimEnd('\r');
            char[] rowChars = rowString.ToCharArray();

            for (int columnIndex = 0; columnIndex < rowChars.Length; columnIndex++)
            {
                char currentChar = rowChars[columnIndex];
                Vector3 position = new Vector3(columnIndex, row, 0f);

                switch (currentChar)
                {
                    case 'x':
                        Spawn(rockPrefab, rockMaterial, position);
                        if (!_spawnSet)
                        {
                            _playerSpawn = new Vector3(columnIndex, row + 1, 0f);
                            _spawnSet = true;
                        }
                        break;
                    case 'b':
                        SpawnWithComponent<BrickBlock>(brickPrefab, brickMaterial, position);
                        break;
                    case '?':
                        SpawnWithComponent<QuestionBlock>(questionBoxPrefab, questionMaterial, position);
                        break;
                    case 's':
                        Spawn(strongPrefab, strongMaterial, position);
                        break;
                    case 'W':
                        SpawnWithComponent<WaterHazard>(waterPrefab, waterMaterial, position);
                        break;
                    case 'G':
                        SpawnWithComponent<GoalTrigger>(goalPrefab, goalMaterial, position);
                        break;
                    case 'C':
                        SpawnCoin(position);
                        break;
                }
            }

            row++;
        }
    }

    void Spawn(GameObject prefab, Material mat, Vector3 position)
    {
        if (prefab == null) return;
        GameObject block = Instantiate(prefab, position, Quaternion.identity, levelRoot);
        ApplyMaterial(block, mat);
    }

    void SpawnWithComponent<T>(GameObject prefab, Material mat, Vector3 position) where T : Component
    {
        if (prefab == null) return;
        GameObject block = Instantiate(prefab, position, Quaternion.identity, levelRoot);
        if (block.GetComponent<T>() == null)
            block.AddComponent<T>();
        ApplyMaterial(block, mat);
    }

    void SpawnCoin(Vector3 position)
    {
        if (coinPrefab == null) return;
        GameObject coin = Instantiate(coinPrefab, position + Vector3.up * 0.5f, Quaternion.identity, levelRoot);
        if (coin.GetComponent<CoinPickup>() == null)
            coin.AddComponent<CoinPickup>();
    }

    void ApplyMaterial(GameObject block, Material mat)
    {
        if (mat == null) return;
        Renderer rend = block.GetComponent<Renderer>();
        if (rend != null) rend.material = mat;
    }

    void ReloadLevel()
    {
        foreach (Transform child in levelRoot)
            Destroy(child.gameObject);

        LoadLevel();

        if (player != null && _spawnSet)
        {
            player.position = _playerSpawn;
            PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();
            if (respawn != null)
                respawn.SetSpawn(_playerSpawn);
        }
    }
}