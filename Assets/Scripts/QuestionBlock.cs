using UnityEngine;

public class QuestionBlock : MonoBehaviour
{
    [Header("Materials")]
    public Material activeMaterial;
    public Material exhaustedMaterial;

    [Header("Animation")]
    public bool animateTiles = true;
    public float frameRate = 4f;
    public int totalFrames = 4;
    public int tilesPerRow = 4;

    public bool IsExhausted { get; private set; }

    Renderer _renderer;
    float _frameTimer;
    int _currentFrame;

    void Start()
    {
        _renderer = GetComponent<Renderer>();

        if (activeMaterial != null)
            _renderer.material = activeMaterial;
    }

    void Update()
    {
        if (IsExhausted || !animateTiles)
            return;

        _frameTimer += Time.deltaTime;
        if (_frameTimer >= 1f / frameRate)
        {
            _frameTimer = 0f;
            _currentFrame = (_currentFrame + 1) % totalFrames;
            ApplyTileOffset(_currentFrame);
        }
    }

    void ApplyTileOffset(int frame)
    {
        if (_renderer == null)
            return;

        float tileSize = 1f / tilesPerRow;
        int col = frame % tilesPerRow;
        int row = frame / tilesPerRow;

        Vector2 offset = new Vector2(col * tileSize, 1f - (row + 1) * tileSize);
        Vector2 tiling = new Vector2(tileSize, tileSize);

        _renderer.material.SetTextureOffset("_MainTex", offset);
        _renderer.material.SetTextureScale("_MainTex", tiling);
    }

    public void OnHit()
    {
        IsExhausted = true;

        if (exhaustedMaterial != null)
            _renderer.material = exhaustedMaterial;
    }
}
