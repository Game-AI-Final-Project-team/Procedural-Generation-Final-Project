using System.Collections;
using UnityEngine;

public class FireballScript : MonoBehaviour
{
	[SerializeField] float moveSpeed = 20;
	[SerializeField] int damage = 20;
	[SerializeField] Rigidbody2D rb;
	[SerializeField] ParticleSystem fireballExplosion;

	public void Init(Vector2 playerPos, Vector2 playerVelocity)
	{
		Invoke(nameof(KillProjectile), 10);

		Vector2 direction = ((Vector2)transform.position - playerPos).normalized;
		rb.linearVelocity = (direction * moveSpeed);
		//rb.linearVelocity += playerVelocity/2;
    }

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.TryGetComponent<IHasHealth>(out var enemy))
		{
			enemy.Hurt(damage);
			KillProjectile();
		}
	}

	void KillProjectile() 
	{
		if (gameObject != null && this != null)
		{
			Instantiate(fireballExplosion, transform.position, Quaternion.identity);
			Destroy(gameObject);
		}
	}

    private void Start()
    {
        StartCoroutine(Lifetime());
    }

    IEnumerator Lifetime()
    {
        yield return new WaitForSeconds(3);
        KillProjectile();
    }
}
