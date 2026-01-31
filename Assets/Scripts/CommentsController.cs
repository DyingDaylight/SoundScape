using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CommentsController : MonoBehaviour
{
    public GameObject[] comments;
    public GameObject[] win;
    public GameObject[] lose;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayComment(bool isFirst, bool isLast)
    {
        if (isFirst)
        {
            AudioSource a = comments[0].GetComponent<AudioSource>();
            play(a);
        }
        else if (isLast)
        {
            AudioSource a = comments[comments.Length - 1].GetComponent<AudioSource>();
            play(a);
        }
        else
        {
            int i = Random.Range(1, comments.Length - 1);
            play(comments[i].GetComponent<AudioSource>());
        }
    }

    public void PlayWinPhrase()
    {
        int i = Random.Range(0, win.Length);
        StartCoroutine(WaitForSoundToEndDynamic(win[i].GetComponent<AudioSource>()));
    }
    
    public void PlayLosePhrase()
    {
        int i = Random.Range(0, lose.Length);
        StartCoroutine(WaitForSoundToEndDynamic(lose[i].GetComponent<AudioSource>()));
    }
    
    IEnumerator WaitForSoundToEndDynamic(AudioSource audioSource)
    {
        play(audioSource);

        // Wait until the audio source is no longer playing
        while (audioSource.isPlaying)
        {
            yield return null; // Wait until the next frame
        }

        yield return new WaitForSeconds(1);
        
        // Code here will execute AFTER the sound has finished playing
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void play(AudioSource audioSource)
    {
        audioSource.volume = 1f;
        audioSource.Play();
    }
}
