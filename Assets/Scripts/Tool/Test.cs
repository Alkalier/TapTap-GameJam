using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    [SerializeField]Image image;
    float startTime;
    public float c = 0; // 最小不透明度
    public float maxAlpha = 1.0f; //最大不透明度 - c
    bool flag = true;
    private void Awake()
    {
        StartCoroutine(Cor());
    }
    // private void Update()
    // {
    //     if (!flag) return;
    //     float sinNum = (Mathf.Sin(Time.time - startTime) + 1) / 2;
    //     sinNum = maxAlpha * sinNum + c;
    //     image.color = new Vector4(image.color.r, image.color.g, image.color.b, sinNum);
    //     switch (image.color.a)
    //     {
    //         case >= 1f:
    //             flag = false;
    //             Debug.Log("1.0达成");
    //             break;
    //         case >= 0.8f:
    //             c = 0.7f;
    //             maxAlpha = 0.31f;
    //             Debug.Log("0.8达成");
    //             break;
    //         case >= 0.6f:
    //             c = 0.4f;
    //             maxAlpha = 0.41f;
    //             Debug.Log("0.6达成");
    //             break;
    //         case >= 0.4f:
    //             c = 0.1f;
    //             maxAlpha = 0.51f;
    //             Debug.Log("0.4达成");
    //             break;
    //     }
    // }
    private IEnumerator Cor()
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
        elt = 0f;
        StartCoroutine(BlackCoroutine(0.8f, 0.4f));
        while (elt < 1.2f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        elt = 0f;
        DOTweenUIUtility.UI_FadeIn(gameObject,1f,false);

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
