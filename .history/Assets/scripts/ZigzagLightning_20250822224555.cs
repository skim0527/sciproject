using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(EdgeCollider2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Shape")]
    public float maxDistance = 12f;     // 바닥까지 최대 거리
    public int   segments    = 10;      // 지그재그 분할
    public float amplitude   = 0.2f;    // 지그재그 흔들림

    [Header("VFX/Material (LineRenderer)")]
    public Material lightningMat;       // Unlit/Transparent 또는 Additive
    public float tilePerUnit = 2f;      // 1유닛당 텍스처 반복 수

    [Header("Damage/Timing")]
    public float life   = 0.15f;        // 유지 시간
    public int   damage = 999;          // 닿으면 즉사 취지
    public LayerMask groundMask;        // 바닥 레이어
    public LayerMask enemyMask;         // (선택) 적 레이어

    private LineRenderer lr;
    private EdgeCollider2D edge;

    void Awake()
    {
        lr   = GetComponent<LineRenderer>();
        edge = GetComponent<EdgeCollider2D>();
        if (lightningMat) lr.material = lightningMat;

        // 라인 기본 설정(없으면 보기 안 좋을 수 있음)
        lr.textureMode = LineTextureMode.Tile;
        lr.alignment   = LineAlignment.View;
        lr.numCornerVertices = 4;
        lr.numCapVertices    = 4;
    }

    /// <summary>
    /// origin에서 dir 방향으로 쏴서 바닥과 닿는 지점까지 지그재그 라인을 만든다.
    /// </summary>
    public void Fire(Vector2 origin, Vector2 dir)
    {
        // 1) 바닥 히트 지점 계산
        var hit = Physics2D.Raycast(origin, dir.normalized, maxDistance, groundMask);
        Vector2 end = hit ? hit.point : origin + dir.normalized * maxDistance;

        // 2) 지그재그 포인트 생성
        Vector3[] pts = BuildZigzag(origin, end, segments, amplitude);

        // 3) LineRenderer에 세팅
        lr.positionCount = pts.Length;
        for (int i = 0; i < pts.Length; i++) lr.SetPosition(i, pts[i]);

        // 4) 길이에 맞춰 텍스처 타일 조절
        ApplyTiling(pts);

        // 5) EdgeCollider2D 세팅(데미지용)
        var pts2D = new List<Vector2>(pts.Length);
        for (int i = 0; i < pts.Length; i++) pts2D.Add(pts[i]);
        edge.isTrigger = true;
        edge.SetPoints(pts2D);

        // 6) 한 프레임 뒤 맞닿은 적 처리(Overlap)
        StartCoroutine(DoDamageOnce());

        // 7) 수명 끝에 파괴
        Destroy(gameObject, life);
    }

    // --- Helpers ---

    private Vector3[] BuildZigzag(Vector2 start, Vector2 end, int seg, float amp)
    {
        if (seg < 1) seg = 1;
        Vector3[] arr = new Vector3[seg + 1];
        arr[0]   = start;
        arr[seg] = end;

        Vector2 main = (end - start);
        Vector2 nrm  = new Vector2(-main.y, main.x).normalized; // 주 벡터에 수직(좌우 흔들림)

        for (int i = 1; i < seg; i++)
        {
            float t = i / (float)seg;
            Vector2 p = Vector2.Lerp(start, end, t);
            float s = ((i % 2) == 0) ? 1f : -1f; // 좌우 번갈아
            p += nrm * s * amp;
            arr[i] = p;
        }
        return arr;
    }

    private void ApplyTiling(Vector3[] pts)
    {
        if (!lr.material) return;

        float length = 0f;
        for (int i = 1; i < pts.Length; i++)
            length += Vector2.Distance(pts[i - 1], pts[i]);

        // 길이에 비례하여 x축 타일 반복
        lr.material.mainTextureScale = new Vector2(length * tilePerUnit, 1f);
        // (옵션) 스크롤 효과:
        // var ofs = lr.material.mainTextureOffset;
        // ofs.x += Time.deltaTime * 2f;
        // lr.material.mainTextureOffset = ofs;
    }

    private IEnumerator DoDamageOnce()
    {
        // 한 프레임 기다렸다가 Overlap 체크(콜라이더 업데이트 반영)
        yield return null;

        // 간단 오버랩: 트리거와 겹치는 콜라이더 모으기
        var hits = new List<Collider2D>();
        var filter = new ContactFilter2D { useTriggers = true, useLayerMask = false, useDepth = false };
        int count = edge.OverlapCollider(filter, hits);

        for (int i = 0; i < count; i++)
        {
            var c = hits[i];
            if (c.CompareTag("Enemy") || ((enemyMask.value & (1 << c.gameObject.layer)) != 0))
            {
                // 닿으면 무조건 적 처리
                c.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
                // 필요하면 즉시 파괴하거나, 관통시키려면 유지
            }
        }
    }
}
