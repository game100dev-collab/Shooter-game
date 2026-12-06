using UnityEngine;

public enum WeaponType
{
    pistol,
    revoliver,
    autoRifle,
    Shotgun,
    rifle
}

public enum ShootType
{
    single,
    auto
}


[System.Serializable] 
public class Weapon 
{
    public WeaponType weaponType;

    public int bulletDamage;

    public ShootType shootType;

    public int bulletsPerShot { get; private set; }
   
    private float defaultFireRate;
    public float fireRate = 1f;
    private float lastShootTime;


    private bool burstAvailable;
    public bool burstActive;


    private int burstBulletsPerShot;
    private float burstFireRate;
    public float burstFireDelay { get; private set; }


    [Header("Magazine Details")]
    public int bulletsInMagazine;
    public int magazineCapacity;
    public int totalReserveAmmo;


    public float reloadSpeed { get; private set; }
    public float equipmentSpeed { get; private set; }
    public float gunDistance { get; private set; }
    public float cameraDistance { get; private set; }


    [Header("Spread")]
    private float baseSpraed;
    private float maximumSpraed = 3f;
    private float currentSpread = 2f;

    private float spreadIncreaseRate = .15f;

    private float lastSpreadUpdateTime;
    private float spreadCooldown = 1f;

    public Weapon_Data weaponData { get; private set; }

    public Weapon(Weapon_Data weaponData)
    {
        bulletDamage = weaponData.bulletDamage;
        bulletsInMagazine = weaponData.bulletsInMagazine;
        magazineCapacity = weaponData.magazineCapacity;
        totalReserveAmmo = weaponData.totalReserveAmmo;

        fireRate = weaponData.fireRate;
        weaponType = weaponData.weaponType;

        shootType = weaponData.shootType;
        bulletsPerShot = weaponData.bulletsPerShot;

        burstAvailable = weaponData.burstAvailable;
        burstActive = weaponData.burstActive;
        burstBulletsPerShot = weaponData.burstBulletsPerShot;
        burstFireRate = weaponData.burstFireRate;
        burstFireDelay = weaponData.burstFireDelay;

        baseSpraed = weaponData.baseSpraed;
        maximumSpraed = weaponData.maxSpread;
        spreadIncreaseRate = weaponData.spreadIncreaseRate;

        reloadSpeed = weaponData.reloadSpeed;
        equipmentSpeed = weaponData.equipmentSpeed;
        gunDistance = weaponData.gunDistance;
        cameraDistance = weaponData.cameraDistance;

        defaultFireRate = fireRate;
        this.weaponData = weaponData;
    }

    public Vector3 ApplySpread(Vector3 originalDirection)
    {
        UpdateSpread();

        float randomizedValue = Random.Range(-currentSpread, currentSpread);

        Quaternion spreadRotation = Quaternion.Euler(randomizedValue, randomizedValue / 2, randomizedValue);

        return spreadRotation * originalDirection;
    }

    private void UpdateSpread()
    {
        if (Time.time > lastSpreadUpdateTime + spreadCooldown)
            currentSpread = baseSpraed;
        else
            IncreaseSpraed();


        lastSpreadUpdateTime = Time.time;
    }


    private void IncreaseSpraed()
    {
        currentSpread = Mathf.Clamp(currentSpread + spreadIncreaseRate, baseSpraed, maximumSpraed);
    }

    public bool BurstActivated()
    {
        if (weaponType == WeaponType.Shotgun)
        {
            burstFireDelay = 0;
            return true;
        }

        return burstActive;
    }
    public void ToggleBurst()
    {
        if (burstAvailable == false)
            return;

        burstActive = !burstActive;

        if (burstActive)
        {
            bulletsPerShot = burstBulletsPerShot;
            fireRate = burstFireRate;
        }
        else
        {
            bulletsPerShot = 1;
            fireRate = defaultFireRate;
        }
    }


    public bool CanShoot() => HaveEnoughBullets() && ReadyToFire();

    private bool ReadyToFire()
    {
        if (Time.time > lastShootTime + 1 / fireRate)
        {
            lastShootTime = Time.time;
            return true;
        }
        
        return false;
    }

    private bool HaveEnoughBullets() => bulletsInMagazine > 0;

    public bool CanReload()
    {
        if (bulletsInMagazine == magazineCapacity)
        {
            return false;
        }

        if (totalReserveAmmo > 0)
        {
            return true;
        }

        return false;
    }

    public void RefillBullets()
    {
        // Reload only according to the magazine capacity 
        // To make this system available for all the weapon without hardcoded configuration
        int bulletsToReload = magazineCapacity;

        // Do reload according to the bullets the player has if it's less than the bullets that the player has
        if (bulletsToReload > totalReserveAmmo)
        {
            // If so then make it equal to the existing ammo
            bulletsToReload = totalReserveAmmo;
        }

        // Make the bullets that the player has subtrcted from the ammo
        totalReserveAmmo -= bulletsToReload;
        
        bulletsInMagazine = bulletsToReload;


        if (totalReserveAmmo < 0)
        {
            totalReserveAmmo = 0;
        }
    }
}