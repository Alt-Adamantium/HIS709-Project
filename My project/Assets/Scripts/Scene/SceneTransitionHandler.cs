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

public abstract class TransitionHandler : MonoBehaviour
{
    protected abstract IEnumerator Transition(UnityAction onStart, UnityAction onMidpoint, UnityAction onEnd);

    protected IEnumerator Fade(CanvasGroup canvasGroup, float start, float end, float duration)
    {
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = end;
    }
    
}

public class SceneTransitionHandler : TransitionHandler
{
    [Header("Background Properties")]
    [SerializeField] CanvasGroup transitionBackground;
    [SerializeField] float backgroundTransitionDuration = 2f;
    [Header("Text Transition Properties")]
    [SerializeField] CanvasGroup transitionText;
    [SerializeField] float textTransitionDuration = 1f;
    [SerializeField] TMP_Text locationText;
    
    
    public void PlayTransition(TransitionData transitionData)
    {

        // var onStart = transitionData.onStart == null? transitionData.onStart += () => { SetText(transitionData.mainTitle); } : () => { SetText(transitionData.mainTitle); };
        locationText.SetText(transitionData.mainTitle);
        
        StartCoroutine(Transition(transitionData.onStart, transitionData.onMidpoint, transitionData.onEnd));
    }


    protected override IEnumerator Transition(UnityAction onStart, UnityAction onMidpoint, UnityAction onEnd)
    {
        onStart?.Invoke();
        transitionBackground.blocksRaycasts = true;
        yield return StartCoroutine(Fade(transitionBackground,0, 1, backgroundTransitionDuration));
        yield return StartCoroutine(Fade(transitionText, 0, 1, textTransitionDuration));
        
        onMidpoint?.Invoke();

        yield return StartCoroutine(Fade(transitionText, 1, 0, textTransitionDuration));
        yield return StartCoroutine(Fade(transitionBackground, 1, 0, backgroundTransitionDuration));
        onEnd?.Invoke();
        transitionBackground.blocksRaycasts = false;
    }
}