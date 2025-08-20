using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonTwo : MonoBehaviour
{
    public Text meter;
    bool state;
    float shift = 0.4f;
    // Start is called before the first frame update
    void Start()
    {
        state = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        shift = -shift;
        this.transform.position = gameObject.transform.position + new Vector3(shift, 0, 0);
        state = !state;
        if (state)
        {
            meter.text = "1.80mA";
        }
        else
        {
            meter.text = "0.00V";
        }
    }
}
