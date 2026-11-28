using UnityEngine;
public class ShotEffects : MonoBehaviour
{
    private Gun[] guns;

    private void Awake()
    {
        guns = GetComponents<Gun>();
    }

    private void OnEnable()
    {
        foreach (var gun in guns) gun.Fired += PlayEffects;
    }

    private void OnDisable()
    {
        foreach (var gun in guns) gun.Fired -= PlayEffects;
    }

    private void PlayEffects()
    {
        Debug.Log("Shot effects");
    }
}