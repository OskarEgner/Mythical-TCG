using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SlotManager : MonoBehaviour
{
    [Header("Creature")]
    public GameObject creatureSlot;

    [Header("health")]
    public UnityEngine.UI.Image healthImage;
    public int health;

    TextMeshProUGUI healthText;

    [Header("Resources")]
    public List<ResourceType> resources = new();
    public List<GameObject> resourceCards;

    [Header("Power")]
    public GameObject powerSlot;

    [Header("Debuff")]
    public GameObject debuffSlot;

    public Card creature;

    void Awake()
    {
        updateCreature();
    }
    public void updateCreature()
    {
        creature = creatureSlot.GetComponentInChildren<Card>();
        if (creature == null) return;

        if (creature.newCard)
        {
            health = creature.maxHealth;
            creature.newCard = false;
        } 
        healthText = gameObject.transform.GetChild(7).GetComponentInChildren<TextMeshProUGUI>();
        healthText.text = health.ToString();
    }
    public void UpdateHealth(int change)
    {
        if (creature == null) return;

        health = Mathf.Clamp(health += change, 0, creature.maxHealth);

        healthText.text = health.ToString();

        if (health <= 0)
        {
            KillCreature();
        }
    }
    public void KillCreature()
    {
        GameObject powerCard = powerSlot.GetComponentInChildren<CardGrabber>().gameObject;

        Destroy(creature.gameObject);
        Destroy(powerCard);
        
        foreach (GameObject obj in resourceCards)
        {
            obj.GetComponent<Resource>().RemoveResource();
        }

        healthText.text = "---";
    }
}
