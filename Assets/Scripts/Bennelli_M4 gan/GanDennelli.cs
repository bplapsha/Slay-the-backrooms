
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
    [SerializeField] private AudioSource shotSound;

    private float nextFireTime;
    private bool isReloading;

    private void Awake()
    {
        // Автоматически ищем камеру внутри Player
        if (playerCamera == null)
        {
            PlayerMovement player = GetComponentInParent<PlayerMovement>();

            if (player != null)
            {
                playerCamera = player.GetComponentInChildren<Camera>();
            }
        }

        // Дополнительная попытка найти MainCamera
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogError(
                "Shotgun: Камера не найдена! Проверь PlayerCamera."
            );
        }
    }

    private void Update()
    {
        if (isReloading)
            return;

        if (playerCamera == null)
            return;

        if (Input.GetMouseButtonDown(0))
            Shoot();

        if (Input.GetKeyDown(KeyCode.R))
            Reload();
    }

    private void Shoot()
    {
        if (playerCamera == null)
            return;

        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            Debug.Log("Нет патронов! Нажми R для перезарядки.");
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        // Эффект выстрела
        if (muzzleFlash != null)
            muzzleFlash.Play();

        // Звук выстрела
        if (shotSound != null)
            shotSound.Play();

        // Выпускаем дробь
        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = playerCamera.transform.forward;

            direction += playerCamera.transform.right *
                         Random.Range(-spread, spread) / 100f;

            direction += playerCamera.transform.up *
                         Random.Range(-spread, spread) / 100f;

            direction.Normalize();

            if (Physics.Raycast(
                playerCamera.transform.position,
                direction,
                out RaycastHit hit,
                range))
            {
                TargetHealth target =
                    hit.collider.GetComponentInParent<TargetHealth>();

                if (target != null)
                {
                    target.TakeDamage(damage);
                }
            }
        }

        Debug.Log("Выстрел! Патронов: " + currentAmmo);
    }

    private void Reload()
    {
        if (currentAmmo >= magazineSize || reserveAmmo <= 0)
            return;

        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        Debug.Log("Перезарядка...");

        yield return new WaitForSeconds(reloadTime);

        int neededAmmo = magazineSize - currentAmmo;

        int ammoToLoad = Mathf.Min(
            neededAmmo,
            reserveAmmo
        );

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;

        Debug.Log(
            "Перезаряжено! Патронов: " + currentAmmo
        );
    }
}
