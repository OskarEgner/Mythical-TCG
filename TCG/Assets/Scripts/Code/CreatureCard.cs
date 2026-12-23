using TMPro;
using UnityEngine;

public class Card : MonoBehaviour
{
    public bool newCard = true;

    [Header("Health")]
    [SerializeField] TextMeshProUGUI maxHealthText;
    public int maxHealth;

    [Header("Light Attack")]
    [SerializeField] TextMeshProUGUI lightText;
    public ResourceType[] lightReq;
    public string lightName;
    public int lightDamage;

    [Header("Heavy Attack")]
    [SerializeField] TextMeshProUGUI heavyText;
    public ResourceType[] heavyReq;
    public string heavyName;
    public int heavyDamage;

    void Awake()
    {
        maxHealthText.text = maxHealth.ToString();
        lightText.text = lightName + ": " + lightDamage.ToString();
        heavyText.text = heavyName + ": " + heavyDamage.ToString();
    }
}
