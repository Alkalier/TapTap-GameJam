using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using Event = AK.Wwise.Event;
public static class WwiseEvents
{
    // 菜单相关音频（在Inspector中赋值，或通过Wwise自动生成的引用）
    public static List<Event> allEvent = new List<Event>();
    public static Event Book = new Event(); // 需关联Wwise中的事件
    public static Event BroadCast01 = new Event();
    public static Event BroadCast02 = new Event();
    public static Event ButtonClick = new Event();
    public static Event ButtonOn = new Event();
    public static Event Clue = new Event();
    public static Event CrySound = new Event();
    public static Event DoorLocked = new Event();
    public static Event DownStairs = new Event();
    public static Event Glass = new Event();
    public static Event OpenDoor = new Event();
    public static Event People = new Event();
    public static Event Radio = new Event();
    public static Event Score_down = new Event();
    public static Event SignWoman = new Event();
    public static Event Task = new Event();

    // 初始化：从配置资源加载事件（在游戏启动时调用）
    public static void Init(WwiseEventConfig config)
    {
        if (config == null)
        {
            Debug.LogError("WwiseEventConfig 为空，请检查配置！");
            return;
        }
        // 赋值静态字段
        Book = config.Book;
        BroadCast01 = config.BroadCast01;
        BroadCast02 = config.BroadCast02;
        ButtonClick = config.ButtonClick;
        ButtonOn = config.ButtonOn;
        Clue = config.Clue;
        CrySound = config.CrySound;
        DoorLocked = config.DoorLocked;
        DownStairs = config.DownStairs;
        OpenDoor = config.OpenDoor;
        People = config.People;
        Radio = config.Radio;
        Score_down = config.Score_down;
        SignWoman = config.SignWoman;
        Task = config.Task;


        allEvent.Add(Book);
        allEvent.Add(BroadCast01);
        allEvent.Add(BroadCast02);
        allEvent.Add(ButtonClick);
        allEvent.Add(ButtonOn);
        allEvent.Add(Clue);
        allEvent.Add(CrySound);
        allEvent.Add(DoorLocked);
        allEvent.Add(DownStairs);
        allEvent.Add(OpenDoor);
        allEvent.Add(People);
        allEvent.Add(Radio);
        allEvent.Add(Score_down);
        allEvent.Add(ButtonClick);
        allEvent.Add(SignWoman);
        allEvent.Add(Task);


    }
}