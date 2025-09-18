using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Base Speed")]
    public float baseSpeed = 1f;                       // 오브젝트 자체 기본 속도
    [Range(0.2f, 3f)] public float stageMul = 1.2f;    // ↖ 스테이지 배율 위에 추가 가중치 (기본 1.2로 빨라짐)
    public bool useRageBoostForEnemyOrMissile = false; // 적/미사일이면 체크

    void Update()
    {
        float mult = 1f;

        if (GameData.Instance)
        {
            // 스테이지 배율이 전체 속도의 기반
            mult *= GameData.Instance.GetStageSpeedMult();

            // 적/미사일만 분노 배율 추가
            if (useRageBoostForEnemyOrMissile)
                mult *= GameData.Instance.GetRageEnemyMissileSpeedMult();
        }

        // stageMul 로 개별 프리팹 미세조정 가능
        float speed = baseSpeed * stageMul * mult;

        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}
