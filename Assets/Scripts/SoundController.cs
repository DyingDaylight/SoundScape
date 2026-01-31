using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class SoundController : MonoBehaviour
{
    public AudioSource audioSource;
    public GameObject player;
    public TitleController titleController;
    
    public float radius = 2;
    public float fadeOutTime = 0.4f;
    
    LayerMask layerMask;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    void Awake()
    {
        layerMask = LayerMask.GetMask("Wall");
    }

    // Update is called once per frame
    void Update()
    {
        //float distance = Vector3.Distance(transform.position, player.transform.position);
        //float scale = (radius - distance) * 2;
        //myAudioSource.volume = 3 * (float)(1 / Math.Cosh(distance));
    }
    
    void FixedUpdate()
    {
        Vector3 direction = transform.position - player.transform.position;
        // Does the ray intersect any objects excluding the player layer
        if (Physics2D.Raycast(player.transform.position, direction.normalized, direction.magnitude, layerMask))
        {
            Debug.DrawRay(player.transform.position, direction /** hit.distance*/, Color.yellow);

            //audioSource.volume = 0;
            IEnumerator fadeOut = FadeOut(audioSource, fadeOutTime);
            StartCoroutine(fadeOut);
            StopCoroutine(fadeOut);
        }
        else
        {
            Debug.DrawRay(player.transform.position, direction * 1000, Color.white); 
            
            if (titleController.IsInGame() && !audioSource.isPlaying)
                audioSource.Play();
            float distance = Vector3.Distance(transform.position, player.transform.position);
            //float scale = (radius - distance) * 2;
            audioSource.volume = radius * (float)(1 / Math.Cosh(distance));
        }
    }
    
    public static IEnumerator FadeOut (AudioSource audioSource, float FadeTime) {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0) {
            audioSource.volume -= startVolume * Time.deltaTime / FadeTime;

            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }
    
}
