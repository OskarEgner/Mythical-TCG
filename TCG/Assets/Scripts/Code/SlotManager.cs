using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SlotManager : MonoBehaviour
{
    TurnManager _turnManager;
    CardSwapper _cardSwapper;
    public bool _isActiveSlot;

    [Header("Creature")]
    public GameObject _creatureSlot;

    [Header("health")]
    public UnityEngine.UI.Image _healthImage;
    public int _health;

    TextMeshProUGUI _healthText;

    [Header("Resources")]
    public List<ResourceType> _resources = new();
    public List<GameObject> _resourceCards;

    [Header("Power")]
    public GameObject _powerSlot;

    [Header("Debuff")]
    public GameObject _debuffSlot;

    public Card _creature;

    void Awake()
    {
        _turnManager = GetComponentInParent<TurnManager>();
        _cardSwapper = GetComponentInParent<CardSwapper>();
        updateCreature();
    }
    public void updateCreature()
    {
        _creatureSlot = transform.Find("CreatureSlot").gameObject;
        _healthImage = transform.Find("HealthSlot").GetComponent<UnityEngine.UI.Image>();
        _powerSlot = transform.Find("PowerSlot").gameObject;
        _debuffSlot = transform.Find("DebuffSlot").gameObject;

        if (_healthImage != null) _healthText = _healthImage.GetComponentInChildren<TextMeshProUGUI>();

        _creature = _creatureSlot.GetComponentInChildren<Card>();
       
        if (_creature == null) return;

        if (_creature.newCard)
        {
            _health = _creature.maxHealth;
            _creature.newCard = false;
        }

        _resources.Clear();
        _resourceCards.Clear();

        foreach (Transform child in transform.GetComponentInChildren<Transform>())
        {
            if (child.GetComponentInChildren<IResUpd>() != null) child.GetComponentInChildren<IResUpd>().UpdateResources();
        }

        _healthText.text = _health.ToString();
    }
    public void UpdateHealth(int change)
    {
        if (_creature == null) return;

        _health = Mathf.Clamp(_health += change, 0, _creature.maxHealth);

        _healthText.text = _health.ToString();

        if (_health <= 0)
        {
            KillCreature();
        }
    }
    public void KillCreature()
    {
        GameObject powerCard = null;

        if (_powerSlot.transform.childCount > 0) powerCard = _powerSlot.GetComponentInChildren<CardGrabber>().gameObject;

        _turnManager.totalCreatures.Remove(_creature.gameObject);
        Destroy(_creature.gameObject);
        if (powerCard != null) Destroy(powerCard);
        
        foreach (GameObject obj in _resourceCards)
        {
            obj.GetComponent<Resource>().RemoveResource();
        }

        if (_turnManager.totalCreatures.Count > 0) _cardSwapper.ForceSwap();

        _healthText.text = "---";
    }
}
