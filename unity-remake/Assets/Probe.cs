using UnityEngine;
using System.Linq;

namespace Corridor
{
    public partial class Probe : MonoBehaviour
    {
        Walk walk;
        string result = "空格  调查检定    /    T  行动顺序";
        Timeline turns;
        Font uiFont;
        void Awake()
        {
            uiFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},21);
            shots=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bookShots")>=0;
            if(!shots&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-remakeShots")<0)saved=Record.Read(PlayerPrefs.GetString(saveKey,""));
            LoadArt();
            ResetProbe();
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-probeCheck")>=0)
            {
                Debug.Log("PROBE "+walk.Here.name+" glyph="+uiFont.HasCharacter('楼'));
                Application.Quit();
            }
        }
        void ResetProbe()
        {
            journal=false; page=0;
            result="空格  调查检定    /    T  行动顺序";
            walk=new Walk(JsonUtility.FromJson<Apartment>(Resources.Load<TextAsset>("Apartment").text));
            if(!shots)walk.Run=new RemakeRun(walk,card.Hp,()=>Random.Range(1,11)); turns=new Timeline((card.team ? new[]{new Actor("铁闸",5,5,32),new Actor("快刀",8,8,16),new Actor("药箱",5,6,20)}:new Actor[0]).Concat(new[]{new Actor(card.alias,card.a[1]+card.a[8]/2+2,card.a[1]+card.a[8],card.Hp),new Actor("逐尸",3,1,6),new Actor("爬行者",6,6,8)}).ToArray());
        }
        void OnGUI()
        {
            var ev=Event.current;
            if (ev.type==EventType.KeyDown)
            {
                if(view!=ScreenId.Explore){
                    if(view==ScreenId.Title && (ev.keyCode==KeyCode.Return || ev.keyCode==KeyCode.Space)){
                        Begin();ev.Use();
                    }else if(ev.keyCode==KeyCode.Escape){
                        if(view==ScreenId.Pause)view=ScreenId.Explore;
                        else if(view==ScreenId.Result || view==ScreenId.Shop)view=ScreenId.Hub;
                        else view=ScreenId.Title;
                        ev.Use();
                    }
                    DrawBook();return;
                }
                if(ev.keyCode==KeyCode.Escape){if(journal)journal=false;else view=ScreenId.Pause;ev.Use();return;}
                if(ev.keyCode==KeyCode.J){journal=!journal;page=0;ev.Use();return;}
                if(journal){
                    int count=Mathf.Max(1,walk.Notes.Count);
                    if(ev.keyCode==KeyCode.LeftArrow)page=(page+count-1)%count;
                    if(ev.keyCode==KeyCode.RightArrow)page=(page+1)%count;
                    ev.Use();return;
                }
                if(walk.Run!=null&&walk.Run.Locked){
                    if(walk.Run.Failed){if(ev.keyCode==KeyCode.R) ResetProbe();}
                    else {if(ev.keyCode==KeyCode.F)walk.Run.Command(0); if(ev.keyCode==KeyCode.G)walk.Run.Command(1);
                          if(ev.keyCode==KeyCode.Space)walk.Run.Command(2); if(ev.keyCode==KeyCode.R)walk.Run.Command(3);}
                    ev.Use();DrawBook();return;
                }
                switch(ev.keyCode)
                {
                    case KeyCode.UpArrow: case KeyCode.W: walk.Move(Cell.Directions[1]); break;
                    case KeyCode.DownArrow: case KeyCode.S: walk.Move(Cell.Directions[0]); break;
                    case KeyCode.LeftArrow: case KeyCode.A: walk.Move(Cell.Directions[3]); break;
                    case KeyCode.RightArrow: case KeyCode.D: walk.Move(Cell.Directions[2]); break;
                    case KeyCode.E: walk.Inspect(); break; case KeyCode.Q: walk.Run?.Tick(); break;
                    
                    case KeyCode.Space:
                        var check=Check.Roll(()=>Random.Range(1,11),card.a[4],card.Skill(5),Category.Mental,0,card.talent==1?1:0);
                        result=check.AutomaticFailure?"调查 0 级，心智检定自动失败":"调查  "+string.Join(" ",check.Rolls.Take(10))+"   成功 "+check.Total; break;
                    case KeyCode.T: result="行动预览  "+string.Join(" › ",turns.Preview(3));break;
                }
                ev.Use();
            }
            Finish();
            DrawBook();
        }
        void WriteRemakeShot(string file){
            var shot=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            shot.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            shot.Apply();System.IO.File.WriteAllBytes(file,shot.EncodeToPNG());Destroy(shot);
        }
        System.Collections.IEnumerator Start()
        {
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-remakeShots")>=0) {
                shots=true; Application.runInBackground=true;
                var dir=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../shots-remake"));
                System.IO.Directory.CreateDirectory(dir);
                card.Recommend(); Enter();
                walk.Run=new RemakeRun(walk,card.Hp,()=>8);
                walk.GoTo(walk.Here.exits.Single(d=>d.room=="corridor_n").cell);
                yield return new WaitForSecondsRealtime(1f);
                for(int i=0;i<4;i++)yield return new WaitForEndOfFrame();
                WriteRemakeShot(System.IO.Path.Combine(dir,"remake-patrol.png"));
                yield return new WaitForSecondsRealtime(1f);
                for(int i=0;i<24&&walk.Run.Fight==null;i++){
                    var target=walk.Run.Here.FirstOrDefault(t=>!t.Down);
                    if(target==null)break;
                    walk.GoTo(target.Cell);
                }
                if(walk.Run.Fight==null){Debug.LogError("DOT SHOT FAIL: could not trigger encounter"); Application.Quit(2);yield break;}
                for(int i=0;i<4;i++)yield return new WaitForEndOfFrame();
                WriteRemakeShot(System.IO.Path.Combine(dir,"remake-combat.png"));
                yield return new WaitForSecondsRealtime(2f);
                Debug.Log("DOT SHOTS PASS"); Application.Quit();yield break;
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bookShots")<0) yield break;
            Application.runInBackground=true;
            yield return new WaitForSecondsRealtime(3f);
            foreach(string key in new[]{"cover","basic","attr","skills","talents","review","hub","shop","stair","north","duty","clue","chen","lobby","pause","result","returnHub"})
            {
                if(key=="basic") Begin();
                if(key=="skills")step=2;
                if(key=="review")step=4;
                if(key=="shop")view=ScreenId.Shop;
                if(key=="chen"){journal=false;walk.GoTo(new Cell(0,1));walk.GoTo(new Cell(4,4));}
                if(key=="lobby"){walk.GoTo(new Cell(4,3));walk.GoTo(new Cell(4,0));walk.GoTo(new Cell(9,4));}
                if(key=="pause")view=ScreenId.Pause;
                if(key=="returnHub")view=ScreenId.Hub;
                if(key=="result"){view=ScreenId.Explore;walk.GoTo(new Cell(11,3));walk.GoTo(new Cell(4,3));Finish();}
                if(key=="attr"){Begin();card.Recommend();step=1;}
                if(key=="talents")step=3;
                if(key=="hub")view=ScreenId.Hub;
                if(key=="stair") Enter();
                if(key=="north") foreach(char c in "rrrrddddd") walk.Move(Cell.Directions[c=='r'?2:0]);
                if(key=="duty") for(int i=0;i<14;i++) walk.Move(Cell.Directions[2]);
                if(key=="clue") {walk.Move(Cell.Directions[0]); walk.Inspect(); journal=true;}
                for(int i=0;i<4;i++)yield return new WaitForEndOfFrame();
                var shot=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
                shot.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
                shot.Apply();
                System.IO.File.WriteAllBytes(Application.dataPath+"/../../"+key+".png",shot.EncodeToPNG());
                Destroy(shot);
            }
            Application.Quit();
        }
    }
}



