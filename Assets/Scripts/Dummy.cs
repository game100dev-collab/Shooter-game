using System;
using UnityEngine;

public class Dummy : MonoBehaviour, IDamagable
{
    public int currentHealth;
    public int maxHealth = 100;

    [Space]
    public MeshRenderer mesh;
    public Material whiteMat;
    public Material redMat;

    [Space]
    public float refreshCooldown;
    private float lastTimDamaged;


    private void Start() => Refresh();

    private void Update()
    {
        if (Time.time > refreshCooldown + lastTimDamaged || Input.GetKeyDown(KeyCode.B))
            Refresh();
    }

    private void Refresh()
    {
        currentHealth = maxHealth;
        mesh.sharedMaterial = whiteMat;
    }

    public void TakeDamage(int damage)
    {
        lastTimDamaged = Time.time;
        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        mesh.sharedMaterial = redMat;
        
    }
}