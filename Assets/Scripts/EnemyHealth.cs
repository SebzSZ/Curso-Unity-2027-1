using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float _enemyHealth;
    [SerializeField] private float _bulletDamage;
    private float _currentHealth;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        _currentHealth = _enemyHealth;
    }

    public void TakeDamage()
    {
        _currentHealth -= _bulletDamage;

        StartCoroutine(DamageFlash());

        if (_currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator DamageFlash()
    {
        _spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        _spriteRenderer.color = Color.white;
    }
}
