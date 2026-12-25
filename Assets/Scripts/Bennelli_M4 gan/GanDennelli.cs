using UnityEngine;
using System.Collections;

public class Shotgun : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform muzzlePoint;

    [Header("Shotgun Settings")]
    [SerializeField] private int pellets = 8;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float range = 30f;
    [SerializeField] private float spread = 5f;
    [SerializeField] private float fireRate = 1f;

    [Header("Ammo")]
    [SerializeField] private int magazineSize = 8;
    [SerializeField] private int currentAmmo = 8;
    [SerializeField] private int reserveAmmo = 32;
    [SerializeField] private float reloadTime = 2f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip emptyClip;
    [SerializeField] private AudioClip pumpOpenClip;
    [SerializeField] private AudioClip pumpCloseClip;

    private float nextFireTime;
    private bool isReloading;

    private void Awake()
    {
        if (playerCamera == null)
        {
            PlayerMovement player = GetComponentInParent<PlayerMovement>();
            if (player != null)
                playerCamera = player.GetComponentInChildren<Camera>();
        }

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera == null)
            Debug.LogError("Shotgun: PlayerCamera not found.");

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

    private void Update()
    {
        if (isReloading || playerCamera == null)
            return;

        if (Input.GetMouseButtonDown(0))
            Shoot();

        if (Input.GetKeyDown(KeyCode.R))
            Reload();
    }

    private void Shoot()
    {
        if (playerCamera == null || Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            PlayClip(emptyClip);
            Debug.Log("No ammo. Press R to reload.");
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        PlayClip(shotClip);

        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = playerCamera.transform.forward;
            direction += playerCamera.transform.right * Random.Range(-spread, spread) / 100f;
            direction += playerCamera.transform.up * Random.Range(-spread, spread) / 100f;
            direction.Normalize();

            if (Physics.Raycast(playerCamera.transform.position, direction, out RaycastHit hit, range))
            {
                TargetHealth target = hit.collider.GetComponentInParent<TargetHealth>();
                if (target != null)
                    target.TakeDamage(damage);
            }
        }

        Debug.Log("Shot fired. Ammo: " + currentAmmo);
    }

    private void Reload()
    {
        if (isReloading || currentAmmo >= magazineSize || reserveAmmo <= 0)
            return;

        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        Debug.Log("Reloading...");

        PlayClip(pumpOpenClip);

        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        // Play shell insert sounds spaced over reload time.
        float perShell = ammoToLoad > 0 ? reloadTime / ammoToLoad : reloadTime;
        for (int i = 0; i < ammoToLoad; i++)
        {
            PlayClip(reloadClip);
            currentAmmo++;
            reserveAmmo--;
            yield return new WaitForSeconds(perShell);
        }

        PlayClip(pumpCloseClip);
        isReloading = false;
        Debug.Log("Reloaded. Ammo: " + currentAmmo);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || audioSource == null)
            return;
        audioSource.PlayOneShot(clip);
    }
}
