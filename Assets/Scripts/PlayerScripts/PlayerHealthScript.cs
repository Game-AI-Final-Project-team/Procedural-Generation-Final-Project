using TMPro;
using UnityEngine;

public interface IHasHealth
{
    public void Hurt(int damage);
}

public class PlayerHealthScript : MonoBehaviour, IHasHealth
{
    [SerializeField] int health = 100;
    [SerializeField] bool invincible = false;
    [SerializeField] TextMeshPro healthText;

    public void Hurt(int damage)
    {
        if (invincible) return;

        health -= damage;
        if(healthText) healthText.text = health.ToString();

        if (health < 0) Destroy(gameObject);
    }    
}
