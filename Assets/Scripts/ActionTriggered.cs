using System;
using UnityEngine;

public class ActionTriggered : MonoBehaviour
{
    public enum StoryParts
    {
        Foyer,
        Kitchen,
        GreatRoom,
        Garage,
        Bathroom,
        Bedroom,
        Balcony,
        Corridor,
        GuestBedroom
    }
    
    public GameObject popUp;
    public GameObject trigger;
    public GameObject commentsController;
    public GameObject[] sounds;

    private PopupController popupController;
    private ITrigger iTrigger;
    private bool isInArea = false;
    private CommentsController _commentsController;

    private static int storySoFar = 0;
    private static int totalAmountOfActions = 0;
    private static int amountActionsMade = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _commentsController = commentsController.GetComponent<CommentsController>();
        popupController = popUp.GetComponent<PopupController>();
        iTrigger = GetComponent<ITrigger>();
        totalAmountOfActions = Enum.GetNames(typeof(StoryParts)).Length;
        storySoFar = 0;
        amountActionsMade = 0;
    }

    private void Awake()
    {
        Debug.Log("ActionTriggered awake ");
    }

    // Update is called once per frame
    void Update()
    {
        if (isInArea)
        {
            if (Input.GetButtonDown("Action"))
            {
                amountActionsMade++;
                if (storySoFar == (int) iTrigger.storyPart)
                {
                    storySoFar++;
                    if (sounds.Length > 0)
                    {
                        foreach (GameObject sound in sounds)
                        {
                            sound.GetComponent<AudioSource>().Stop();
                            sound.SetActive(false);
                        }
                    }
                    Debug.Log("That's right");
                }
                _commentsController.PlayComment(amountActionsMade == 1, amountActionsMade == totalAmountOfActions);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInArea = true;
            popupController.ShowPopup(trigger);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInArea = false;
            popupController.HidePopup();
        }
    }

    public static bool AreAllActionsCompleted()
    {
        return storySoFar == totalAmountOfActions;
    }
}
