using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HeroPlayer : MonoBehaviour
{
    public Animator HeroAnimator;
    public Animator EnemyAnimator;
    public int heroHealth = 100;
    public TextMeshProUGUI Health;
    public int enemyHealth = 100;
    public TextMeshProUGUI eHealth;
    public GameObject YouWin;
    public GameObject YouLose;
    public ParticleSystem hitEffect;
    public ParticleSystem hitEffect1;
    public ParticleSystem hitEffecthero;
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;

    // Update is called once per frame
    void Update()
    {
        moveInput = 0f;
        if (Keyboard.current.aKey.isPressed)
        {
            moveInput -= 1f;
            HeroAnimator.SetTrigger("run");
        }
        if (Keyboard.current.dKey.isPressed)
        {
            moveInput += 1f;
            HeroAnimator.SetTrigger("run");
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            GetAttack();
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            GetAttack2();
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (HeroAnimator != null)
            {
                HeroAnimator.SetTrigger("jump");
            }
        }

        if (HeroAnimator != null)
        {
            HeroAnimator.SetFloat("speed", Mathf.Abs(moveInput));
            HeroAnimator.SetBool("isGrounded", isGrounded);
        }

        if (moveInput != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveInput);
            transform.localScale = scale;
        }

    }

    IEnumerator GameOver()
    {
        HeroAnimator.SetBool("death", true);
        yield return new WaitForSeconds(3f);
        YouLose.SetActive(true);
    }
    IEnumerator GameOverW()
    {
        EnemyAnimator.SetBool("death", true);
        yield return new WaitForSeconds(3f);
        YouWin.SetActive(true);
    }

    public void GetHurt()
    {
        if (heroHealth >= 0)
        {
            HeroAnimator.SetTrigger("hurt");
            //EnemyAnimator.SetTrigger("attack1");
            heroHealth = heroHealth - 20;
            hitEffecthero.Play();
            Health.text = "Health: " + heroHealth.ToString();
        }
        if (heroHealth <= 0)
        {
            StartCoroutine(GameOver());
        }
    }
    public void GetAttack()
    {
        if (enemyHealth >= 0)
        {
            HeroAnimator.SetTrigger("attack1");
            EnemyAnimator.SetTrigger("hurt");
            enemyHealth = enemyHealth - 10;
            hitEffect.Play();
            eHealth.text = "Evil Knight Health: " + enemyHealth.ToString();
        }
        if (enemyHealth <= 0)
        {
            StartCoroutine(GameOverW());

        }

    }

    public void GetAttack2()
    {
        if (enemyHealth >= 0)
        {
            HeroAnimator.SetTrigger("attack2");
            EnemyAnimator.SetTrigger("hurt");
            enemyHealth = enemyHealth - 20;
            hitEffect1.Play();
            eHealth.text = "Evil Knight Health: " + enemyHealth.ToString();
        }
        if (enemyHealth <= 0)
        {
            StartCoroutine(GameOverW());
        }
    }


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

}

