using UnityEngine;

public class CH2Weapon : MonoBehaviour
{
    public Camera aimCamera;
    public float damage = 34f, range = 120f, fireRate = .12f;
    public int magazineSize = 30, reserveAmmo = 120;
    public LayerMask hitMask = ~0;
    public int AmmoInMagazine { get; private set; }
    public bool IsReloading { get; private set; }
    float nextShot;
    void Awake() { if (!aimCamera) aimCamera = GetComponentInParent<Camera>(); AmmoInMagazine = magazineSize; }
    void Update()
    {
        if (Input.GetMouseButton(0)) TryFire();
        if (Input.GetKeyDown(KeyCode.R)) Reload();
    }
    public void TryFire()
    {
        if (Time.time < nextShot || IsReloading || AmmoInMagazine <= 0 || !aimCamera) return;
        nextShot = Time.time + fireRate;
        AmmoInMagazine--;
        if (Physics.Raycast(aimCamera.transform.position, aimCamera.transform.forward, out RaycastHit hit, range, hitMask))
        {
            var target = hit.collider.GetComponentInParent<CH2Target>();
            if (target) target.TakeDamage(damage);
        }
    }
    public void Reload()
    {
        if (IsReloading || AmmoInMagazine >= magazineSize || reserveAmmo <= 0) return;
        IsReloading = true;
        Invoke(nameof(FinishReload), 1.35f);
    }
    void FinishReload()
    {
        int amount = Mathf.Min(magazineSize - AmmoInMagazine, reserveAmmo);
        AmmoInMagazine += amount;
        reserveAmmo -= amount;
        IsReloading = false;
    }
}