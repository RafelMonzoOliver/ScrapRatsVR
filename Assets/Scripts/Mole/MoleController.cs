using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction.Samples;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoleController : MonoBehaviour
{

    public List<Transform> positions;

    public List<Mole> moles;

    public float changePositionTime;

    public bool isChanging;
    public int points;

    public float timer;

    public bool completed;

    public TextMeshProUGUI timertex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timertex.text = (int)timer + "";
        if (points < 4 && !isChanging)
        {
            StartCoroutine(ChangePosition());
        }

        timer = Time.time;

        if (points == 4 && !completed)
        {
            completed = true;
            LevelController.Instance.points = (int)timer; 
            SceneManager.LoadScene("VictoryScene");
        }
    }

    IEnumerator ChangePosition()
    {
        isChanging = true;
        Debug.Log("ChangePosition ejecutándose");

        for (int i = 0; i < moles.Count; i++)
        {
            Debug.Log($"Topo {i} onFloor: {moles[i].onFloor}");

            if (moles[i].onFloor)
            {
                Transform nextPos = GetPosition();
                Debug.Log($"Siguiente posición: {(nextPos != null ? nextPos.name : "null")}");

                if (nextPos != null)
                {
                    moles[i].currentPosition = nextPos;
                    moles[i].transform.position = nextPos.position;
                }
            }
        }

        yield return new WaitForSeconds(changePositionTime);
        isChanging = false;
    }

    public Transform GetPosition()
    {
        List<Transform> freePositions = new List<Transform>();

        foreach (Transform position in positions)
        {
            bool occupied = false;

            foreach (Mole mole in moles)
            {
                if (mole.onFloor && mole.currentPosition == position)
                {
                    occupied = true;
                    break;
                }
            }

            if (!occupied)
                freePositions.Add(position);
        }

        if (freePositions.Count == 0)
            return null;

        return freePositions[Random.Range(0, freePositions.Count)];
    }
    
}
