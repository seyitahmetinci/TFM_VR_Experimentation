using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

public abstract class Gun : MonoBehaviour
{
    public Transform bulletSpawnPoint;
    public float bulletSpeed = 10;
    public TMP_Text scoreText;
    [SerializeField] LocalizedString scoreLabel = new LocalizedString("ScoreShooting", "Score Shooting");
    string _cachedScoreLabel = "Score";

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        RefreshScoreLabel();
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    protected virtual void Update()
    {
        Puntaje();
    }

    void OnLocaleChanged(Locale _) => RefreshScoreLabel();

    void RefreshScoreLabel()
    {
        var handle = scoreLabel.GetLocalizedStringAsync();
        handle.Completed += op =>
        {
            _cachedScoreLabel = op.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(op.Result)
                ? op.Result
                : "Score";
        };
    }

    void Puntaje()
    {
        if (scoreText == null || ObjetivosManager.Instance == null)
            return;

        scoreText.text = $"{_cachedScoreLabel} {ObjetivosManager.Instance.Score}";
    }

    protected void Shoot()
    {
        Debug.Log("Shoot");
        var bullet = PoolManager.Instance.GetBullet();
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = bulletSpawnPoint.rotation;
        bullet.SetActive(true);
        bullet.GetComponent<Rigidbody>().linearVelocity = bulletSpawnPoint.forward * bulletSpeed;
    }
}
