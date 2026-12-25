using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    public HeroPlayer hero;
    public Animator EnemyAnimator;

    public Transform attackPoint;
    public float attackRadius = 0.8f;
    public float attackInterval = 2f;
    public float hitDelay = 0.3f; 

    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireballInterval = 5f;

    void Start()
    {
        StartCoroutine(MeleeLoop());
        StartCoroutine(FireballLoop());
    }

    bool FightIsOn()
    {
        return hero.heroHealth > 0 && hero.enemyHealth > 0;
    }

    IEnumerator MeleeLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval - hitDelay);
            if (!FightIsOn()) yield break;

            EnemyAnimator.SetTrigger("attack1");
            yield return new WaitForSeconds(hitDelay);
            if (!FightIsOn()) yield break;

            foreach (Collider2D hit in Physics2D.OverlapCircleAll(attackPoint.position, attackRadius))
            {
                if (hit.GetComponentInParent<HeroPlayer>() != null)
                {
                    hero.GetHurt();
                    break; 
                }
            }
        }
    }

    IEnumerator FireballLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireballInterval);
            if (!FightIsOn()) yield break;

            GameObject ball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
            float direction = Mathf.Sign(hero.transform.position.x - firePoint.position.x);
            ball.GetComponent<Fireball>().Launch(direction);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}