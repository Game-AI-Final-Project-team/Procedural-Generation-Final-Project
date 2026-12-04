using System.Collections.Generic;
using System;
using UnityEngine;
using static EnemyStatManager;

public class EnemyMovementScript : MonoBehaviour
{
    // References
    Transform target;

    [Header("Movement Stats")]
    Vector2 velocity = Vector2.zero;
    float linearAcceleration = 5;
    float maxLinearSpeed = 15;
    float damping = .95f;

    [Header("Rotation Stats")]
    float rotationAcceleration = 3;
    float rotationVelocity = 0;
    float maxRotationSpeed = 7;

    [Header("Stat Data")]
    [SerializeField] EnemyStatData scaleStatData;
    [SerializeField] EnemyStatData speedStatData;
    [SerializeField] EnemyStatData accelerationStatData;
    [SerializeField] EnemyStatData rotationSpeedStatData;
    [SerializeField] EnemyStatData rotationAccelerationStatData;


    [HideInInspector] public EnemyStats enemyStats;

    Rigidbody2D rb;
    [HideInInspector] public GameObject player;

    public float rotate = 0.0f;
    public float destRotate = 0.0f;
    public float wallRadius;

    public float speedConstant;

    public float evasionConstant;

    bool triggered = false;

    public float allyRadius;
    Vector2 distance;
    public float avTotal;

    [SerializeField] public LayerMask wall;

    [SerializeField] public LayerMask enemy;

	public void Init(Transform toTrack, float points, EnemyTypeData enemyTypeData)
    {
        wallRadius = transform.localScale.x * wallRadius;
        avTotal = rotationVelocity;
        target = toTrack;
        Vector2Int position = new Vector2Int((int)transform.position.x, (int)transform.position.y);
        rb = GetComponent<Rigidbody2D>();
        enemyStats = new EnemyStats();
        enemyStats.Initialize(points, position, enemyTypeData);
        player = GameObject.FindWithTag("Player");

        //enemyStats.PrintStats();
        ApplyStats();
        GetComponent<EnemyCombatScript>().Setup(player.transform, enemyStats);
        GetComponentInChildren<SpriteRenderer>().color = enemyTypeData.enemyColor;
        GetComponentInChildren<SpriteRenderer>().sprite = enemyTypeData.enemyIcon;
    }

    private void ApplyStats()
    {
        StatFloat scaleStat = EnemyStatManager.GetStatData(scaleStatData.key) as StatFloat;
        float size = scaleStat.statValue;
        transform.localScale = new Vector3(size, size, size);

        wallRadius *= size;

        StatFloat speedStat = EnemyStatManager.GetStatData(speedStatData.key) as StatFloat;
        maxLinearSpeed = speedStat.statValue;

        StatFloat accelerationStat = EnemyStatManager.GetStatData(accelerationStatData.key) as StatFloat;
        linearAcceleration = accelerationStat.statValue;

        StatFloat rotationSpeedStat = EnemyStatManager.GetStatData(rotationSpeedStatData.key) as StatFloat;
        maxRotationSpeed = rotationSpeedStat.statValue;
        maxRotationSpeed *= (3.14f / 180);

        StatFloat rotationAccelerationStat = EnemyStatManager.GetStatData(rotationAccelerationStatData.key) as StatFloat;
        rotationAcceleration = rotationAccelerationStat.statValue;
        rotationAcceleration *= (3.14f / 180);
    }

    private void FixedUpdate()
    {
        /*
		// Staying clear of walls and other enemies ////////////////////////////////////////////////////
		Collider2D[] allyHits = Physics2D.OverlapCircleAll(transform.position, allyRadius, enemy);
		foreach (Collider2D col in allyHits)
		{
			if (col.transform != transform)
			{
				Vector2 friendDir = (transform.position - col.transform.position).normalized;
				velocity += friendDir * linearAcceleration * 2 * Time.fixedDeltaTime;
			}
		}

		Collider2D[] wallHits = Physics2D.OverlapCircleAll(transform.position, wallRadius, wall);
		foreach (Collider2D col in wallHits)
		{
			if (col.transform != transform)
			{
				Vector2 wallDir = (transform.position - col.transform.position).normalized;
				velocity += wallDir * linearAcceleration * 10 * Time.fixedDeltaTime;
			}
		}

		// Rotation + Movement /////////////////////////////////////////////////////////////////////////
        
		if (target == null) return;

        distance = (target.position - transform.position);
        Vector2 direction = distance.normalized;

		velocity *= damping;
		velocity += direction * linearAcceleration * Time.fixedDeltaTime;

		Vector2 normalizedVelocity = velocity.normalized;
		if (velocity.magnitude > maxLinearSpeed) { velocity = normalizedVelocity * maxLinearSpeed; }

		transform.position += (Vector3)velocity;

		// Rotation // 
		double targetAngle = Math.Atan2(direction.y, direction.x) * 180.0 / Math.PI;
		double diff = DeltaAngle(transform.eulerAngles.z, targetAngle);

		if (Math.Abs(diff) > 0.5)
		{
			if (diff > 0)
			{
				if (rotationVelocity < 0) rotationVelocity = 0;
				rotationVelocity += rotationAcceleration * Time.fixedDeltaTime;
			}
			else
			{
				if (rotationVelocity > 0) rotationVelocity = 0;
				rotationVelocity -= rotationAcceleration * Time.fixedDeltaTime;
			}
		}

		if (Math.Abs(rotationVelocity) > maxRotationSpeed)
			rotationVelocity = Math.Sign(rotationVelocity) * maxRotationSpeed;

		transform.Rotate(0, 0, rotationVelocity);*/
        //////////////////////////////////////////////////////////////////////////////////////////////////
        
        if (target == null) return;

        distance = (target.position - transform.position);

        if (avTotal != 0)
        {
            rotate = Mathf.Atan((distance.y / distance.x)) + avTotal;
            destRotate = Mathf.Atan(distance.y / distance.x);
        }
        else
        {
            rotate = Mathf.Atan(distance.y / distance.x);
            destRotate = Mathf.Atan(distance.y / distance.x);
        }

        fixRotation();

        
        float distanceValue = distance.magnitude;
        
        RaycastHit2D hitCurrent = Physics2D.Linecast(new Vector2(transform.position.x, transform.position.y) + (new Vector2(distanceValue * Mathf.Cos(rotate), distanceValue * Mathf.Sin(rotate)).normalized) * (transform.localScale.x / 1.5f),
                    (new Vector2(distanceValue * Mathf.Cos(rotate), distanceValue * Mathf.Sin(rotate)).normalized) * 6f + new Vector2(transform.position.x, transform.position.y));

        RaycastHit2D hitDest = Physics2D.Linecast(new Vector2(transform.position.x, transform.position.y) + (new Vector2(distanceValue * Mathf.Cos(destRotate), distanceValue * Mathf.Sin(destRotate)).normalized) * (transform.localScale.x / 1.5f),
                    (new Vector2(distanceValue * Mathf.Cos(destRotate), distanceValue * Mathf.Sin(destRotate)).normalized) * 6f + new Vector2(transform.position.x, transform.position.y));

        Debug.DrawLine(new Vector2(transform.position.x, transform.position.y) + (new Vector2(distanceValue * Mathf.Cos(rotate), distanceValue * Mathf.Sin(rotate)).normalized) * (transform.localScale.x / 1.5f),
                    (new Vector2(distanceValue * Mathf.Cos(rotate), distanceValue * Mathf.Sin(rotate)).normalized) * 6f + new Vector2(transform.position.x, transform.position.y), Color.yellow);

        Debug.DrawLine(new Vector2(transform.position.x, transform.position.y) + (new Vector2(distanceValue * Mathf.Cos(destRotate), distanceValue * Mathf.Sin(destRotate)).normalized) * (transform.localScale.x / 1.5f),
                    (new Vector2(distanceValue * Mathf.Cos(destRotate), distanceValue * Mathf.Sin(destRotate)).normalized) * 6f + new Vector2(transform.position.x, transform.position.y), Color.red);


        if (hitDest && ((hitDest.collider.gameObject.CompareTag("Wall")) || (hitDest.collider.gameObject.CompareTag("Enemy"))))
        {
            if (hitCurrent && ((hitCurrent.collider.gameObject.CompareTag("Wall")) || (hitCurrent.collider.gameObject.CompareTag("Enemy"))))
            { 
                if (rotationVelocity < maxRotationSpeed && rotationVelocity >= 0)
                {
                    rotationVelocity += rotationAcceleration * 3;
                }
                if (rotationVelocity > -maxRotationSpeed && rotationVelocity <= 0)
                {
                    rotationVelocity -= rotationAcceleration * 3;
                }

                avTotal += rotationVelocity * Time.deltaTime;

                rotate += rotationVelocity * Time.deltaTime;

                /*if (!triggered)
                {
                    avTotal *= -1;
                    rotate *= -1;
                    rotationVelocity *= -1;
                    
                }*/


                //fixRotation();

                /*
                if (avTotal > 3.14)
                {
                    rotate = destRotate;
                    rotationVelocity = -0.01f;
                    avTotal = rotationVelocity;
                    triggered = false;

                }
                if (avTotal < -3.14)
                {
                    rotate = destRotate;
                    rotationVelocity = 0.01f;
                    avTotal = rotationVelocity;
                    triggered = false;
                }*/
            }
            else if (!hitCurrent || (!(hitCurrent.collider.gameObject.CompareTag("Wall")) && !(hitCurrent.collider.gameObject.CompareTag("Enemy"))))
            {
                triggered = true;
            }
        }
        else
        {
            //rotationVelocity = 0;
            //avTotal = 0;
            if ((rotate < destRotate && rotate > 0) || (rotate > destRotate && rotate < 0))
            {
                if (rotationVelocity < maxRotationSpeed)
                {
                    rotationVelocity += rotationAcceleration * 3;
                }
            }
            if ((rotate > destRotate && rotate > 0) || (rotate < destRotate && rotate < 0))
            {
                if (rotationVelocity > -maxRotationSpeed)
                {
                    rotationVelocity -= rotationAcceleration * 3;
                }
            }
            avTotal += rotationVelocity * Time.deltaTime;

            rotate += rotationVelocity * Time.deltaTime;
            //rotate = Mathf.Atan(distance.y / distance.x);
            destRotate = Mathf.Atan(distance.y / distance.x);
            triggered = false;
            
        }

        //fixRotation();

        transform.eulerAngles = new Vector3(0, 0, (rotate *(180/3.14f)));


        distance = (new Vector2(distanceValue * Mathf.Cos(rotate), distanceValue * Mathf.Sin(rotate))).normalized;
        
        if (distanceValue > 6)
        {
            rb.linearVelocity *= damping;
            if (rb.linearVelocity.magnitude < maxLinearSpeed)
            {
                rb.AddForce(distance * linearAcceleration * Time.fixedDeltaTime * speedConstant);
            }
            else
            {
                rb.AddForce(distance * Time.fixedDeltaTime * speedConstant);
            }
        }
        if (distanceValue < 3)
        {
            if (rb.linearVelocity.magnitude < maxLinearSpeed)
            {
                rb.AddForce(-distance * Time.fixedDeltaTime * speedConstant);
            }
            else
            {
                rb.AddForce(-distance * Time.fixedDeltaTime * speedConstant);
            }

            
        }
        RaycastHit2D circle = Physics2D.CircleCast(new Vector2(transform.position.x, transform.position.y), wallRadius, new Vector2(0, 0), wallRadius, wall);
        RaycastHit2D circle2 = Physics2D.CircleCast(new Vector2(transform.position.x, transform.position.y), allyRadius, new Vector2(0, 0), allyRadius, enemy);


        if (circle && circle.collider.CompareTag("Wall"))
        {
            float wlDistance = ((0.5f / (circle.collider.ClosestPoint(transform.position) - (Vector2)transform.position).sqrMagnitude));
            rb.AddForce(((transform.position - circle.collider.GetComponent<Transform>().position) * wlDistance) * Time.fixedDeltaTime * evasionConstant);
        }

        if (circle2 && circle2.collider.CompareTag("Enemy"))
        {
            if (circle2.collider.GetComponent<Transform>().position != transform.position)
            {
                float enDistance = ((2 / (circle2.collider.GetComponent<Transform>().position - transform.position).sqrMagnitude));
                rb.AddForce(((transform.position - circle2.collider.GetComponent<Transform>().position) * enDistance) * Time.fixedDeltaTime * evasionConstant);
            }
        }
        
	}

	static double DeltaAngle(double current, double target)
    {
        double diff = (target - current) % 360.0;
        if (diff > 180.0) diff -= 360.0;
        if (diff < -180.0) diff += 360.0;
        return diff;
    }

    void fixRotation()
    {
        
        if (distance.x < 0)
        {
            rotate += 3.14159f;
            destRotate += 3.14159f;
            Debug.Log("now");
        }
        if (rotate < 0)
        {
            rotate += 2 * (3.14159f);
        }
        if (rotate > 2 * 3.14159f)
        {
            rotate -= 2 * (3.14159f);
        }
        if (destRotate < 0)
        {
            destRotate += 2 * (3.14159f);
        }
        if (destRotate > 2 * 3.14159f)
        {
            destRotate -= 2 * (3.14159f);
        }
    }

    float getRadian(float degree)
    {
        return (degree / 180) * Mathf.PI;
    }
}

