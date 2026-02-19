using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MatchManager : MonoBehaviour
{
    [Header("Reglas")]
    public int maxLosses = 2;
    public float maxMatchTimeSeconds = 240f; // 4 min

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject endPanel;
    public TMP_Text endTitleText;
    public TMP_Text endDetailText;

    [Header("Nombres")]
    public string player1Name = "PLAYER 1";
    public string player2Name = "PLAYER 2";

    private int lossesP1 = 0;
    private int lossesP2 = 0;
    private float elapsed = 0f;
    private bool ended = false;

    void Start()
    {
        elapsed = 0f;
        ended = false;
        if (endPanel != null) endPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (ended) return;

        elapsed += Time.deltaTime;
        float remaining = Mathf.Max(0f, maxMatchTimeSeconds - elapsed);

        if (timerText != null)
        {
            int m = Mathf.FloorToInt(remaining / 60f);
            int s = Mathf.FloorToInt(remaining % 60f);
            timerText.text = $"{m:00}:{s:00}";
        }

        if (remaining <= 0f)
        {
            EndMatchDraw();
        }
    }

    // Llamar cuando un jugador PIERDE una ronda
    public void RegisterRoundLoss(int loserPlayerNumber)
    {
        if (ended) return;

        if (loserPlayerNumber == 1) lossesP1++;
        else if (loserPlayerNumber == 2) lossesP2++;

        if (lossesP1 >= maxLosses) EndMatchWinner(2);
        else if (lossesP2 >= maxLosses) EndMatchWinner(1);
    }

    void EndMatchWinner(int winnerPlayerNumber)
    {
        ended = true;

      //  string winnerName = (winnerPlayerNumber == 1) ? player1Name : player2Name;
        int winnerScore = (winnerPlayerNumber == 1) ? lossesP2 : lossesP1; // puntaje = derrotas del rival
        string timeStr = FormatTime(elapsed);

        if (endPanel != null) endPanel.SetActive(true);
     //   if (endTitleText != null) endTitleText.text = $"GANADOR: {winnerName}";
        if (endDetailText != null) endDetailText.text = $"Puntaje: {winnerScore}\nTiempo: {timeStr}";

        Time.timeScale = 0f;
    }

    void EndMatchDraw()
    {
        ended = true;

        if (endPanel != null) endPanel.SetActive(true);
        if (endTitleText != null) endTitleText.text = "DERROTA DOBLE";
        if (endDetailText != null) endDetailText.text = "Se acabó el tiempo (04:00).\nAmbos jugadores pierden.";

        Time.timeScale = 0f;
    }

    public void RestartMatch()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }
}
