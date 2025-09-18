using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("Settings")]
    public float scrollSpeed = 0.3f; // 기본값 낮춤

    [Header("References")]
    public MeshRenderer meshRenderer;

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetBackgroundSpeedMult() : 1f;
        var offs = meshRenderer.material.mainTextureOffset;
        offs.x += scrollSpeed * mult * Time.deltaTime;
        meshRenderer.material.mainTextureOffset = offs;
    }
}
