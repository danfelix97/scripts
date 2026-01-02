using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Transform _player;
    [SerializeField] float _moveSpeed = 1f, _moveSpeedMultiplier = 1f;

    [Header("Attack Settings")]
    [SerializeField] AudioClip _attackSound; 
    AudioSource _audioSource;

    [Header("Scoring")]
    [SerializeField] int _scoreValue = 100;  
    bool _scored = false;                  

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }
        Debug.Log("Enemy Created");
        Ready();
    }

    public void Ready() { _moveSpeedMultiplier = 1f; }

    public void PlayAttackSound()
    {
        if (_attackSound != null && _audioSource != null)
            _audioSource.PlayOneShot(_attackSound);
    }

        public void Die()
    {
        if (!_scored)
        {
            _scored = true;
            ScoreManager.Instance?.Add(_scoreValue);
            Debug.Log($"Scored +{_scoreValue}. Total: {ScoreManager.Instance.CurrentScore}");
        }
        else
        {
            Debug.LogWarning("No ScoreManager instance found!");
        }
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage(10);
            if (_attackSound != null) _audioSource.PlayOneShot(_attackSound);
        }
    }

    void Update()
    {
        _moveSpeedMultiplier += Time.deltaTime * 0.5f;
        transform.position =
            Vector2.MoveTowards(transform.position, _player.position,
            Time.deltaTime * _moveSpeed * _moveSpeedMultiplier);
    }

    void OnDestroy() { Debug.Log("Enemy Destroyed"); }
}
