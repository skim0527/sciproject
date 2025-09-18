// ZigzagLightning.cs
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer)), RequireComponent(typeof(EdgeCollider2D))]
public class ZigzagLightning : MonoBehaviour
{
    public float maxDistance = 12f;     // 레이 최대 거리
    public int   segments = 10;         // 지그재그 분할 수
    public float amplitude = 0.2f;      // 좌우 흔들림
    public float life = 0.15f;          // 유지 시간
    public int damage = 1;
    public LayerMask groundMask;        // 바닥 레이어

    private LineRenderer lr;
    private EdgeCollider2D edge;
    public Material lightningMat;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        edge = GetComponent<EdgeCollider2D>();
    }

    public void Fire(Vector2 origin, Vector2 dir)
    {
        // 지면 충돌점 찾기
        var hit = Physics2D.Raycast(origin, dir.normalized, maxDistance, groundMask);
        Vector2 end = hit ? hit.point : origin + dir.normalized * maxDistance;

        // 지그재그 포인트 생성
        lr.positionCount = pts.Length;
        for (int i = 0; i < pts.Length; i++) lr.SetPosition(i, pts[i]);

        // ★ 길이에 맞게 타일 스케일
        float length = 0f;
        for (int i = 1; i < pts.Length; i++) length += Vector2.Distance(pts[i-1], pts[i]);

        if (lightningMat)
        {
            // x 방향으로 타일 반복 (텍스처가 가로줄 패턴이라고 가정)
            // 1유닛당 반복 횟수를 조절하려면 tilePerUnit 계수 추가
            float tilePerUnit = 2f; // 취향대로
            Vector2 tiling = new Vector2(length * tilePerUnit, 1f);
            lr.material = lightningMat;
            lr.material.mainTextureScale = tiling;
        }

        
        // EdgeCollider2D에 세팅(2D 포인트)
        var pts2D = new Vector2[pts.Length];
        for (int i = 0; i < pts.Length; i++) pts2D[i] = pts[i];
        edge.SetPoints(new List<Vector2>(pts2D));

        // 짧게 데미지 적용 후 파괴
        edge.isTrigger = true;
        StartCoroutine(DoDamageOnce());
        Destroy(gameObject, life);
    }

    Vector3[] BuildZigzag(Vector2 start, Vector2 end, int seg, float amp)
    {
        Vector3[] arr = new Vector3[seg + 1];
        arr[0] = start;
        arr[seg] = end;

        Vector2 main = (end - start);
        Vector2 nrm  = new Vector2(-main.y, main.x).normalized; // 주 벡터에 수직(좌우 흔들림)

        for (int i = 1; i < seg; i++)
        {
            float t = i / (float)seg;
            Vector2 p = Vector2.Lerp(start, end, t);
            // 지그재그: i 짝/홀에 따라 좌우 번갈아
            float s = ((i % 2) == 0) ? 1f : -1f;
            p += nrm * s * amp;
            arr[i] = p;
        }
        return arr;
    }

    System.Collections.IEnumerator DoDamageOnce()
    {
        // EdgeCollider로 한 프레임 적 관통 감지
        yield return null;
        var hits = new List<Collider2D>();
        var filter = new ContactFilter2D { useTriggers = true, useLayerMask = false, useDepth = false };
        int count = edge.Overlap(filter, hits);
        for (int i = 0; i < count; i++)
        {
            var c = hits[i];
            if (c.CompareTag("Enemy"))
                c.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
