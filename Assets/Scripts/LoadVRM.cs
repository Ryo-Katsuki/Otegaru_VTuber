using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using UnityEngine;
using UniVRM10;

public class LoadVRM : MonoBehaviour {

    private Vrm10Instance instance;

    private GameObject vrm = null;
    private Animator anim = null;
    public RuntimeAnimatorController newAnim;

    private GameObject upperparent;
    private LookController lookcont;
    private VRMMetaReader metareader;

    //UIから呼ばれる
    public void ClickLoadButton(){
        string path = OpenFileDialog.OpenVRMFileDialog();
        LoadVRMModel(path);
    }

    async void LoadVRMModel(string path){
        //ファイル確認
        if (!File.Exists(path)){
            return;
        }

        //動的に読み込み
        instance = await Vrm10.LoadPathAsync(path);
        instance.transform.SetParent(this.transform);
        instance.transform.localPosition = Vector3.zero;

        //コンポーネント追加
        vrm = GameObject.Find("VRM1");
        anim = vrm.GetComponent<Animator>();
        anim.runtimeAnimatorController = newAnim;
        vrm.AddComponent<IKController>();
        vrm.AddComponent<ExpressionController>();

        //ロード待ち
        await Task.Delay(1000);

        //トラッキング有効化
        lookcont = GetComponent<LookController>();
        lookcont.SetUp();

        //メタ情報読み出し
        metareader = GetComponent<VRMMetaReader>();
        metareader.ReadVRMMeta();
    }
}
