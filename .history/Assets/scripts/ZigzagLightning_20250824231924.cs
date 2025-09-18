using UnityEngine;

public class ZigzagLightning : MonoBehaviour
{
    public Sprite[] lightningFrames; // Inspector에 스프라이트 2장 넣기
    public float frameRate = 0.15f;   // 0.1초마다 전환

    private SpriteRenderer sr;
    private int currentFrame = 0;
    private float timer = 0f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % lightningFrames.Length;
            sr.sprite = lightningFrames[currentFrame];
        }
    }
}
