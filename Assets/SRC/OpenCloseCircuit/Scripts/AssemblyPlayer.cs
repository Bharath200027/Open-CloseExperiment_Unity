using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AssemblyPlayer : MonoBehaviour
{
    public GameObject SwitchInst, InstManager, ConnectionManager;
    public GameObject Finish, Done, FailP, Fail;
    public GameObject hint1, hint2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            hint1.SetActive(!hint1.activeSelf);
            hint2.SetActive(!hint2.activeSelf);
        }
    }
    public void BackButton()
    {
        SceneManager.LoadScene("LoadUI");
    }

    public void ResetButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void DoneButton()
    {
        ConnectionManager.SetActive(false);
        InstManager.SetActive(false);
        SwitchInst.SetActive(true);
        Finish.SetActive(false);
        Done.SetActive(false);
    }

    public void FailBtn()
    {
        Fail.SetActive(false);
        FailP.SetActive(false);
    }
}
