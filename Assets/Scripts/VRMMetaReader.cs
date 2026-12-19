using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniVRM10;

public class VRMMetaReader : MonoBehaviour {
    private GameObject vrmobject;
    private Vrm10Instance instance;
    private VRM10ObjectMeta meta;
    private string description;

    private GameObject descobject;
    private DescViewer desc;


    public void ReadVRMMeta(){
        //参照
        vrmobject = GameObject.Find("VRM1");
        instance = vrmobject.GetComponent<Vrm10Instance>();
        meta = instance.Vrm.Meta;

        descobject = GameObject.Find("Description");
        desc = descobject.GetComponent<DescViewer>();

        //一度空にする
        description = "";

        //読んでいく
        description += "名前:" + meta.Name;
        description += "\n作者:" + String.Join(",", meta.Authors);

        description += "\nアバター操作の許可:" + meta.AvatarPermission;
        description += "\n商用利用の許可:" + meta.CommercialUsage;

        description += "\n暴力表現の許可:" + meta.ViolentUsage.ToString();
        description += "\n性的表現の許可:" + meta.SexualUsage.ToString();
        description += "\n政治・宗教表現の許可:" + meta.PoliticalOrReligiousUsage.ToString();
        description += "\n反社会・憎悪表現の許可:" + meta.AntisocialOrHateUsage.ToString();

        description += "\nクレジット表記:" + meta.CreditNotation;

        //デバグ出力
        //Debug.Log(description);

        //出力、送る
        desc.ChangeDesc(description);
    }
}
