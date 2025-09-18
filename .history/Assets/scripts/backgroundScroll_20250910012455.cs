using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("Settings")]
    public float baseScroll = 0.12f;                   // 배경 자체 스크롤 기본치 (이 값을 올리면 전체적으로 빨라짐)
    [Range(0.2f, 1.5f)] public float stageFactor = 0.8f; // 스테이지 배율 반영 강도 (배경은 너무 빨라지지 않게 0.8)

    [Header("References")]
    public MeshRenderer meshRenderer;

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;

        // 배경은 스테이지 배율을 살짝만 반영
        float speed = baseScroll * (1f + (mult - 1f) * stageFactor);

        // 스크롤
        var off = meshRenderer.material.mainTextureOffset;
        off.x += speed * Time.deltaTime;
        meshRenderer.material.mainTextureOffset = off;
    }
}
