using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class BackgroundScroller : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("베이스 스크롤 속도(px/sec)")]
    public float baseScrollSpeed = 0.2f;

    MeshRenderer mr;

    void Awake() => mr = GetComponent<MeshRenderer>();

    void Update()
    {
        // 🚫 stageSpeedMult 영향 제거 → 항상 일정 속도
        Vector2 ofs = mr.material.mainTextureOffset;
        ofs.x += baseScrollSpeed * Time.deltaTime;
        mr.material.mainTextureOffset = ofs;
    }
}
