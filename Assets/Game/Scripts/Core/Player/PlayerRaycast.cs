using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Unity.VisualScripting;

public class PlayerRaycast : MonoBehaviour
{
    [SerializeField] private float interactDistance = 10f;
    [SerializeField] private float sphereRadius = 0.5f;

    private GameManager gameManager;

    private Camera mainCamera;
    private Canvas interactCanvas;

    private GameObject ObjectsTextIActionCanvas;

    private TMP_Text ObjectsTextActionInteraction;
    private TMP_Text interactText;

    private RawImage crosshair;

    private bool isInteracting = false;

    private Coroutine interactionCoroutine;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();  
        if(gameManager == null )
        {
            Debug.Log("Game manager is null on Raycast");
        }

        StartParameters();
    }

    private void StartParameters()
    {
        mainCamera = Camera.main;

        interactCanvas = GameObject.Find("UI/InteractCanvas").GetComponent<Canvas>();
        if (interactCanvas != null)
        {
            interactCanvas.enabled = false;
        }
        else
        {
            Debug.LogError("InteractCanvas non trovato!");
            return;
        }

        ObjectsTextIActionCanvas = GameObject.Find("UI/InteractCanvas/Interaction_Text_Obects");
        if (ObjectsTextIActionCanvas != null)
        {
            ObjectsTextActionInteraction = ObjectsTextIActionCanvas.GetComponent<TMP_Text>();
            ObjectsTextIActionCanvas.SetActive(false);
        }
        else
        {
            Debug.LogError("InteractTextObjetCanvas non trovato!");
            return;
        }

        interactText = GameObject.Find("UI/InteractCanvas/Interact_Text").GetComponent<TMP_Text>();

        crosshair = GameObject.Find("UI/CrosshairCanvas/Crosshair").GetComponent<RawImage>();
        if (crosshair == null)
        {
            Debug.LogError("Crosshair non trovato!");
        }
    }

    private void FixedUpdate()
    {
        /*if (gameManager.IsGameOver()) return;
        Interact();*/
    }

    private void Update()
    {
        if (gameManager.IsGameOver()) return;
        Interact();
    }

    private void Interact()
    {
        RaycastHit hit;
        Vector3 origin = mainCamera.transform.position;
        Vector3 fwd = mainCamera.transform.forward;

        if (ProcessRaycast(out hit, origin, fwd))
        {
            //Se il Raycast colpisce qualcosa ---> HandleInteraction
            HandleInteraction(hit); 
        }
        else
        {
            if (ObjectsTextIActionCanvas != null)
            {
                ObjectsTextIActionCanvas.SetActive(false);
            }
            if (interactCanvas != null)
            {
                interactCanvas.enabled = false;
            }
            HighlightCrosshair(false);
        }
    }

    private bool ProcessRaycast(out RaycastHit hit, Vector3 origin, Vector3 fwd)
    {
        return Physics.SphereCast(origin, sphereRadius, fwd, out hit, interactDistance);
    }

    private void HandleInteraction(RaycastHit hit)
    {
        I_Interact interactInterface = hit.collider.gameObject.GetComponent<I_Interact>();

        HighlightCrosshair(interactInterface != null);

        if (interactInterface == null)
        {
            if (interactCanvas != null)
            {
                interactCanvas.enabled = false;
            }
            return;
        }

        // Prendere il componente Ui_Data dell'oggetto colpito per aggiornare il canvas 
        UI_Data uiData = hit.collider.gameObject.GetComponent<UI_Data>();
        string actionString = uiData != null ? uiData.ActionString : "";

        interactText.text = uiData != null ? uiData.InteractText : "Interact";

        UpdateUIText(actionString);

        if (Input.GetKeyDown(KeyCode.E))
        {
            interactInterface.Interact();

            if (ObjectsTextIActionCanvas != null && ObjectsTextActionInteraction != null)
            {
                ObjectsTextActionInteraction.text = actionString;
                if (uiData != null && uiData.ShouldTrigger)
                {
                    ObjectsTextIActionCanvas.SetActive(true);
                }
            }
            else
            {
                Debug.LogError("interactTextObjetCanvas o textCanvasObject è null");
                return;
            }

            // Se c'è già una coroutine in esecuzione, interrompila
            if (interactionCoroutine != null)
            {
                StopCoroutine(interactionCoroutine);
            }

            // Avvia una nuova coroutine per disabilitare il testo di interazione
            interactionCoroutine = StartCoroutine(DisableInteractionText());

            isInteracting = !isInteracting;

            if (interactCanvas != null)
            {
                interactCanvas.enabled = !isInteracting;
            }
        }
    }

    private void HighlightCrosshair(bool on)
    {
        if (crosshair != null)
        {
            crosshair.color = on ? Color.red : Color.white;
        }
        else
        {
            Debug.LogError("crosshair è null");
        }
    }

    private void UpdateUIText(string text)
    {
        if (ObjectsTextActionInteraction != null)
        {
            ObjectsTextActionInteraction.text = text;
        }
        else
        {
            Debug.LogError("textCanvasObject è null");
        }

        if (interactCanvas != null)
        {
            interactCanvas.enabled = true;
        }
        else
        {
            Debug.LogError("interactCanvas è null");
        }
    }

    IEnumerator DisableInteractionText()
    {
        yield return new WaitForSeconds(1.5f);
        if (ObjectsTextIActionCanvas != null)
        {
            ObjectsTextIActionCanvas.SetActive(false);
        }
        if (ObjectsTextActionInteraction != null)
        {
            ObjectsTextActionInteraction.text = string.Empty; // Preferibile a null per evitare problemi con stringhe vuote
        }

        // Reset della coroutine quando termina
        interactionCoroutine = null;
    }
}
