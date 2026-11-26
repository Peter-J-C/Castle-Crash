using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game")]
    [SerializeField] private int startingAmmo = 3;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text messageText;

    private int score;
    private int ammoRemaining;

    public int AmmoRemaining => ammoRemaining;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        ammoRemaining = startingAmmo;
        RefreshUI();
    }

    public bool TryUseAmmo()
    {
        if (ammoRemaining <= 0) return false;
        ammoRemaining--;
        RefreshUI();
        if (ammoRemaining == 0) SetMessage("Out of ammunition! Press RESET.");
        return true;
    }

    public void AddScore(int points)
    {
        score += Mathf.Max(0, points);
        RefreshUI();
    }

    public void SetMessage(string message)
    {
        if (messageText != null) messageText.text = message;
    }

    public void ResetGame()
    {
        score = 0;
        ammoRemaining = startingAmmo;
        foreach (CastleBlock block in FindObjectsByType<CastleBlock>(FindObjectsSortMode.None))
            block.ResetBlock();
        foreach (Projectile projectile in FindObjectsByType<Projectile>(FindObjectsSortMode.None))
            projectile.ResetProjectile();
        foreach (CatapultController catapult in FindObjectsByType<CatapultController>(FindObjectsSortMode.None))
            catapult.ResetCatapult();
        SetMessage("Knock down the castle!");
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (scoreText != null) scoreText.text = $"SCORE: {score}";
        if (ammoText != null) ammoText.text = $"AMMO: {ammoRemaining}";
    }
}
