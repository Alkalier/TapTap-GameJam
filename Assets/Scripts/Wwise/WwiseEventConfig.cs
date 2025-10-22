using AK.Wwise;
using UnityEngine;
using Event = AK.Wwise.Event;

// 用ScriptableObject存储事件（推荐，可作为资源单独管理）
[CreateAssetMenu(fileName = "WwiseEventConfig", menuName = "Wwise/EventConfig")]
public class WwiseEventConfig : ScriptableObject
{
    // 在这里定义需要的事件，这些字段会在Inspector中显示
    public Event Book; // 需关联Wwise中的事件
    public Event BroadCast01;
    public Event BroadCast02;
    public Event ButtonClick;
    public Event ButtonOn;
    public Event Clue;
    public Event CrySound;    
    public Event DoorLocked;
    public Event DownStairs;
    public Event Glass;
    public Event OpenDoor;
    public Event People;
    public Event Radio;
    public Event Score_down;
    public Event SignWoman;
    public Event Task;
}