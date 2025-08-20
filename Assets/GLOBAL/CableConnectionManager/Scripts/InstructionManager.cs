using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class InstructionManager : MonoBehaviour
{


    public string[] instructions;
    public Text infoText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayText(string message)
    {

        if (infoText != null)
        {
            infoText.text = message;


        }
     

    }


    public void DisplayText(int index)
    {

        if (infoText != null && instructions != null)
        {
            if (index < instructions.Length)
            {
                infoText.text = "Step " + (index+1) + ": " + instructions[index];
            }
            else if(index>=instructions.Length)
            {
                infoText.text = "Congratulations! You've completed all the steps!";
                //CableConnectionManager.TMSuccess = true;
            }
           
            
        }
        else
        {
            Debug.Log("Assign InfoText and Make sure the array is populated!");
        }

    }

    public void DisplayTextWithDelay(int index)
    {
        StartCoroutine(DisplayTextForSeconds(index, 5f));
    }

    public void DisplayTextWithDelay(string text)
    {
        StartCoroutine(DisplayTextForSeconds(text, 5f));
    }

    public IEnumerator DisplayTextForSeconds(int index, float seconds)
    {
        if (infoText != null && instructions != null)
        {
            infoText.text = instructions[index];
            yield return new WaitForSeconds(seconds);
            infoText.text = "";
        }
        else
        {
            Debug.Log("Assign InfoText and Make sure the Instruction array is populated!");
        }
    }


    public IEnumerator DisplayTextForSeconds(string text, float seconds)
    {
        if (infoText != null && instructions != null)
        {
            infoText.text = text;
            yield return new WaitForSeconds(seconds);
            infoText.text = "";
        }
        else
        {
            Debug.Log("Assign InfoText and Make sure the Instruction array is populated!");
        }
    }

}
