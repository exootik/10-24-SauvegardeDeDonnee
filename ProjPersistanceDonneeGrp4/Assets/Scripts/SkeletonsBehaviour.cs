using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class SkeletonsBehaviour : MonoBehaviour
{
    private Animator mAnimator;
    private NavMeshAgent navMeshAgent;
    private int _maxHP = 2;
    private int _currentHP = 2;
    private float wanderRadius = 10f;
    private float wanderTimer = 5f;
    private float timer;

    void Start()
    {
        mAnimator = GetComponent<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        if (navMeshAgent == null)
        {
            Debug.LogError("NavMeshAgent component missing on skeleton!");
            return;
        }

        navMeshAgent.speed = 1.0f;
        navMeshAgent.angularSpeed = 120f;
        navMeshAgent.acceleration = 8f;
        navMeshAgent.stoppingDistance = 0.1f;

        _currentHP = _maxHP;

        timer = wanderTimer;
    }

    void Update()
    {
        if (navMeshAgent == null) return;

        if (_currentHP <= 0)
        {
            HandleDeath();
            return;
        }

        if (_currentHP == 1 && mAnimator != null)
        {
            mAnimator.SetTrigger("TrGetAttacked");
        }

        timer += Time.deltaTime;
        if (timer >= wanderTimer)
        {
            WanderToRandomPosition();
            timer = 0;
        }

        UpdateAnimation();
    }

    void WanderToRandomPosition()
    {
        if (navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
        {
            Vector3 newPos = RandomNavMeshPosition(transform.position, wanderRadius, -1);
            navMeshAgent.SetDestination(newPos);

            if (mAnimator != null)
            {
                mAnimator.SetTrigger("TrWalk");
            }
        }
    }

    Vector3 RandomNavMeshPosition(Vector3 origin, float distance, int layermask)
    {
        Vector3 randomDirection = Random.insideUnitSphere * distance;
        randomDirection += origin;
        randomDirection.y = 0;

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(randomDirection, out navHit, distance, layermask))
        {
            return navHit.position;
        }

        return origin;
    }

    void UpdateAnimation()
    {
        if (mAnimator != null && navMeshAgent != null)
        {
            bool isMoving = navMeshAgent.velocity.magnitude > 0.1f;
            mAnimator.SetBool("IsMoving", isMoving);
        }
    }

    void HandleDeath()
    {
        if (mAnimator != null)
        {
            mAnimator.SetTrigger("TrDead");
        }

        if (navMeshAgent != null)
            navMeshAgent.isStopped = true;

        Collider collider = GetComponent<Collider>();
        if (collider != null)
            collider.enabled = false;

        StartCoroutine(WaitAndDestroy());
    }

    IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }

    // Méthode pour recevoir des dégâts
    public void TakeDamage(int damage)
    {
        _currentHP -= damage;
        _currentHP = Mathf.Max(0, _currentHP);
    }
}