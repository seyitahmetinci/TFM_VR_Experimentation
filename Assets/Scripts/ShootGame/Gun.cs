using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

public abstract class Gun : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    private const int PoolSize = 20;
    private BulletPool pool;

    public Transform bulletSpawnPoint;
    public float bulletSpeed = 10;
    public TMP_Text scoreText;
    [SerializeField] LocalizedString scoreLabel = new LocalizedString("ScoreShooting", "Score Shooting");
    string _cachedScoreLabel = "Score";

    void Awake()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning($"No bullet assigned on {name}, so this gun cannot fire.");
            return;
        }

        pool = new BulletPool(bulletPrefab, PoolSize);
    }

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
        if (pool == null) return;

        Debug.Log("Shoot");
        var bullet = pool.Get();
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = bulletSpawnPoint.rotation;
        bullet.SetActive(true);
        bullet.GetComponent<Rigidbody>().linearVelocity = bulletSpawnPoint.forward * bulletSpeed;
    }
}
