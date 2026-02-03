
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// #ClassDes#
/// <summary>
public class languageConfig : BaseConfig
{
	
    /// <summary>
    /// 编号
    /// </summary>
    public string ID { get; protected set; }
    /// <summary>
    /// 中文
    /// </summary>
    public string Chinese { get; protected set; }
    /// <summary>
    /// 英文
    /// </summary>
    public string English { get; protected set; }

    public languageConfig() { }
    public override void Initialize(Dictionary<string, object> _dataDic)
    {
        ID = _dataDic["ID"].ToString();
        Chinese = _dataDic["Chinese"].ToString();
        English = _dataDic["English"].ToString();
    }
} 