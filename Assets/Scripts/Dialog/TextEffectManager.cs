using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class TextEffectManager : MonoBehaviour
{
    private TMP_Text textComponent;
    private Coroutine effectCoroutine;
    private List<TextEffect> activeEffects = new List<TextEffect>();
    private Dictionary<string, System.Type> effectTypes = new Dictionary<string, System.Type>();
    
    // 存储原始顶点位置
    private Vector3[][] originalVertices;
    
    void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        InitializeEffectTypes();
    }
    
    void OnEnable()
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
        }
        effectCoroutine = StartCoroutine(UpdateTextEffects());
    }
    
    void OnDisable()
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }
    }
    
    // 初始化特效类型映射
    private void InitializeEffectTypes()
    {
        effectTypes.Clear();
        effectTypes.Add("shake", typeof(ShakeEffect));
        effectTypes.Add("swing", typeof(SwingEffect));
        effectTypes.Add("bounce", typeof(BounceEffect));
        effectTypes.Add("wave", typeof(WaveEffect));
        effectTypes.Add("rotate", typeof(RotateEffect));
        effectTypes.Add("pulse", typeof(PulseEffect));
    }
    
    // 注册新的特效类型
    public void RegisterEffectType(string effectName, System.Type effectType)
    {
        if (typeof(TextEffect).IsAssignableFrom(effectType))
        {
            effectTypes[effectName.ToLower()] = effectType;
        }
        else
        {
            Debug.LogError($"Effect type {effectType} must inherit from TextEffect");
        }
    }
    
    // 添加特效
    public void AddEffect(TextEffect effect)
    {
        activeEffects.Add(effect);
        SaveOriginalVertices();
    }
    
    // 移除特效
    public void RemoveEffect(TextEffect effect)
    {
        activeEffects.Remove(effect);
    }
    
    // 清除所有特效
    public void ClearAllEffects()
    {
        activeEffects.Clear();
        // ResetVertices();
    }
    
    // 根据标签解析并创建特效
    public void ParseAndAddEffect(string effectTag, string content, int startIndex, int endIndex)
    {
        // 解析标签格式：{effect:shake:1.5:2.0} 或 {effect:swing}
        string pattern = @"\{effect:([^:]+)(?::([^:]*)(?::([^\}]*))?)?\}";
        Match match = Regex.Match(effectTag, pattern);
        
        if (match.Success)
        {
            string effectName = match.Groups[1].Value.ToLower();
            float intensity = 10f;
            float speed = 1f;
            
            if (match.Groups[2].Success && float.TryParse(match.Groups[2].Value, out float parsedIntensity))
            {
                intensity = parsedIntensity;
            }
            
            if (match.Groups[3].Success && float.TryParse(match.Groups[3].Value, out float parsedSpeed))
            {
                speed = parsedSpeed;
            }
            
            CreateAndAddEffect(effectName, startIndex, endIndex, intensity, speed);
        }
    }
    
    // 创建并添加特效
    private void CreateAndAddEffect(string effectName, int startIndex, int endIndex, float intensity, float speed)
    {
        if (effectTypes.ContainsKey(effectName))
        {
            TextEffect effect = (TextEffect)System.Activator.CreateInstance(effectTypes[effectName]);
            effect.effectName = effectName;
            effect.startIndex = startIndex;
            effect.endIndex = endIndex;
            effect.intensity = intensity;
            effect.speed = speed;
            
            AddEffect(effect);
        }
        else
        {
            Debug.LogWarning($"Unknown effect type: {effectName}");
        }
    }
    
    // 保存原始顶点位置
    private void SaveOriginalVertices()
    {
        textComponent.ForceMeshUpdate();
        TMP_TextInfo textInfo = textComponent.textInfo;
        
        originalVertices = new Vector3[textInfo.characterCount][];
        
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;
            char character = charInfo.character;
            // Debug.Log($"字符索引: {i}, 字符: '{(char.IsWhiteSpace(character) ? "空格" : character.ToString())}', " +
            //   $"Visible: {charInfo.isVisible}, Unicode: {(int)character}");

            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;
            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
            
            originalVertices[i] = new Vector3[4];
            for (int j = 0; j < 4; j++)
            {
                originalVertices[i][j] = vertices[vertexIndex + j];
            }
        }
    }
    
    // 重置顶点到原始位置
    private void ResetVertices()
    {
        if (originalVertices == null) return;
        
        TMP_TextInfo textInfo = textComponent.textInfo;
        
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (originalVertices[i] == null) continue;
            
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;
            
            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;
            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
            
            for (int j = 0; j < 4; j++)
            {
                vertices[vertexIndex + j] = originalVertices[i][j];
            }
        }
        UpdateMesh();
    }
    
    // 更新特效协程
    private IEnumerator UpdateTextEffects()
    {
        while (true)
        {
            if (activeEffects.Count > 0)
            {
                ApplyTextEffects();
            }
            yield return null;
        }
    }
    
    // 应用所有特效
    private void ApplyTextEffects()
    {
        textComponent.ForceMeshUpdate();
        TMP_TextInfo textInfo = textComponent.textInfo;
        
        // 重置到原始位置
        ResetVertices();
        
        // 应用每个特效
        foreach (TextEffect effect in activeEffects)
        {
            for (int i = effect.startIndex; i <= effect.endIndex && i < textInfo.characterCount; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
                if (!charInfo.isVisible) continue;
                
                int materialIndex = charInfo.materialReferenceIndex;
                int vertexIndex = charInfo.vertexIndex;
                Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
                
                for (int j = 0; j < 4; j++)
                {
                    if (originalVertices[i] != null)
                    {
                        Vector3 offset = effect.GetVertexOffset(i, j, originalVertices[i][j], Time.time);
                        vertices[vertexIndex + j] += offset;
                    }
                }
            }
        }
        
        UpdateMesh();
    }
    
    // 更新网格
    private void UpdateMesh()
    {
        TMP_TextInfo textInfo = textComponent.textInfo;
        
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            textComponent.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }
}