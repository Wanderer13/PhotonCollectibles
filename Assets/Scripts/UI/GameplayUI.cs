using UnityEngine;
using TMPro;

public class GameplayUI : MonoBehaviour
{
    public static GameplayUI Instance;

    [SerializeField] private TextMeshProUGUI _scoresLabel;

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateScores(int current, int total)
    {
        _scoresLabel.text = $"Collected: {current}/{total}";
    }
}