using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 6f;

    float nextShot;

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextShot)
        {
            nextShot = Time.time + 1f / fireRate;
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Sfx.Play(SfxType.Shoot, 0.25f);
        }
    }
}
