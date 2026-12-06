using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RenkPatlamasiBootstrap : MonoBehaviour
{
    void Awake()
    {
        Screen.orientation=ScreenOrientation.Portrait;
        var canvasGO=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920);
        var root=canvasGO.transform;
        Panel(root,"Background",new Color32(247,248,252,255),new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero);
        var title=Text(root,"RENK PATLAMASI",58,FontStyles.Bold,new Vector2(.5f,.94f),new Vector2(.5f,.94f),new Vector2(0,0),new Vector2(950,100),new Color32(35,45,65,255));
        var level=Text(root,"SEVİYE 1 / 30",38,FontStyles.Bold,new Vector2(.5f,.865f),new Vector2(.5f,.865f),Vector2.zero,new Vector2(800,70),new Color32(60,70,90,255));
        var stats=Text(root,"PUAN 0       HEDEF 350       HAMLE 18",30,FontStyles.Normal,new Vector2(.5f,.80f),new Vector2(.5f,.80f),Vector2.zero,new Vector2(1000,70),new Color32(70,80,100,255));
        var board=Panel(root,"Board",new Color32(232,236,244,255),new Vector2(.5f,.48f),new Vector2(.5f,.48f),Vector2.zero,new Vector2(640,760)).GetComponent<RectTransform>();
        var game=gameObject.AddComponent<RenkPatlamasiGame>();
        game.boardRoot=board;
        var texts=stats.GetComponent<TMP_Text>();
        game.levelText=level.GetComponent<TMP_Text>();
        game.scoreText=Text(root,"PUAN 0",30,FontStyles.Bold,new Vector2(.22f,.80f),new Vector2(.22f,.80f),Vector2.zero,new Vector2(300,70),new Color32(70,80,100,255)).GetComponent<TMP_Text>();
        game.targetText=Text(root,"HEDEF 350",30,FontStyles.Bold,new Vector2(.5f,.80f),new Vector2(.5f,.80f),Vector2.zero,new Vector2(300,70),new Color32(70,80,100,255)).GetComponent<TMP_Text>();
        game.movesText=Text(root,"HAMLE 18",30,FontStyles.Bold,new Vector2(.78f,.80f),new Vector2(.78f,.80f),Vector2.zero,new Vector2(300,70),new Color32(70,80,100,255)).GetComponent<TMP_Text>();
        var msg=Text(root,"Aynı renkten 3 veya daha fazlasını eşleştir!",28,FontStyles.Normal,new Vector2(.5f,.20f),new Vector2(.5f,.20f),Vector2.zero,new Vector2(950,90),new Color32(60,70,90,255));
        game.messageText=msg.GetComponent<TMP_Text>();
        var next=ButtonUI(root,"SONRAKİ SEVİYE",new Vector2(.5f,.11f),new Vector2(430,100),new Color32(55,155,110,255));
        game.nextButton=next; next.onClick.AddListener(game.NextLevel);
        var restart=ButtonUI(root,"YENİDEN DENE",new Vector2(.5f,.045f),new Vector2(430,85),new Color32(75,115,190,255));
        restart.onClick.AddListener(game.RestartLevel);
    }
    GameObject Panel(Transform parent,string name,Color color,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>(); r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size;
        go.GetComponent<Image>().color=color; return go;
    }
    GameObject Text(Transform p,string s,int size,FontStyles style,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 dims,Color color)
    {
        var go=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(p,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=dims;
        var t=go.GetComponent<TextMeshProUGUI>();t.text=s;t.fontSize=size;t.fontStyle=style;t.alignment=TextAlignmentOptions.Center;t.color=color;return go;
    }
    Button ButtonUI(Transform p,string label,Vector2 anchor,Vector2 size,Color color)
    {
        var go=Panel(p,label,color,anchor,anchor,Vector2.zero,size);
        var b=go.AddComponent<Button>();
        Text(go.transform,label,30,FontStyles.Bold,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,Color.white);
        return b;
    }
}
