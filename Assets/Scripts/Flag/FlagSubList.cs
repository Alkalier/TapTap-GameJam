using System;
using System.Collections.Generic;
using UnityEngine;

// 可序列化的包装类，用于承载内部的Flag列表（SO引用列表）
[Serializable] // 关键：让Unity能序列化该类
public class FlagSubList
{
    // 内部的Flag（SO）列表，会在Inspector中显示为可编辑的引用列表
    public List<Flag> flags = new List<Flag>();
}