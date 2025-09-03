using UnityEngine;

public class Book : MonoBehaviour, I_Interact
{
    [SerializeField] private string bookName;
    public string BookName { get { return bookName; } }
    [SerializeField] private Transform handTransform;
    [SerializeField] private float throwSpeed = 10f;

    private Rigidbody rb;
    private UI_Data uiData;
    private PlayerHand hand;

    private void Start()
    {
        hand = FindAnyObjectByType<PlayerHand>();
        rb = GetComponent<Rigidbody>();
        uiData = GetComponent<UI_Data>();
        uiData.InteractText = "Take " + "''"+ bookName + "''";
    }

    public void Interact()
    {
        
        if(hand == null)
        {
            Debug.Log("Hand is null");
        }
        if (!hand.HasItemInHand())
            PickItem();
        else
            return;
    }

    private void Update()
    {
        
        if (IsItemInHand() && Input.GetKeyDown(KeyCode.G))
        {
            DropItem();
        }
    }

    private void PickItem()
    {
        uiData.ActionString = "You have picked up " + bookName;
        SetItemState(inHand: true);
        transform.SetParent(handTransform);
        ResetTransform();
    }

    private void DropItem()
    {
        SetItemState(inHand: false);
        transform.SetParent(null);
        rb.constraints = RigidbodyConstraints.None;
        transform.position += transform.forward * 0.5f;
        rb.AddForce(transform.forward * throwSpeed, ForceMode.Impulse);
    }

    private void SetItemState(bool inHand)
    {
        gameObject.layer = inHand ? 2 : 0;
        rb.isKinematic = inHand;
        rb.useGravity = !inHand;
        rb.constraints = inHand ? RigidbodyConstraints.FreezeRotation : RigidbodyConstraints.None;
    }

    private void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    private bool IsItemInHand()
    {
        return transform.parent == handTransform;
    }
}
