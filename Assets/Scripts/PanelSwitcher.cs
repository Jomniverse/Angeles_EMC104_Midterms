using UnityEngine;
using UnityEngine.UI;


public class PanelSwitcher : MonoBehaviour
{
    public GameObject originalPanel;   
    public GameObject newPanel;        
    public Button switchButton;        

    void Start()
    {
        switchButton.onClick.AddListener(SwitchPanels);
    }

    void SwitchPanels()
    {
        originalPanel.SetActive(false);
        newPanel.SetActive(true);
    }
}