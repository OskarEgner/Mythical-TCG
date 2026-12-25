using UnityEngine;
using System.Collections.Generic;

public class HandManager : MonoBehaviour
{
    public int cardAmount;

    TurnManager turnManager;

    [Header("Lists")]
    [SerializeField] List<GameObject> deck = new();

    public List<GameObject> hand = new();

    public List<GameObject> discardPile = new();

    [Header("Card Tags")]
    [SerializeField] string itemTag;
    [SerializeField] string creatureTag;
    [SerializeField] string attachPowerTag;
    [SerializeField] string usePowerTag;

    [Header("Card Scroller")]
    [SerializeField] GameObject scrollers;
    [SerializeField] GameObject creatureScroller;
    [SerializeField] GameObject itemScroller;
    [SerializeField] GameObject powersScroller;
    
    bool handVisable;

    private void Awake()
    {
        turnManager = GetComponentInParent<TurnManager>();
        RandomizeHand();
    }
    public void RandomizeHand()
    {
        for (int i = 0; i < cardAmount; i++)
        {
            GameObject card = deck[(int)Random.Range(0, deck.Count - 1)];
            deck.Remove(card);
            hand.Add(card);

            if (card.tag == creatureTag)
                card = Instantiate(card, creatureScroller.transform);
            if (card.tag == attachPowerTag || card.tag == usePowerTag)
                card = Instantiate(card, powersScroller.transform);
            if (card.tag == itemTag)
                card = Instantiate(card, itemScroller.transform);
        }
    }
    public void ToggleHandView()
    {
        if (turnManager.isTurn)
        {
            handVisable = scrollers.activeSelf;
            scrollers.SetActive(!handVisable);
        }
    }
    public void DrawCard()
    {

    }
    public void DiscardCard()
    {

    }
}
