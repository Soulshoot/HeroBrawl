using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 7f;
    public float lifeTime = 4f;

    public void Launch(float direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed, 0f);
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HeroPlayer hero = other.GetComponentInParent<HeroPlayer>();
        if (hero != null && hero.heroHealth > 0)
        {
            hero.GetHurt();
            Destroy(gameObject);
        }
    }
}
