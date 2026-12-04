using TMPro;
using UnityEngine;

public interface IHasHealth
{
    public void Hurt(int damage);
}

public class PlayerHealthScript : MonoBehaviour, IHasHealth
{
    [SerializeField] GameObject parentObject;
    [SerializeField] int health = 100;
    [SerializeField] bool invincible = false;
    [SerializeField] GameObject healthTextPrefab;
    HealthTextScript healthText;

    public void Awake()
    {
        healthText = Instantiate(healthTextPrefab).GetComponent<HealthTextScript>();
        healthText.SetFollow(parentObject.transform);
    }

    public void Hurt(int damage)
    {
        if (invincible) return;

        health -= damage;
        if(healthText) healthText.UpdateText(health);

        if (health < 0) 
        {
            healthText.Destroy();
            Destroy(parentObject);
        }
    }    
}
