using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class QuestGiver : MonoBehaviour
{
    [SerializeField] public Quest _quest;
    [SerializeField] TMP_Text questText;
    QuestController questController;
    GameObject questUI;


    private void Start()
    {
        InitializeObjects();
    }

    private void InitializeObjects()
    {
        questController = FindAnyObjectByType<QuestController>();
        if (questController == null)
        {
            Debug.Log("QuestController is null");
        }
        questUI = GameObject.Find("UI/QuestCanvas");
        if (questUI == null)
        {
            Debug.Log("questUI is null");
        }

        questText.text = GameObject.Find("UI/QuestCanvas/QuestText").GetComponent<TMP_Text>().text;
    }

    public void ActivateQuestUI()
    {        
        questText.GetComponent<Animator>().SetTrigger("FadeIn");
    }

    public void UpdateQuest(Quest quest)
    {
        ActivateQuestUI();
        quest.isReached = false;
        quest.isActive = true;
        questController.quest = _quest;
        questText.text = _quest.description;
        
    }

    public void QuestCompleted()
    {
        if(_quest != null)
        {
            questController.quest.isReached = true;
            questController.quest.isActive = false;
        }
    }



}
