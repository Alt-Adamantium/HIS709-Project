using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine.Events;

public class TransitionData
{
    public string mainTitle;
    public string subTitle;
    public string scenePath;
    [CanBeNull] public UnityAction onStart;
    [CanBeNull] public UnityAction onMidpoint;
    [CanBeNull] public UnityAction onEnd;


    public TransitionData(string mainTitle, string subTitle, string scenePath, [CanBeNull] UnityAction onStart, [CanBeNull] UnityAction onMidpoint, [CanBeNull] UnityAction onEnd)
    {
        this.mainTitle = mainTitle;
        this.subTitle = subTitle;
        this.scenePath = scenePath;
        this.onStart = onStart;
        this.onMidpoint = onMidpoint;
        this.onEnd = onEnd;
    }
}

public class TransitionManager : MonoBehaviour
{
    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] TMP_Text locationText;
    [SerializeField] float fadeDuration = 2.0f;

    public void Test()
    {
        PlayTransition("New Scene", () => {Debug.Log("New Scene");});
    }

    public void PlayTransition(TransitionData transitionData)
    {
        StartCoroutine(TransitionRoutine(transitionData.mainTitle, transitionData.onStart, transitionData.onMidpoint, transitionData.onEnd));
    }
    
    public void PlayTransition(
        string locationName,
        UnityAction onStart = null,
        UnityAction onMidpoint = null,
        UnityAction onEnd = null)
    {
        StartCoroutine(TransitionRoutine(locationName, onStart, onMidpoint, onEnd));
    }

    private IEnumerator TransitionRoutine(
        string locationName,
        UnityAction onStart,
        UnityAction onMidpoint,
        UnityAction onEnd)
    {
        locationText.text = locationName;
        
        yield return StartCoroutine(Fade(0, 1));
        onStart?.Invoke();
        

        
        yield return new WaitForSeconds(1.0f);
        onMidpoint?.Invoke();
        yield return new WaitForSeconds(1.0f);

        
        yield return StartCoroutine(Fade(1, 0));
        onEnd?.Invoke();
    }

    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeGroup.alpha = Mathf.Lerp(start, end, elapsed / fadeDuration);
            yield return null;
        }
        fadeGroup.alpha = end;
    }
}