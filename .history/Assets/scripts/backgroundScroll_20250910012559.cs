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
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        // 분노는 배경엔 영향 없음 (원하면 * GetRageEnemyMissileSpeedMult() 추가)
        Vector2 ofs = mr.material.mainTextureOffset;
        ofs.x += baseScrollSpeed * mult * Time.deltaTime;
        mr.material.mainTextureOffset = ofs;
    }
}
