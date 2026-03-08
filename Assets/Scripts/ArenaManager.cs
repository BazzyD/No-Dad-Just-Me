using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;


public class ArenaManager : MonoBehaviour{
    
    [SerializeField] private PolygonCollider2D arenaCollider;
    [SerializeField] private BoxCollider2D startingLine;
    [SerializeField] private int enemiesAmount;
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private GameObject nextArena;
    private bool arenaActive = false;
    private GameObject player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemiesAmount = enemies.Length;
        foreach (var enemy in enemies)
        {
            if (enemy.TryGetComponent<Health>(out var health))
            {
                health.OnDeath += OnEnemyDeath;
            }
        }
    }
    private void Update()
    {
        if(arenaActive) return;
        if (startingLine.OverlapPoint(player.transform.position))
        {
            StartArena();
        }
    }
    private void StartArena(){
        arenaActive = true;
        LevelEvents.RaiseArenaStarted(arenaCollider);
    }

    private void OnEnemyDeath()
    {
        enemiesAmount--;
        if (enemiesAmount <= 0)
        {
            LevelEvents.RaiseArenaCleared();
            nextArena.SetActive(true);
            Destroy(gameObject, 1f);
        }  
    }
}