using System.Collections;
using TMPro;
using UnityEngine;
using static EnemyStatManager;

public class EnemyCombatScript : MonoBehaviour, IHasHealth
{
    [Header("UI")]
    [SerializeField] GameObject healthTextPrefab;
    HealthTextScript healthText;
    [Header("Shooting")]
    [SerializeField] GameObject fireballPrefab;
    [SerializeField] float fireRate = 10f;
    [SerializeField] int range = 10;
    private bool canShoot = true;

    [Header("Stat Data")]
    [SerializeField] EnemyStatData healthStatData;
    [SerializeField] EnemyStatData damageStatData;
    [SerializeField] EnemyStatData fireRateStatData;
    [SerializeField] EnemyStatData rangeStatData;
    [SerializeField] EnemyStatData projectileSpeed;
    [SerializeField] EnemyStatData projectileLifetime;

    private Transform player;

    private int damage;
    private int maxHealth;
    private int currentHealth;

    private int _projectileLifetime;
    private float _projectileSpeed;

    public float spawnFrames;

    Rigidbody2D rb;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public void Setup(Transform playerTransform, EnemyStats stats)
    {
        player = playerTransform;

        healthText = Instantiate(healthTextPrefab).GetComponent<HealthTextScript>();
        healthText.SetFollow(transform);

        StatInt healthStat = EnemyStatManager.GetStatData(healthStatData.key) as StatInt;
        maxHealth = healthStat.statValue;
        currentHealth = maxHealth;
        healthText.UpdateText(currentHealth);

        StatInt damageStat = EnemyStatManager.GetStatData(damageStatData.key) as StatInt;
        damage = damageStat.statValue;
        rb = GetComponent<Rigidbody2D>();

        StatFloat fireRateStat = EnemyStatManager.GetStatData(fireRateStatData.key) as StatFloat;
        fireRate = fireRateStat.statValue;

        StatInt rangeStat = EnemyStatManager.GetStatData(rangeStatData.key) as StatInt;
        range = rangeStat.statValue;

        StatInt projectileLife = EnemyStatManager.GetStatData(projectileLifetime.key) as StatInt;
        _projectileLifetime = projectileLife.statValue;

        StatInt projSpeed = EnemyStatManager.GetStatData(projectileSpeed.key) as StatInt;
        _projectileSpeed = projSpeed.statValue;
    }

    void Update()
    {
        healthText.SetOffset(new Vector2(0, -0.9f * transform.localScale.y));

        if (spawnFrames > 0)
        {
            spawnFrames -= Time.deltaTime;
        }
        if (player == null) return;

        if (!canShoot) return;

        //if (GetComponent<EnemyMovementScript>().destRotate != GetComponent<EnemyMovementScript>().rotate) return;

        Shoot();
    }

    void Shoot()
    {
            Vector3 spawnPos = transform.position + transform.right * 1;
            GameObject fireball = Instantiate(fireballPrefab, spawnPos, Quaternion.identity);
            if (fireball.TryGetComponent<EnemyFireballScript>(out var fScript))
                fScript.Init(player.position, damage, rb.linearVelocity, _projectileSpeed, _projectileLifetime);
            canShoot = false;
            StartCoroutine(ShotCooldown());
    }

    IEnumerator ShotCooldown()
    {
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

    public void Hurt(int damage)
    {
        if (spawnFrames <= 0)
        {
            if (currentHealth <= 0) return;

            currentHealth = Mathf.Max(currentHealth - damage, 0);

            healthText.UpdateText(currentHealth);

            if (currentHealth == 0)
                Die();
        }
    }

    void Die()
    {
        healthText.Destroy();
        Destroy(gameObject);
    }
}