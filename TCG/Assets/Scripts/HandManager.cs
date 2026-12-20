using UnityEngine;
using System.Collections.Generic;

public class HandManager : MonoBehaviour
{
    public int cardAmount;

    [SerializeField] List<GameObject> deck = new();
    [SerializeField] GameObject cardBackside;
    [SerializeField] int maxVisableCards;

    [Header("Card Scroller")]
    bool handVisable;
    [SerializeField] GameObject scrollers;

    [SerializeField] GameObject CreatureScroller;
    [SerializeField] GameObject itemScroller;
    [SerializeField] GameObject powersScroller;

    public List<GameObject> hand = new();

    public List<GameObject> discardPile = new();

    private void Awake()
    {
        RandomizeHand();
    }
    public void RandomizeHand()
    {
        for (int i = 0; i < cardAmount; i++)
        {
            GameObject card = deck[(int)Random.Range(0, deck.Count - 1)];
            deck.Remove(card);
            hand.Add(card);

            if (transform.childCount <= maxVisableCards) Instantiate(cardBackside, transform);
        }
    }
    public void ToggleHandView()
    {
        handVisable = scrollers.activeSelf;
        scrollers.SetActive(!handVisable);
    }
    public void PlayCard()
    {

    }
    public void DrawCard()
    {

    }
    public void DiscardCard()
    {

    }
}
