using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using DG.Tweening;

public class Health : MonoBehaviour
{
    public int health = 1;
    int maxHealth;
    public float timer = 0f;
    public bool isPlayer = false;
    public Image healthBar;

    [Header("Collision With Enemies")]
    CharacterController playerController;
    public LayerMask enemyLayer;
    float hurtboxRadius = 0.7f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = health;
        if (isPlayer) playerController = GetComponent<CharacterController>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(timer >= 0) timer -= Time.fixedDeltaTime;
        

        if (isPlayer && timer <= 0 && playerController)
        {
            CheckEnemyCollision();
        }
    }

    public void Damage(int damage, float cooldown)
    {
        if (timer <= 0)
        {
            health -= damage;
            if (healthBar) healthBar.DOFillAmount((float)health / maxHealth, 0.5f);
            Debug.Log("Damage hit " + gameObject.name + " for " + damage + " damage. Remaining HP: " + health);

            timer = cooldown;
        }

        if (health <= 0)
        {
            if (isPlayer) 
            {
                GameState.Instance.currentState = GameState.State.GameOver;
                Time.timeScale = 0f;
                Debug.Log("Game Over");
            }
            else
            {
                GameState.Instance.UpdateKillCount();
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent<Bullet>(out Bullet bullet)) //Kalau ada component Bullet(Script), ciptakan variabel "Bullet bullet"
        {
            if (!isPlayer)
            {
                Damage(bullet.damage, 0);
                Destroy(bullet.gameObject);
            }
        }
    }

    void CheckEnemyCollision()
    {
        Vector3 point1 = transform.position + Vector3.up * hurtboxRadius;
        Vector3 point2 = transform.position + Vector3.up * (playerController.height - hurtboxRadius);

        Collider[] hitEnemies = Physics.OverlapCapsule(point1, point2, hurtboxRadius, enemyLayer);

        if (hitEnemies.Length > 0)
        {
            Damage(1, 0.5f);
        }
    }

}
