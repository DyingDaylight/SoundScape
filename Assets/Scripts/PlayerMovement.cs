using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public GameObject mainCamera;
    public GameObject[] spawnPoints;
    public GameObject commentsController;
    public float moveSpeed = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalValue = Input.GetAxisRaw(("Horizontal"));
        float verticalValue = Input.GetAxisRaw(("Vertical"));

        Vector3 deltaX = Vector3.right * (horizontalValue * moveSpeed * Time.deltaTime);
        Vector3 deltaY = Vector3.up * (verticalValue * moveSpeed * Time.deltaTime);
        Vector3 newPosition = transform.position + deltaX + deltaY;

        transform.position = newPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("StairsUp"))
        {
            CameraController cameraController = mainCamera.GetComponent<CameraController>();
            cameraController.SwitchToLevel(2);
            transform.position = spawnPoints[1].transform.position;
        } 
        else if (other.CompareTag("StairsDown"))
        {
            CameraController cameraController = mainCamera.GetComponent<CameraController>();
            cameraController.SwitchToLevel(1);
            transform.position = spawnPoints[0].transform.position;
        } 
        else if (other.CompareTag("Exit"))
        {
            CommentsController comments = commentsController.GetComponent<CommentsController>();
            if (ActionTriggered.AreAllActionsCompleted())
            {
                comments.PlayWinPhrase();
            }
            else
            {
                comments.PlayLosePhrase();
            }
            
        }
    }
}
