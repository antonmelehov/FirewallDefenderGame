using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    public enum GameState
    {
        WaitingToStart,
        Playing,
        GameOver
    }

    [Header("State")]
    public GameState currentState = GameState.WaitingToStart;

    [Header("Server Health")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Score")]
    public int score = 0;
    public int virusKillPoints = 10;
    public int friendlyPenalty = 5;

    [Header("Threat Level")]
    [Range(0f, 1f)]
    public float threatLevel = 0f;
    public float baseThreatIncreasePerSecond = 0.01f;
    public float virusDestroyedThreatChange = -0.05f;
    public float friendlyDestroyedThreatChange = 0.05f;
    public float virusReachedServerThreatChange = 0.2f;

    [Header("Visual")]
    public SpriteRenderer backgroundRenderer;
    public Color safeColor = new Color(0.05f, 0.07f, 0.15f);
    public Color dangerColor = new Color(0.25f, 0.0f, 0.0f);

    [Header("References")]
    public UIManager uiManager;
    public PacketSpawner packetSpawner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        currentHealth = maxHealth;
        threatLevel = 0f;

        if (backgroundRenderer != null)
        {
            safeColor = backgroundRenderer.color;
        }
    }

    private void Start()
    {
        currentState = GameState.WaitingToStart;

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
            uiManager.UpdateHealth(currentHealth, maxHealth);
            uiManager.HideGameOver();
            uiManager.ShowStart();
        }

        if (packetSpawner != null)
        {
            packetSpawner.SetSpawningActive(false);
        }

        UpdateVisualsByThreat();
    }

    private void Update()
    {
        if (currentState == GameState.WaitingToStart)
        {
            if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
            {
                StartGame();
            }
            return;
        }

        if (currentState != GameState.Playing)
            return;

        ChangeThreat(baseThreatIncreasePerSecond * Time.deltaTime);
    }

    private void StartGame()
    {
        currentState = GameState.Playing;

        score = 0;
        currentHealth = maxHealth;
        threatLevel = 0f;

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
            uiManager.UpdateHealth(currentHealth, maxHealth);
            uiManager.HideStart();
        }

        ClearAllPackets();

        if (packetSpawner != null)
        {
            packetSpawner.SetSpawningActive(true);
        }

        UpdateVisualsByThreat();
        Debug.Log("Game started (Tap to Play)");
    }

    public void ChangeThreat(float delta)
    {
        threatLevel += delta;
        threatLevel = Mathf.Clamp01(threatLevel);
        UpdateVisualsByThreat();
        // Debug.Log($"Threat = {threatLevel}");
    }

    private void UpdateVisualsByThreat()
    {
        if (backgroundRenderer != null)
        {
            backgroundRenderer.color = Color.Lerp(safeColor, dangerColor, threatLevel);
        }
    }

    public void OnPacketClicked(Packet packet)
    {
        if (currentState != GameState.Playing)
            return;

        if (packet.isVirus)
        {
            OnVirusDestroyed();
        }
        else
        {
            OnFriendlyDestroyed();
        }
    }

    private void OnVirusDestroyed()
    {
        score += virusKillPoints;

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }

        ChangeThreat(virusDestroyedThreatChange);

        Debug.Log($"Virus destroyed! Score = {score}, Threat = {threatLevel}");
    }

    private void OnFriendlyDestroyed()
    {
        score = Mathf.Max(0, score - friendlyPenalty);

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }

        ChangeThreat(friendlyDestroyedThreatChange);

        Debug.Log($"Friendly packet destroyed! Score = {score}, Threat = {threatLevel}");
    }

    public void OnVirusReachedServer(Packet packet)
    {
        if (currentState != GameState.Playing)
            return;

        currentHealth--;

        if (uiManager != null)
        {
            uiManager.UpdateHealth(currentHealth, maxHealth);
        }

        ChangeThreat(virusReachedServerThreatChange);

        Debug.Log($"Virus reached the server! Health = {currentHealth}, Threat = {threatLevel}");

        if (currentHealth <= 0)
        {
            Debug.Log("GAME OVER (health is 0)");
            HandleGameOver();
        }
    }

    private void HandleGameOver()
    {
        currentState = GameState.GameOver;

        if (packetSpawner != null)
        {
            packetSpawner.SetSpawningActive(false);
        }

        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    public void RestartGame()
    {
        score = 0;
        currentHealth = maxHealth;
        threatLevel = 0f;

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
            uiManager.UpdateHealth(currentHealth, maxHealth);
            uiManager.HideGameOver();
            uiManager.HideStart();
        }

        ClearAllPackets();

        currentState = GameState.Playing;

        if (packetSpawner != null)
        {
            packetSpawner.SetSpawningActive(true);
        }

        UpdateVisualsByThreat();
        Debug.Log("Game restarted");
    }

    private void ClearAllPackets()
    {
        Packet[] packets = FindObjectsOfType<Packet>();
        foreach (var packet in packets)
        {
            Destroy(packet.gameObject);
        }
    }
}
