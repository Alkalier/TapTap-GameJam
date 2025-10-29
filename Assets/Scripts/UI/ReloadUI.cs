using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReloadUI : MonoBehaviour
{
    public Image image;
    public IEnumerator Cor()
    {
        float elt = 0f;
        StartCoroutine(BlackCoroutine(0.5f, 0.1f));
        while (elt < 1.2f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        elt = 0f;
        StartCoroutine(BlackCoroutine(0.6f, 0.3f));
        while (elt < 1.2f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        WwiseManager.PlaySfxOnly(WwiseEvents.Puffing);
        elt = 0f;
        StartCoroutine(BlackCoroutine(0.8f, 0.4f));
        while (elt < 1.2f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        elt = 0f;
        DOTweenUIUtility.UI_FadeIn(gameObject,0.6f,false);

    }
    private IEnumerator BlackCoroutine(float targetAlpha1, float targetAlpha2)
    {
        float elt = 0f;
        DOTweenUIUtility.UI_FadeIn(gameObject, targetAlpha1, 0.6f);
        while (elt < 0.6f)
        {
            elt += Time.deltaTime;
            yield return null;
        }

        DOTweenUIUtility.UI_FadeOut(gameObject, targetAlpha2, 0.6f);
        
        while (elt < 0.6f)
        {
            elt += Time.deltaTime;
            yield return null;
        }

    }
}