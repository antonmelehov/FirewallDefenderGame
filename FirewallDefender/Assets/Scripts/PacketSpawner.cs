using UnityEngine;

public class PacketSpawner : MonoBehaviour
{
    [Header("References")]
    public Packet packetPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public float minSpawnInterval = 0.3f;
    public float maxSpawnInterval = 1.2f;

    [Range(0f, 1f)] public float minVirusChance = 0.2f;
    [Range(0f, 1f)] public float maxVirusChance = 0.7f;

    public float minPacketSpeed = 2f;
    public float maxPacketSpeed = 5f;

    [Header("State")]
    public bool isSpawning = true;

    private float spawnTimer = 0f;

    private void Update()
    {
        if (!isSpawning)
            return;

        if (spawnPoints == null || spawnPoints.Length == 0 || packetPrefab == null)
            return;

        float threat = 0f;
        if (GameController.Instance != null)
        {
            threat = GameController.Instance.threatLevel;
        }

        float currentSpawnInterval = Mathf.Lerp(maxSpawnInterval, minSpawnInterval, threat);
        float currentVirusChance = Mathf.Lerp(minVirusChance, maxVirusChance, threat);
        float currentPacketSpeed = Mathf.Lerp(minPacketSpeed, maxPacketSpeed, threat);

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= currentSpawnInterval)
        {
            SpawnPacket(currentVirusChance, currentPacketSpeed);
            spawnTimer = 0f;
        }
    }

    private void SpawnPacket(float virusChance, float packetSpeed)
    {
        int index = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[index];

        Packet newPacket = Instantiate(packetPrefab, spawnPoint.position, Quaternion.identity);

        bool isVirus = Random.value < virusChance;
        newPacket.isVirus = isVirus;

        newPacket.speed = packetSpeed;

        var sr = newPacket.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = isVirus ? Color.red : Color.green;
        }
    }

    public void SetSpawningActive(bool active)
    {
        isSpawning = active;
        if (!active)
        {
            spawnTimer = 0f;
        }
    }
}
