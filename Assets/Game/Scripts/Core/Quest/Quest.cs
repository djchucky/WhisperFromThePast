using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Quest", menuName = "ScriptableObjects/CreateQuest", order = 2)] [System.Serializable]


public class Quest : ScriptableObject
{
    public bool isActive;
    public string description;
    public bool isReached;
}
