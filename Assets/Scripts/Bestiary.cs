using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Bestiary : MonoBehaviour
{
    public Image enemyPortrait;
    public Sprite newPortrait;
    public Vector2 newSize = new Vector2(300, 200);
    public Image enemyTarot;
    public Sprite newTarot;

    public TMP_Text textBackground;
    public TMP_Text textName;
    public TMP_Text textStats;
    public TMP_Text textArcana;

    public Button buttonMonster;   
    
    [TextArea]
    public string newBackground;
    public string newName;
    [TextArea]
    public string newStats;
    public string newArcana;

    void Start()
    {
        buttonMonster.onClick.AddListener(ChangeText);
    }

    void ChangeText()
    {
        enemyPortrait.sprite = newPortrait;
        enemyPortrait.rectTransform.sizeDelta = newSize;
        enemyTarot.sprite = newTarot;

        textBackground.text = newBackground;
        textName.text = newName;
        textStats.text = newStats;
        textArcana.text = newArcana;
    }
}