using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("スピード")]
    public float wallSpeed = 20f;
    public float speedUpRate = 1f;

    [Header("正解の色")]
    public GameColor correctGameColor;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        ChooseNextCorrectColor();
    }

    public void ChooseNextCorrectColor()
    {
        correctGameColor = (GameColor)Random.Range(0, 12);
    }

    public void OnCorrect()
    {
        wallSpeed += speedUpRate;
        ChooseNextCorrectColor();
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
    }

    // GameColor → Unity Color 変換
    public Color GetUnityColor(GameColor gc)
    {
        switch (gc)
        {
            case GameColor.Aka: return Color.red;
            case GameColor.Orenji: return new Color(1f, 0.5f, 0f);
            case GameColor.Kiiro: return Color.yellow;
            case GameColor.Kimidori: return new Color(0.7f, 1f, 0.3f);
            case GameColor.Midori: return Color.green;
            case GameColor.Aomidori: return new Color(0f, 1f, 0.7f);
            case GameColor.Ao: return Color.cyan;
            case GameColor.Aomurasaki: return new Color(0.3f, 0.3f, 1f);
            case GameColor.Murasaki: return new Color(0.6f, 0f, 1f);
            case GameColor.Akamurasaki: return new Color(1f, 0f, 0.6f);
            case GameColor.Kuro: return Color.black;
            case GameColor.Haiiro: return Color.gray;
        }
        return Color.white;
    }

    public GameColor GetRandomGameColorExcept(GameColor except)
    {
        GameColor gc;
        do
        {
            gc = (GameColor)Random.Range(0, 12);
        }
        while (gc == except);

        return gc;
    }
}
