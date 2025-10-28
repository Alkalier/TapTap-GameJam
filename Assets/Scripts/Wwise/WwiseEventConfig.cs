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
    public Event Candle;
    public Event Computer;
    public Event CrySound;    
    public Event Decode;
    public Event Doll;
    public Event DoorLocked;
    public Event DownStairs;
    public Event Footsteps_Long;
    
    public Event Footsteps_Short;
    public Event Glass;
    public Event Kacha;
    public Event Key;
    public Event OpenDoor;

    public Event Page;
    public Event Pagesoft;
    public Event People;
    public Event Puffing;
    public Event Radio;
    public Event Refrigerator;
    public Event Rummuge;
    public Event Score_down;
    public Event SignMan;
    public Event SignWoman;
    public Event Task;
    public Event Text;
    public Event Turnover;
    public Event VaseDown;
    public Event VaseUp;
    public Event WindowSlap;
    public Event WoodOpen;

    public Event Music_Broken;
    public Event Music_Daily;
    public Event Music_MusicBox;
    public Event Music_Warm;
    public Event Music_Playlist;

}