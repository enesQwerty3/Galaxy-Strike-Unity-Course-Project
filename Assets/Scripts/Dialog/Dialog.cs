using UnityEngine;
using TMPro;
public class Dialog : MonoBehaviour
{
    [SerializeField] TMP_Text DialogText;
    [SerializeField] string[] Dialogs;
    int currentDialogIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextDialog()
    {
        if(currentDialogIndex < Dialogs.Length)
        {
                DialogText.text = Dialogs[currentDialogIndex++];
        }
    }
}
