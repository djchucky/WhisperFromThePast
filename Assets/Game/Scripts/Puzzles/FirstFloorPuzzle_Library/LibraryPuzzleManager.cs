using FPS.Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LibraryPuzzleManager : MonoBehaviour, I_Interact
{
    [Header("Puzzle Objects")]
    [SerializeField] GameObject CanvasLibraryPuzzle;
    [SerializeField] TMP_Text taskPuzzleText;
    [SerializeField] List<GameObject> booksSlots;
    [SerializeField] List<Button> buttonsPuzzle;
    [SerializeField] GameObject TimerPuzzleCanvas;
    [SerializeField] Door[] doors;

    [Space(10)]
    [Header("Sound Effect")]
    [SerializeField] AudioClip selectSound;
    [SerializeField] AudioClip insertItem;

    private int currentIndex = 0;

    private bool hasPuzzleTriggered;
    private bool isPuzzleOpened;
    private bool isPuzzleCompleted = false;
    public bool IsPuzzleCompleted { get { return isPuzzleCompleted; } }

    private Mover playerMover;
    private AudioManager audiomanager;
    private PlayerHand hand;

    void Start()
    {
        playerMover = FindAnyObjectByType<Mover>();
        audiomanager = FindAnyObjectByType<AudioManager>();
        hand = FindAnyObjectByType<PlayerHand>();

        if (playerMover == null)
        {
            Debug.LogError("Player Mover is null");
        }       
    }

    void Update()
    {
        HandleInput();
        
    }

    public void Interact()
    {
        if (!isPuzzleOpened && !isPuzzleCompleted)
        {           
            OpenPuzzle();
        }
    }

    private void HandleInput()
    {
        if (!isPuzzleOpened) return;

        KeyCode pressedKey = KeyCode.None;

        if (Input.GetKeyDown(KeyCode.LeftArrow)) pressedKey = KeyCode.LeftArrow;
        else if (Input.GetKeyDown(KeyCode.RightArrow)) pressedKey = KeyCode.RightArrow;
        else if (Input.GetKeyDown(KeyCode.Return)) pressedKey = KeyCode.Return;

        switch (pressedKey)
        {
            case KeyCode.LeftArrow:
                audiomanager.PlaySfxEffect(selectSound, 0.5f);
                MoveSelection(-1);
                break;

            case KeyCode.RightArrow:
                audiomanager.PlaySfxEffect(selectSound, 0.5f);
                MoveSelection(1);
                break;

            case KeyCode.Return:
                if (currentIndex == 5)
                {
                    audiomanager.PlaySfxEffect(selectSound, 0.5f);
                    ClosePuzzle();
                }
                else
                {                  
                    if (booksSlots[currentIndex].transform.childCount <=0)
                    {
                        PlaceBook();
                        UpdateTextCanvas();
                    }
                    else
                    {
                        RemoveBook();
                        UpdateTextCanvas();
                    }
                }
                break;

            default:
                break;
        }
    }

    private void RemoveBook()
    {
        if (hand.transform.childCount <= 0)
        {
            Transform book = booksSlots[currentIndex].transform.GetChild(0);
            book.SetParent(hand.transform);
            book.transform.localPosition = Vector3.zero;
        }
    }

    private void PlaceBook()
    {
        if (hand.HasBookInHand() && booksSlots[currentIndex].transform.childCount <= 0 )
        {
            Transform book = hand.transform.GetChild(0);

            // Controlla se l'indice corrente è valido
            if (book != null && currentIndex < booksSlots.Count)
            {
                // Salva la scala globale originale del libro
                Vector3 originalGlobalScale = book.lossyScale;

                // Cambia il parent del libro mantenendo la posizione globale
                book.SetParent(booksSlots[currentIndex].transform, false);

                // Ripristina la scala globale del libro
                Vector3 parentGlobalScale = book.parent.lossyScale;
                book.localScale = new Vector3(
                    originalGlobalScale.x / parentGlobalScale.x,
                    originalGlobalScale.y / parentGlobalScale.y,
                    originalGlobalScale.z / parentGlobalScale.z
                );

                float yOffset = -0.56f;
                // Posiziona il libro esattamente alla posizione del nuovo parent
                book.localPosition = Vector3.zero + new Vector3(0, yOffset, 0);
                book.localRotation = Quaternion.identity;

                audiomanager.PlaySfxEffect(insertItem, 0.5f);

                StartCoroutine(CheckPuzzleCompletition());
                               
            }

            else
            {
                Debug.LogError("Il libro è null o currentIndex è fuori dai limiti.");
            }
        }
        else
        {
            Debug.LogError("Nessun libro in mano.");
        }
    }

    private void MoveSelection(int direction)
    {
        currentIndex = Mathf.Clamp(currentIndex + direction, 0, buttonsPuzzle.Count - 1);
        UpdateButtonSelection();
        UpdateTextCanvas();
    }

    private void OpenPuzzle()
    {
        
        if (!hasPuzzleTriggered)
        {
            gameObject.layer = 2;
            
            LockDoors();
            CinematicTrigger cinematicTrigger = GameObject.Find("PuzzleStartSequence").GetComponent<CinematicTrigger>();
            cinematicTrigger.PlayCinematic();
            StartCoroutine(OpenPuzzleAfterCinematic());
        }

        else
        {

            gameObject.layer = 2;
            CanvasLibraryPuzzle.SetActive(true);
            DisablePlayer(true);
            currentIndex = 0;
            isPuzzleOpened = true;
            UpdateButtonSelection();
        }

        
    }

    private void LockDoors()
    {
        
        foreach (Door door in doors) //lock the doors of the room
        {
            if(door.IsOpen)
            {
                door.CloseDoor();
                door.DoorStatus = DoorState.Locked;
                door.DoorTypeKey = KeyType.Broken;
                door.HasKey = false;
            }
            
        }
    }

    public void ClosePuzzle()
    {
        gameObject.layer = 0;
        CanvasLibraryPuzzle.SetActive(false);
        DisablePlayer(false);
        isPuzzleOpened = false;
    }

    private void DisablePlayer(bool disable)
    {
        playerMover.CanMove = !disable;
    }

    private void UpdateButtonSelection()
    {
        for (int i = 0; i < buttonsPuzzle.Count; i++)
        {
            ColorBlock colors = buttonsPuzzle[i].colors;
            colors.normalColor = new Color(1, 1, 1, 0);

            TMP_Text buttonText = buttonsPuzzle[i].GetComponentInChildren<TMP_Text>(buttonsPuzzle[i]);
            buttonText.color = Color.white;

            if (i == currentIndex)
            {
                buttonText.color = new Color(1, 0, 0, 1);


            }
            else
            {
                buttonText.color = Color.white;
            }

            buttonsPuzzle[i].colors = colors;
        }
    }

    private void UpdateTextCanvas()
    {
        if (booksSlots[currentIndex].transform.childCount <= 0)
        {
            taskPuzzleText.text = "Where do you want to place the book?";
        }
        else
        {
            taskPuzzleText.text = "Take book in Hand";
        }
    }

    private bool CheckBookSlots()
    {
        for (int i = 0; i < booksSlots.Count; i++)
        {
            bool isCorrect = booksSlots[i].GetComponent<BookSlot>().IsBookCorrect;

            if (!isCorrect)
            {
                return false;
            }
        }
        return true;
    }

    IEnumerator CheckPuzzleCompletition()
    {
        yield return new WaitForSeconds(0.2f);
        if (CheckBookSlots())
        {
            Debug.Log("Puzzle completed!");
            ClosePuzzle();
            isPuzzleCompleted = true;
            this.gameObject.layer = 2;
            UnlockDoors();
            this.enabled = false;

        }
        else
        {
            Debug.Log("Puzzle not completed");
            ClosePuzzle();
        }
    }

    private void UnlockDoors()
    {
        foreach (Door door in doors)
        {
            door.DoorTypeKey = KeyType.OldKey;
            door.DoorStatus = DoorState.Unlocked;
        }
    }//Sblocca le porte quando finisce il puzzle

    public void OpenDoors()
    {
        foreach (Door door in doors)
        {
            door.OpenDoor();
            door.HasKey = true;
        }
    }

    IEnumerator OpenPuzzleAfterCinematic()
    {
        yield return new WaitForSeconds(9.3f);
        hasPuzzleTriggered = true;
        TimerPuzzleCanvas.gameObject.SetActive(true);
        CanvasLibraryPuzzle.SetActive(true);
        DisablePlayer(true);
        currentIndex = 0;
        isPuzzleOpened = true;
        UpdateButtonSelection();
    }

}
