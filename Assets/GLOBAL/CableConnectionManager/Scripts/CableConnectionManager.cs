using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
/*using UnityEditor.MemoryProfiler;*/
using UnityEngine;

public class CableConnectionManager : MonoBehaviour
{

    public Transform clickedcollider;
    public Transform[] startPoints;
    public Transform[] correspondingEndPoints;

    public GameObject _indicatorPrefab;
    private GameObject _startIndicator;
    private GameObject _endIndicator;

    [SerializeField]
    public static bool PMSuccess;
    [SerializeField]
    public static bool TMSuccess;

    public GameObject _instructionManager;

    public Material[] cableColors;

    public GameObject Finish, Done, fail, failbtn;
    public GameObject Button1, Button2;
    public GameObject PlayMode;

    int completedStep;

    public GameObject ConnectorPrefab;

    [SerializeField]
    private int stepCounter;

    public static int _stepCounter;

    private int hintCounter;

    bool _gameLock = true;

    GameObject PlacedConnector;

    Transform presentStartPin;

    public List<KeyValuePair<Transform, Transform>> CableConnectionMap;
    private List<int> FinishedSteps;

    private KeyValuePair<Transform, Transform> recentConnectionData;

    public GameMode gameMode;

    public static bool connectionSuccessful;
    public static bool connectorStopMouseFollow;
    bool firstPass = false;
    bool PMode;
    public enum GameMode
    {
        Training, Practice
    };

    void Start()
    {
        /*gameMode = Utils.gameMode;*/
        PMode = PlayMode.GetComponent<PlayerMode>().PMode;
        SetCableConnectionMap();
        FinishedSteps = new List<int>();
        connectionSuccessful = false;
        connectorStopMouseFollow = false;
        stepCounter = 0;
        _stepCounter = 0;
        hintCounter = 0;

        if (!PMode)
        {
            if (_instructionManager != null)
            {
                _instructionManager.SendMessage("DisplayText", " Press Spacebar to start wiring connection!", SendMessageOptions.DontRequireReceiver);
            }
            else
            {
                Debug.Log("Assign an Instruction Manager Object!");
            }

        }
        else if (PMode)
        {
            _instructionManager.SendMessage("DisplayText", "Make the wire connections. Press H to cycle through the hints.", SendMessageOptions.DontRequireReceiver);
            _gameLock = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (stepCounter != _stepCounter)
        {
            _stepCounter = stepCounter;
            Debug.Log("Step Completed: " + _stepCounter);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            var hit = new RaycastHit();
            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log(hit.collider.gameObject.name);
                clickedcollider = hit.transform;
                CheckAndAddConnectionPoint(hit.transform.parent);
            }
            else
            {
                if (PlacedConnector != null)
                {
                    Destroy(PlacedConnector);
                    presentStartPin = null;

                }
            }
        }

        if (Input.GetKeyDown(KeyCode.H) && PMode)
        {
            if (_indicatorPrefab != null)

                DisplayRandomHint();
        }

        if (Input.GetKeyDown(KeyCode.Space) && !PMode)
        {
            if (!firstPass)
            {
                _instructionManager.SendMessage("DisplayText", 0, SendMessageOptions.DontRequireReceiver);
                DisplayHintIndicator(CableConnectionMap[0]);
                _gameLock = false;
                firstPass = true;
            }
        }
    }

    void SetCableConnectionMap()
    {
        if (startPoints != null && correspondingEndPoints != null)
        {
            if (startPoints.Length == correspondingEndPoints.Length)
            {
                CableConnectionMap = new List<KeyValuePair<Transform, Transform>>();
                for (int i = 0; i < startPoints.Length; i++)
                {
                    CableConnectionMap.Add(new KeyValuePair<Transform, Transform>(startPoints[i], correspondingEndPoints[i]));
                }
            }
        }

    }

    void CheckAndAddConnectionPoint(Transform clickedTransform)
    {
        if (_gameLock)
            return;
        if ((CheckStartConnection(clickedTransform) != 6969 || CheckEndConnection(clickedTransform) != 6969) && PlacedConnector == null)
        {
            connectionSuccessful = false;

            PlacedConnector = Instantiate(ConnectorPrefab, clickedcollider.position, Quaternion.identity);
            presentStartPin = clickedTransform;
            PlacedConnector.SendMessage("SetCableMaterial", GetCableMaterial(presentStartPin), SendMessageOptions.DontRequireReceiver);
            connectorStopMouseFollow = false;
        }
        else if (CheckValidEndPoint(clickedTransform))
        {
            if (!PMode)
            {
                if (!StepCheck(recentConnectionData))
                {
                    presentStartPin = null;
                    PlacedConnector = null;

                    return;
                }
            }
            else
            {
                if (!PracticeModeMarkStep(recentConnectionData)) return;
            }
            connectionSuccessful = true;
            /*PlacedConnector.SendMessage("PlaceConnectorEnd", clickedcollider.position, SendMessageOptions.DontRequireReceiver);*/
            connectorStopMouseFollow = true;
            presentStartPin = null;
            PlacedConnector = null;
            if (!PMode)
            {
                if (stepCounter < CableConnectionMap.Count)
                    DisplayHintIndicator(CableConnectionMap[stepCounter]);
            }
        }
        else
        {
            Destroy(PlacedConnector);
            connectionSuccessful = false;
            connectorStopMouseFollow = true;
            presentStartPin = null;
            PlacedConnector = null;

        }
    }


    bool PracticeModeMarkStep(KeyValuePair<Transform, Transform> connectionData)
    {

        if (CableConnectionMap.Contains(connectionData))
        {
            int step = CableConnectionMap.IndexOf(connectionData);
            if (!FinishedSteps.Contains(step))
            {
                FinishedSteps.Add(step);
                stepCounter += 1;
                return true;
            }
            else
                return false;


        }
        else
        {
            return false;
        }
    }



    public void CheckValidCircuitCompletionPracticeMode()
    {

        if ((stepCounter) >= CableConnectionMap.Count)
        {
            Debug.Log("Circuit is complete!");
            PMSuccess = true;
            TMSuccess = true;
            Finish.SetActive(true);
            Done.SetActive(true);
            Button1.GetComponent<BoxCollider>().enabled = true;
            Button2.GetComponent<BoxCollider>().enabled = true;
        }

        else
        {
            Debug.Log("circuit is wrong or incomplete");
            PMSuccess = false;
            TMSuccess = false;
            fail.SetActive(true);
            failbtn.SetActive(true);
        }







    }



    bool StepCheck(KeyValuePair<Transform, Transform> connectionData)
    {




        completedStep = CableConnectionMap.IndexOf(connectionData);

        if (stepCounter == completedStep)
        {
            stepCounter += 1;
            if (_instructionManager != null)
            {
                _instructionManager.SendMessage("DisplayText", stepCounter);
            }
            else
            {
                Debug.Log("Assign an Instruction Manager Object!");
            }
            Debug.Log("Step check successful. Go for step " + stepCounter);

            if (stepCounter < CableConnectionMap.Count)
                DisplayHintIndicator(CableConnectionMap[stepCounter]);

            return true;

        }

        else
        {
            //_instructionManager.SendMessage("DisplayText", "Check the steps! Please perform them in order");
            //Debug.Log("Step check failed. Perform the connections in order!");

            if (stepCounter < CableConnectionMap.Count)
                DisplayHintIndicator(CableConnectionMap[stepCounter]);

            Destroy(PlacedConnector);
            presentStartPin = null;
            PlacedConnector = null;

            return false;
        }
    }

    //TBO
    int CheckStartConnection(Transform transform)
    {
        for (int i = 0; i < startPoints.Length; i++)
        {
            if (transform == startPoints[i])
                return i;

        }
        return 6969;
    }

    //TBO
    int CheckEndConnection(Transform transform)
    {
        for (int i = 0; i < correspondingEndPoints.Length; i++)
        {
            if (transform == correspondingEndPoints[i])
                return i;

        }
        return 6969;
    }

    bool CheckValidEndPoint(Transform t)
    {
        if (CableConnectionMap != null && CableConnectionMap.Count > 0)
        {
            if (presentStartPin != null)
            {
                foreach (KeyValuePair<Transform, Transform> pair in CableConnectionMap)
                {
                    if (pair.Key == presentStartPin)
                    {
                        if (pair.Value == t)
                        {
                            if (_startIndicator != null)
                                Destroy(_startIndicator);

                            if (_endIndicator != null)
                                Destroy(_endIndicator);
                            recentConnectionData = pair;
                            return true;
                        }


                    }



                    if (pair.Value == presentStartPin)
                    {
                        if (pair.Key == t)
                        {
                            if (_startIndicator != null)
                                Destroy(_startIndicator);

                            if (_endIndicator != null)
                                Destroy(_endIndicator);
                            recentConnectionData = pair;
                            return true;
                        }

                    }


                }
            }
            return false;
        }
        else
            return false;

    }

    Material GetCableMaterial(Transform t)
    {
        if (cableColors != null && cableColors.Length > 0)
        {
            if (t.CompareTag("GND"))
                return cableColors[0];

            else if (t.CompareTag("POS"))
                return cableColors[1];

            else
                return cableColors[2];
        }
        else
        {
            return null;
        }

    }

    public void SetGameMode(GameMode _gameMode)
    {
        this.gameMode = _gameMode;
    }
    public void DisplayHintIndicator(KeyValuePair<Transform, Transform> connection)
    {
        if (_indicatorPrefab != null)
        {
            if (_startIndicator != null)
                Destroy(_startIndicator);
            if (_endIndicator != null)
                Destroy(_endIndicator);
            int randomcount1 = Random.Range(0, connection.Key.transform.childCount);
            int randomcount2 = Random.Range(0, connection.Value.transform.childCount);
            _startIndicator = Instantiate(_indicatorPrefab, connection.Key.GetChild(randomcount1).position, _indicatorPrefab.transform.rotation);
            _endIndicator = Instantiate(_indicatorPrefab, connection.Value.GetChild(randomcount2).position, _indicatorPrefab.transform.rotation);

        }
    }


    public void DisplayRandomHint()
    {
        if (FinishedSteps.Count >= CableConnectionMap.Count)
            return;
        if (_indicatorPrefab != null)
        {
            if (hintCounter < CableConnectionMap.Count)
            {
                while (FinishedSteps.Contains(hintCounter))
                {
                    hintCounter += 1;
                    if (hintCounter >= CableConnectionMap.Count)
                        hintCounter = 0;

                }
                DisplayHintIndicator(CableConnectionMap[hintCounter]);
                _instructionManager.SendMessage("DisplayText", hintCounter, SendMessageOptions.DontRequireReceiver);
                hintCounter += 1;
                return;
            }
            else
            {
                hintCounter = 0;
            }
        }
    }
}
