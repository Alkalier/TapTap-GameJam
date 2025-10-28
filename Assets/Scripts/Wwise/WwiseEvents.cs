using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using Event = AK.Wwise.Event;

public static class WwiseEvents
{
    public static List<Event> allEvents = new List<Event>();
    public static List<Event> allSFX = new List<Event>();
    public static List<Event> allMusic = new List<Event>();

    public static Event Book = new Event();
    public static Event BroadCast01 = new Event();
    public static Event BroadCast02 = new Event();
    public static Event ButtonClick = new Event();
    public static Event ButtonOn = new Event();
    public static Event Clue = new Event();
    public static Event Candle = new Event();
    public static Event Computer = new Event();
    public static Event CrySound = new Event();
    public static Event Decode = new Event();
    public static Event Doll = new Event();
    public static Event DoorLocked = new Event();
    public static Event DownStairs = new Event();
    public static Event Footsteps_Long = new Event();
    public static Event Footsteps_Short = new Event();
    public static Event Glass = new Event();
    public static Event Kacha = new Event();
    public static Event Key = new Event();
    public static Event OpenDoor = new Event();
    public static Event Page = new Event();
    public static Event Pagesoft = new Event();
    public static Event People = new Event();
    public static Event Puffing = new Event();
    public static Event Radio = new Event();
    public static Event Refrigerator = new Event();
    public static Event Rummuge = new Event();
    public static Event Score_down = new Event();
    public static Event SignMan = new Event();
    public static Event SignWoman = new Event();
    public static Event Task = new Event();
    public static Event Text = new Event();
    public static Event Turnover = new Event();
    public static Event VaseDown = new Event();
    public static Event VaseUp = new Event(); 
    public static Event WindowSlap = new Event();
    public static Event WoodOpen = new Event();

    public static Event Music_Broken = new Event();
    public static Event Music_Daily = new Event();
    public static Event Music_MusicBox = new Event();
    public static Event Music_Warm = new Event();
    public static Event Music_Playlist = new Event();

    public static void Init(WwiseEventConfig config)
    {
        if (config == null)
        {
            Debug.LogError("WwiseEventConfig 为空，请检查配置！");
            return;
        }

        // 赋值所有事件（与配置类关联）
        Book = config.Book;
        BroadCast01 = config.BroadCast01;
        BroadCast02 = config.BroadCast02;
        ButtonClick = config.ButtonClick;
        ButtonOn = config.ButtonOn;
        Clue = config.Clue;
        Candle = config.Candle;
        Computer = config.Computer;
        CrySound = config.CrySound;
        Decode = config.Decode;
        Doll = config.Doll;
        DoorLocked = config.DoorLocked;
        DownStairs = config.DownStairs;
        Footsteps_Long = config.Footsteps_Long;
        Footsteps_Short = config.Footsteps_Short;
        Glass = config.Glass;
        Kacha = config.Kacha;
        Key = config.Key;
        OpenDoor = config.OpenDoor;
        Page = config.Page;
        Pagesoft = config.Pagesoft;
        People = config.People;
        Puffing = config.Puffing;
        Radio = config.Radio;
        Refrigerator = config.Refrigerator;
        Rummuge = config.Rummuge;
        Score_down = config.Score_down;
        SignMan = config.SignMan;
        SignWoman = config.SignWoman;
        Task = config.Task;
        Text = config.Text;
        Turnover = config.Turnover;
        VaseDown = config.VaseDown;
        VaseUp = config.VaseUp; // 补充关联
        WindowSlap = config.WindowSlap;
        WoodOpen = config.WoodOpen;

        // 音乐事件关联
        Music_Broken = config.Music_Broken;
        Music_Daily = config.Music_Daily;
        Music_MusicBox = config.Music_MusicBox;
        Music_Warm = config.Music_Warm;
        Music_Playlist = config.Music_Playlist;

        // 清空列表（避免重复初始化）
        allSFX.Clear();
        allMusic.Clear();
        allEvents.Clear();

        // 添加音乐事件到 allMusic
        allMusic.Add(Music_Broken);
        allMusic.Add(Music_Daily);
        allMusic.Add(Music_MusicBox);
        allMusic.Add(Music_Warm);
        allMusic.Add(Music_Playlist);

        // 添加音效事件到 allSFX（非音乐前缀的事件）
        allSFX.Add(Book);
        allSFX.Add(BroadCast01);
        allSFX.Add(BroadCast02);
        allSFX.Add(ButtonClick);
        allSFX.Add(ButtonOn);
        allSFX.Add(Clue);
        allSFX.Add(Candle);
        allSFX.Add(Computer);
        allSFX.Add(CrySound);
        allSFX.Add(Decode);
        allSFX.Add(Doll);
        allSFX.Add(DoorLocked);
        allSFX.Add(DownStairs);
        allSFX.Add(Footsteps_Long);
        allSFX.Add(Footsteps_Short);
        allSFX.Add(Glass);
        allSFX.Add(Kacha);
        allSFX.Add(Key);
        allSFX.Add(OpenDoor);
        allSFX.Add(Page);
        allSFX.Add(Pagesoft);
        allSFX.Add(People);
        allSFX.Add(Puffing);
        allSFX.Add(Radio);
        allSFX.Add(Refrigerator);
        allSFX.Add(Rummuge);
        allSFX.Add(Score_down);
        allSFX.Add(SignMan);
        allSFX.Add(SignWoman);
        allSFX.Add(Task);
        allSFX.Add(Text);
        allSFX.Add(Turnover);
        allSFX.Add(VaseDown);
        allSFX.Add(VaseUp);
        allSFX.Add(WindowSlap);
        allSFX.Add(WoodOpen);

        // 所有事件添加到 allEvents（音效 + 音乐）
        allEvents.AddRange(allSFX);
        allEvents.AddRange(allMusic);
    }
}