using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] GameObject drop;
    public GameObject player;
    private SpriteRenderer sr;
    private bool faceLeft = true;

    public float moveSpeed;
    public float reach; //distance from player to do dmg

    protected Vector2 toPlayer;
    protected bool inRange = false;

    public int maxHealth;
    protected int health;

    public int damage;
    public float attackDelay; //Time between each attack
    protected float attackTimer = 0;
    protected bool hasAttacked = false;
    public float pauseTime; //Time before enemy starts chasing player after pausing
    protected float pauseTimer = 0;

    public bool _isBoss = false;

    public  AudioClip quack;
    public AudioClip death;


    void Start()
    {
        health = maxHealth;
        player = PlayerController.Instance.gameObject;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        FindPlayer();

        //flip sprite based on direction
        if (toPlayer.x > 0 && faceLeft)
        {
            faceLeft = false;
            sr.flipX = true;
        }
        else if (toPlayer.x < 0 && !faceLeft)
        {
            faceLeft = true;
            sr.flipX = false;
        }

        //if player is within range or goose is paused
        if (inRange)
        {
            if (pauseTimer > 0)
            {
                pauseTimer = 0;
                hasAttacked = true;
            }
            
            if (!hasAttacked && attackTimer <= 0)
            {
                attackTimer = attackDelay;
            } 
            else if (attackTimer - Time.deltaTime <= 0)
            {
                Attack();
                hasAttacked = true;
                attackTimer = attackDelay;
            }
            
            if (attackTimer > 0)
            {
                attackTimer -= Time.deltaTime;
            }
        }
        else
        {
            if (hasAttacked && pauseTimer <= 0)
            {
                pauseTimer = pauseTime;
                hasAttacked = false;
            }
            else if (!hasAttacked && pauseTimer <= 0)
            {
                ChasePlayer();
            }
            else if (pauseTimer > 0)
            {
                pauseTimer -= Time.deltaTime;
            }
        }
    }

    //Checks if the player is within range to attack
    protected virtual void FindPlayer()
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }
        toPlayer = player.transform.position - transform.position;
        inRange = (toPlayer.sqrMagnitude <= reach);
    }

    public void ChasePlayer()
    {
        rb.AddForce(toPlayer.normalized * moveSpeed);
    }

    protected virtual void Attack()
    {
        player.GetComponent<PlayerController>().TakeDamage(damage);
    }

    public virtual void TakeDamage(int dmg)
    {
        health -= dmg;
        PlayDamageSound();
        if (health <= 0)
        {
            AudioSource.PlayClipAtPoint(death, gameObject.transform.position);
            if (Random.Range(0, 10) == 0)
            {
                Instantiate(drop, transform.position, Quaternion.Euler(0, 0, 0));
            }
            enemyManager.Instance.EnemyDeath(_isBoss);
            MyPlugin.AddKill();
            Destroy(gameObject);
        }
    }
    public virtual void Heal(int healing)
    {
        health = Mathf.Clamp(health + healing, health, maxHealth);
    }

    public void PlayDamageSound()
    {
        AudioSource.PlayClipAtPoint(quack, gameObject.transform.position);
    }
}
