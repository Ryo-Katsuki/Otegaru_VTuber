using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DescViewer : MonoBehaviour {
    public Text ui_text;

    //UIに任意のテキストを適用
    public void ChangeDesc(string desc){
        ui_text.text = desc;
    }
}
