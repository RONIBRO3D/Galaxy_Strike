using UnityEngine;
using TMPro;

public class DialougeLines : MonoBehaviour
{
    [SerializeField] TMP_Text NextDialougeText;
    [SerializeField] string[] TimelineTextLines;

    int currentLineIndex = 0;

    public void NextDialouge()
    {
        currentLineIndex++;
        NextDialougeText.text = TimelineTextLines[currentLineIndex];

    }
}
