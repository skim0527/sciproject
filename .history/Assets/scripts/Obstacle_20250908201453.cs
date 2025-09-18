using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null && !player.IsRageModeActive())
        {
            player.TakeDamage(1); // 분노 아닐 때만 데미지
        }
    }
}
