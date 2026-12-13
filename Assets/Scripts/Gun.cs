using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Info")]
    public string gunName = "HG";

    [Header("Fire")]
    public GameObject bulletPrefab;
    public float fireRate = 0.4f;
    public bool isAutomatic = false;

    [Header("Spread")]
    public float bulletSpread = 5f;
    public float bulletSpreadMultiplier = 2f;

    [Header("Ammo")]
    public int magSize = 17;
    public int maxMags = 0;
    public bool infiniteMags = true;
    public float reloadTime = 1f;

    [Header("Runtime (lihat saja, jangan diisi)")]
    public int currentAmmo;
    public int currentMags;
    float reloadTimer = 0f;

    public bool IsReloading => reloadTimer > 0f;
    public float ReloadProgress => IsReloading ? 1f - (reloadTimer / reloadTime) : 0f;

    [Header("Sound")]
    public AudioClip shootSfx;
    public AudioClip reloadSfx;
    public AudioClip emptySfx;
    [Range(0f, 1f)] public float shootVolume = 0.5f;
    public float minPitch = 0.9f;
    public float maxPitch = 1.1f;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        currentAmmo = magSize;
        currentMags = maxMags;
    }

    void Update()
    {
        if (reloadTimer > 0f)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f) FinishReload();
        }
    }

    void OnDisable()
    {
        reloadTimer = 0f;
    }

    public bool CanShoot()
    {
        return !IsReloading && currentAmmo > 0;
    }

    public void UseAmmo()
    {
        currentAmmo--;
    }

    public void StartReload()
    {
        if (IsReloading) return;
        if (currentAmmo == magSize) return;
        if (!infiniteMags && currentMags <= 0) return;

        reloadTimer = reloadTime;
        PlaySfx(reloadSfx, false);
    }

    void FinishReload()
    {
        reloadTimer = 0f;
        currentAmmo = magSize;
        if (!infiniteMags) currentMags--;
    }

    // ===== Sound =====
    public void PlayShootSound() { PlaySfx(shootSfx, true); }
    public void PlayEmptySound() { PlaySfx(emptySfx, false); }

    void PlaySfx(AudioClip clip, bool randomPitch)
    {
        if (audioSource == null || clip == null) return;

        audioSource.pitch = randomPitch ? Random.Range(minPitch, maxPitch) : 1f;
        audioSource.PlayOneShot(clip, shootVolume);
    }
}