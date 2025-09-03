using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookSlot : MonoBehaviour
{
    [SerializeField] bool isBookCorrect;
    public bool IsBookCorrect { get {  return isBookCorrect; } }
    [SerializeField] string correctBookName;


    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Book")
        {
            Book book = other.GetComponent<Book>();
            if(book.BookName == correctBookName)
            {
                isBookCorrect = true;
            }
        }
        else
        {
            isBookCorrect =false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Book")
        {
            isBookCorrect = false;
        }
            
    }

}
