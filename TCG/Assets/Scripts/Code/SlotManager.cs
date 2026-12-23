using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SlotManager : MonoBehaviour
{
    public List<ResourceType> resources = new();

    [Header("Creature")]
    [SerializeField] GameObject creatureSlot;

    [Header("health")]
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] UnityEngine.UI.Image healthImage;
    public int health;

    [Header("Power")]
    [SerializeField] GameObject powerSlot;

    [Header("Debuff")]
    [SerializeField] GameObject debuffSlot;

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
        healthText.text = health.ToString();
    }
    public void UpdateHealth(int change)
    {
        if (creature == null) return;

        health = Mathf.Clamp(health += change, 0, creature.maxHealth);

        healthText.text = health.ToString();
    }
}
