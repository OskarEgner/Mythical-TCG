using UnityEngine;

public class PowerSlot : MonoBehaviour, ISlot
{
    CardType type = CardType.UsePower;

    GameObject powerCard;

    public void PhaseCheck(Transform t)
    {
        Debug.Log("huh");
        CardGrabber cardGrab = t.GetComponent<CardGrabber>();

        if (type == CardType.UsePower)
        {
            Debug.Log("heh");
            TakeCard(t, cardGrab);
            return;
        }
    }
    public void TakeCard(Transform t, CardGrabber cardGrab)
    {
        if (t.gameObject.tag != type.ToString())
        {
            Failed(t, cardGrab);
            return;
        }
        if (t.gameObject.tag == type.ToString())
        {
            Succeed(t);
        }
    }
    void Failed(Transform t, CardGrabber cardGrab)
    {
        t.position = cardGrab.startPos;
        t.SetParent(cardGrab.startParent);
    }
    void Succeed(Transform t)
    {
        powerCard = Instantiate(t.gameObject, transform);

        powerCard.GetComponent<CardGrabber>().enabled = false;
        powerCard.transform.localPosition = Vector2.zero;
        powerCard.transform.GetComponent<RectTransform>().sizeDelta = transform.GetComponent<RectTransform>().sizeDelta;

        Destroy(t.gameObject);
    }
    public void UsePower()
    {

        Destroy(powerCard);
    }
}
