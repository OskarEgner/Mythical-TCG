using UnityEngine;
using UnityEngine.InputSystem;

public class CardGrabber : MonoBehaviour
{
    public Transform startParent;
    public Vector3 startPos;
    HandManager handManager;
    Transform canvasTrans;

    public bool grabbable;
    bool grabbed = false;


    void Start()
    {
        handManager = GetComponentInParent<TurnManager>().GetComponentInChildren<HandManager>();
        canvasTrans = FindAnyObjectByType<Canvas>().transform;
    }
    void FixedUpdate()
    {
        Vector2 mouseVec = InputSystem.actions.FindAction("Point").ReadValue<Vector2>();
        
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(mouseVec);

        if (grabbed) transform.position =  mousePos;
    }

    public void GetGrabbed()
    {
        handManager.ToggleHandView();

        startPos = transform.position;
        startParent = transform.parent;

        transform.SetParent(canvasTrans);
        grabbed = true;
    }
    public void LetGo()
    {
        grabbed = false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.zero);

        if (hit.collider == null)
        {
            transform.position = startPos;
            transform.SetParent(startParent);
            return;
        }

        if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Slot"))
        {
            hit.transform.GetComponent<ISlot>().PhaseCheck(transform);   
        }
    }
}
