using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Respawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] respawnPoints;
    [SerializeField] private float Cooldown=2f;
    [Space]
    [SerializeField] private float CooldownDecreaseRate = 0.05f;
    [SerializeField] private float cooldownCap = 0.7f;
    private float timer;
    private Transform player;
    private void Awake()
    {
        player = FindAnyObjectByType<player>().transform;
    }
    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = Cooldown;
            CreateNewEnemy();
            
            Cooldown = Mathf.Max(cooldownCap, Cooldown - CooldownDecreaseRate);
        }

    }
    private void CreateNewEnemy()
    {
        int respawnPointIndex = Random.Range(0, respawnPoints.Length);
        Vector3 spawnPoint = respawnPoints[respawnPointIndex].position;
        GameObject newEnemy = Instantiate(enemyPrefab, respawnPoints[respawnPointIndex].position, Quaternion.identity);
        bool createdOnTheRight = newEnemy.transform.position.x > player.position.x;
        if(createdOnTheRight)
        newEnemy.GetComponent<Enemy>().flip();
    }

}
