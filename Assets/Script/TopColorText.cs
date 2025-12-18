using UnityEngine;
using UnityEngine.UI;

public class TopColorText : MonoBehaviour
{
    public Text colorText;

    void Update()
    {
        GameColor gc = GameManager.Instance.correctGameColor;
        colorText.text = GetName(gc);
        colorText.color = GameManager.Instance.GetUnityColor(gc);
    }

    string GetName(GameColor gc)
    {
        switch (gc)
        {
            case GameColor.Aka: return "‚ ‚©";
            case GameColor.Orenji: return "‚¨‚ê‚ñ‚¶";
            case GameColor.Kiiro: return "‚«‚¢‚ë";
            case GameColor.Kimidori: return "‚«‚Ý‚Ç‚è";
            case GameColor.Midori: return "‚Ý‚Ç‚è";
            case GameColor.Aomidori: return "‚ ‚¨‚Ý‚Ç‚è";
            case GameColor.Ao: return "‚ ‚¨";
            case GameColor.Aomurasaki: return "‚ ‚¨‚Þ‚ç‚³‚«";
            case GameColor.Murasaki: return "‚Þ‚ç‚³‚«";
            case GameColor.Akamurasaki: return "‚ ‚©‚Þ‚ç‚³‚«";
            case GameColor.Kuro: return "‚­‚ë";
            case GameColor.Haiiro: return "‚Í‚¢‚¢‚ë";
        }
        return "";
    }
}
