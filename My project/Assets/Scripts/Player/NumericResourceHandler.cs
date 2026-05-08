using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NumericResourceHandler : MonoBehaviour
{
    
    [Header("UI References")]
    public TMP_Text currentValueText;
    public TMP_Text deltaValueText;

    [Header("Animation Settings")]
    public float animationDuration = 2.0f; // Time in seconds
    public Color positiveColor = Color.green;
    public Color negativeColor = Color.red;

    public AudioClip audioClip;
    public AudioSource audioSource;
    
    private int currentValue = 0;
    private Coroutine animationCoroutine;

    private void Start()
    {
        deltaValueText.gameObject.SetActive(false); // Hide delta initially
    }

    public void Initialise(int value)
    {
        currentValue = value;
        currentValueText.text = currentValue.ToString();
    }
    
    private int CalculateValue(int startValue, int amount, Operation operation)
    {
        if (operation == Operation.Add)
            return startValue + amount;
        return startValue - amount;
    }
    
    public void OnChange(int amount, Operation operation)
    {
        // Stop any currently running animation so they don't overlap and glitch
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }
        
        

        // Start the new animation
        animationCoroutine = StartCoroutine(AnimateNumber(currentValue, CalculateValue(currentValue, amount, operation), operation, amount));
    }

    private IEnumerator AnimateNumber(int startValue, int endValue, Operation operation, int deltaAmount)
    {
        // 1. Setup the Delta Text
        deltaValueText.gameObject.SetActive(true);

        string deltaText = "{0}{1}";
        
        deltaValueText.text = string.Format(deltaText, operation == Operation.Add ? "+" : "-", deltaAmount);
        deltaValueText.color = operation.Equals(Operation.Add) ? positiveColor : negativeColor;

        audioSource.PlayOneShot(audioClip);
        
        // 2. Animate the Current Value
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Calculate the interpolated value based on time
            float t = elapsedTime / animationDuration;
            
            // Optional: SmoothStep for a more natural easing (starts slow, speeds up, ends slow)
            t = t * t * (3f - 2f * t); 

            int interpolatedValue = Mathf.RoundToInt(Mathf.Lerp(startValue, endValue, t));
            
            currentValueText.text = interpolatedValue.ToString();

            // Wait until the next frame
            yield return null;
        }

        // 3. Finalize
        currentValueText.text = endValue.ToString();
        currentValue = endValue;
        
        // Optional: Hide the delta text once the animation is complete
        deltaValueText.gameObject.SetActive(false);
    }
}
