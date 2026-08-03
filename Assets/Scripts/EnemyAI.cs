using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float _enemyYSpeed;

    [SerializeField] private GameObject _enemyBullet;
    private float _shootTime = 1.5f;
    private float _shootTimer;

    private void Update()
    {
        transform.Translate(Vector3.down * _enemyYSpeed * Time.deltaTime);

        _shootTimer += Time.deltaTime;
        Debug.Log(_shootTimer);
        Shoot();
    }

    private void Shoot()
    {
        if (_shootTimer >= _shootTime)
        {
            Debug.Log("Dispara");
            Instantiate(_enemyBullet, transform.position, transform.rotation);
            _shootTimer = 0;
        }
    }
}
