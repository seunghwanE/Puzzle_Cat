using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum CanvasType
{
    MainGame_Ball,
    MainGame_Laser,
    MainGame_Hacking,
}

[System.Serializable]
public class CanvasData
{
    public CanvasType type;
    public Canvas canvas;
}

//[CreateAssetMenu(fileName = "UIType")]    스크립터블 오브젝트로 관리 하려다 실패
//public class CanvasScriptable : ScriptableObject
//{
//    public GameObject prepab;
//}

public class UIManager : Singleton<UIManager>       //딕셔너리를 통해 관리하는 매니저
{
    public List<CanvasData> canvasList;       
    private Dictionary<CanvasType, Canvas> canvasDic;

    private CanvasType curType;

    private void Awake()
    {
        canvasDic = new Dictionary<CanvasType, Canvas>();
        foreach (CanvasData canvasData in canvasList)
        {
            canvasDic[canvasData.type] = canvasData.canvas;
        }
    }

    private void Start()
    {
        SetUI(CanvasType.MainGame_Ball);
    }

    void SetUI(CanvasType canvasType)
    {
        
        canvasDic[canvasType].gameObject.SetActive(canvasDic[canvasType].gameObject.activeSelf ? false : true);

    }

    public void OnSetCanvasType(CanvasType type)
    {
        curType = type;
    }
    
}
