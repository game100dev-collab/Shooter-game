using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerWeaponVesuals : MonoBehaviour
{
    private Animator anim;
    private Player player;
    
    [SerializeField] private Weapon_Model[] weaponModels;
    [SerializeField] private BackupWeaponModels[] backupWeaponModels;


    [Header("Rig")]
    [SerializeField] private float rigWeightIncreaseRat;
    private bool shouldIncrease_RigWeight;
    private Rig rig;


    [Header("Left Hand IK")]
    [SerializeField] private float leftHandIKWeightIncreaseRat;
    [SerializeField] private Transform leftHandIK_Target;
    [SerializeField] private TwoBoneIKConstraint leftHandIK;
    private bool shouldIncrease_LeftHandIKWieght;


    private void Start()
    {
        player = GetComponent<Player>();
        anim = GetComponentInChildren<Animator>();
        rig = GetComponentInChildren<Rig>();
        weaponModels = GetComponentsInChildren<Weapon_Model>(true);
        backupWeaponModels = GetComponentsInChildren<BackupWeaponModels>(true);
    }

    private void Update()
    {
        UpdateRigWieght();
        UpdateLeftHandIK();
    }

    public void PlayFireAnimation() => anim.SetTrigger("Fire");

    public Weapon_Model CurrentWeaponModel()
    {
        Weapon_Model weaponModel = null;

        WeaponType weaponType = player.weapon.CurrentWeapon().weaponType;

        for (int i = 0; i < weaponModels.Length; i++)
        {
            if (weaponModels[i].weaponType == weaponType)
            {
                weaponModel = weaponModels[i];
            }
        }

        return weaponModel;
    }

    public void PlayAnimationReload()
    {
        float reloadSpeed = player.weapon.CurrentWeapon().reloadSpeed;

        // If the player presse R key and isGarbbingWeapon animation false then start the Reload animation 
        anim.SetTrigger("Reload");
        anim.SetFloat("ReloadSpeed", reloadSpeed);
        ReduceRigWeight();
    }

    private void UpdateLeftHandIK()
    {
        // Stop the Rig of player 
        if (shouldIncrease_LeftHandIKWieght)
        {
            leftHandIK.weight += leftHandIKWeightIncreaseRat * Time.deltaTime;

            if (leftHandIK.weight >= 1)
            {
                shouldIncrease_LeftHandIKWieght = false;
            }
        }
    }

    private void UpdateRigWieght()
    {
        // Stop the Rig of player 
        if (shouldIncrease_RigWeight)
        {
            rig.weight += rigWeightIncreaseRat * Time.deltaTime;

            if (rig.weight >= 1)
            {
                shouldIncrease_RigWeight = false;
            }
        }
    }

    private void ReduceRigWeight()
    {
        // Number the Rig of player 
        rig.weight = .15f;
    }

    public void PlayWeaponEqipeAnimation()
    {
        GrabType grabType = CurrentWeaponModel().grabType;

        float equipSpeed = player.weapon.CurrentWeapon().equipmentSpeed;

        // Number the Rig of player is 0 
        leftHandIK.weight = 0;
        ReduceRigWeight();
        // Animation of Grab Sid and Back 
        anim.SetFloat("WeaponGrabType", ((float)grabType));
        anim.SetTrigger("WeaponGrab");
        anim.SetFloat("EquipSpeed", equipSpeed);
    }


    public void MaximizeRigWeight() => shouldIncrease_RigWeight = true;
    public void MaximizeLeftHandWeight() => shouldIncrease_LeftHandIKWieght = true;

    public void SwitchOnCurrentWeaponModel()
    {   
        int animationIndex = ((int)CurrentWeaponModel().holdType);

        SwitchOffWeaponModels();
        SwitchOffBackupWeaponModels();

        if (player.weapon.HasOnlyOneWeapon() == false)
        {
            SwitchOnBackupWeaponModel();
        }

        SwitchAnimationLayer(animationIndex);
        CurrentWeaponModel().gameObject.SetActive(true);
        AttachLeftHand();
    }
    
    public void SwitchOffWeaponModels()
    {
        for (int i = 0; i < weaponModels.Length; i++)
        {
            weaponModels[i].gameObject.SetActive(false);
        }
    }

    private void SwitchOffBackupWeaponModels()
    {
        foreach (BackupWeaponModels backupModels in backupWeaponModels)
        {
            backupModels.Activate(false);
        }
    }

    public void SwitchOnBackupWeaponModel()
    {
        SwitchOffBackupWeaponModels();

        BackupWeaponModels lowHangWeapon = null;
        BackupWeaponModels backHangWeapon = null;
        BackupWeaponModels sideHangWeapon = null;

        foreach (BackupWeaponModels backupModel in backupWeaponModels)
        {
            if (backupModel.weaponType == player.weapon.CurrentWeapon().weaponType)
                continue;

            if (player.weapon.WeaponInSlots(backupModel.weaponType) != null)
            {
                if (backupModel.HangTypeIs(HangType.LowBackHang))
                    lowHangWeapon = backupModel;

                if (backupModel.HangTypeIs(HangType.BackHang))
                    backHangWeapon = backupModel;

                if (backupModel.HangTypeIs(HangType.SideHang))
                    sideHangWeapon = backupModel;
            }
        }

        lowHangWeapon?.Activate(true);
        backHangWeapon?.Activate(true);
        sideHangWeapon?.Activate(true);
    }

    private void AttachLeftHand()
    {
        // The Laft hand Transform change 
        // Change the way that the plyaer hold the weapon according to the weapon type
        Transform targetTransform = CurrentWeaponModel().holdPoint;

        leftHandIK_Target.localPosition = targetTransform.localPosition;
        leftHandIK_Target.localRotation = targetTransform.localRotation;
    }


    private void SwitchAnimationLayer(int layerIndex)
    {

        // Loop through the animator layers to get the animation type which they're 4 animation 
        for (int i = 1; i < anim.layerCount; i++)
        {
            anim.SetLayerWeight(i, 0);
        }

        anim.SetLayerWeight(layerIndex, 1);
    }
}
