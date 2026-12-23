using UnityEngine;

/// <summary>Makes a flame move a little, as if the fire were alive. Only the size changes: the light itself is baked.</summary>
public class TorchFlicker : MonoBehaviour
{
    const float Speed = 2.5f;
    const float Amount = 0.18f;

    Vector3 baseScale;
    float offset;

    void Awake()
    {
        baseScale = transform.localScale;
        // Every flame moves in its own way
        offset = Random.value * 100f;
    }

    void Update()
    {
        float tall = 1f + (Mathf.PerlinNoise(Time.time * Speed, offset) - 0.5f) * 2f * Amount;
        float wide = 1f + (Mathf.PerlinNoise(Time.time * Speed, offset + 50f) - 0.5f) * Amount;
        transform.localScale = new Vector3(baseScale.x * wide, baseScale.y * tall, baseScale.z * wide);
    }
}
