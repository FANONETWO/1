using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Corridor
{
    public partial class Probe
    {

        Font brush;
        bool journal;
        int page;
        static Color Hex(string h){ColorUtility.TryParseHtmlString("#"+h,out Color c);return c;}
        Color ink=Hex("242231"), rust=Hex("962e28"), cream=Hex("e8dec8"), gold=Hex("ffcb80"), dim=Hex("a4b7be");
        void LoadArt()
        {
            brush=Font.CreateDynamicFontFromOSFont(new[]{"KaiTi","STKaiti","Microsoft YaHei"},30);
            foreach(var tex in Resources.LoadAll<Texture2D>("Night")) apartment[tex.name]=tex;
            foreach(var tex in Resources.LoadAll<Texture2D>("Terminal")) terminal[tex.name]=tex;
            SelectTheme();
            Debug.Log("UI loaded "+terminal.Count+" terminal, "+apartment.Count+" apartment");
        }
        void Pic(string key,float x,float y,float w,float h)
        {
            GUI.DrawTexture(new Rect(x,y,w,h),art[key]);
        }
        void Text(string s,float x,float y,float w,float h,int size,Color c,bool hand=false,bool center=false)
        {
            var style=new GUIStyle { font=hand||!fieldPage?brush:uiFont,fontSize=size,wordWrap=true,
                alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft };
            style.normal.textColor=c;
            GUI.Label(new Rect(x,y,w,h),s,style);
        }
        static readonly string[] models={"Witness","Infected","Crawler","Porter","Chen","Gui","Walker","Scream","Hound","Cadaver","Swollen"};
        void Figure(int n,float cx,float bottom,float height)
        {
            if(n==8){Pic("Hound",cx-height*.5f,bottom-height*.86f,height,height);return;}
            float width=height*140/180;
            Pic(models[n]+(height<130?"Map":"Study"),cx-width/2,bottom-height*174/180,width,height);
        }
        int CastId(string id)
        {
            switch(id){
                case "chen": return 4; case "agui":return 5;
                case "hound":return 8; case "crawler":return 2; case "cadaver":return 9; case "walker":return 6;
                case "brute":return 3; case "bloater":return 10;
                case "screamer":return 7;
                default:return 1;
            }
        }
        void Map(Room r)
        {
            int rows=r.tiles.Length,cols=r.tiles[0].Length;
            int s=Math.Min(812/cols,410/(rows+1));
            int ox=455-cols*s/2,oy=324-(rows-1)*s/2;
            Pic("Room_"+r.id,ox,oy-s,cols*s,(rows+1)*s);
            var ev=Event.current;
            var target=new Cell(Mathf.FloorToInt((ev.mousePosition.x-ox)/s),Mathf.FloorToInt((ev.mousePosition.y-oy)/s));
            bool canMove=!journal&&(walk.Run==null||!walk.Run.Locked);
            if(r.Tile(target)!='#' && canMove){
                Pic("Player",ox+target.x*s,oy+target.y*s,s,s);
                if(ev.type==EventType.MouseDown && ev.button==0){
                    walk.GoTo(target);ev.Use();Finish();return;
                }
            }
            foreach(var d in r.exits)
            {
                int x=ox+d.cell.x*s+s/2,y=oy+d.cell.y*s;
                bool below=d.cell.y==rows-1;
                int ty=below ? y+s-1 : oy-s-25;
                if(!below && d.cell.y>0 && cols<18){
                    int side=d.cell.x==0?-1:1;
                    x+=side*(s/2+43);ty=y+s/2-13;
                }
                if(canMove&&Sign(walk.Data.Find(d.room).name,x,ty)){walk.GoTo(d.cell);return;}
            }
            foreach(var m in walk.Run==null?r.npcs.Concat(r.enemies):r.npcs)
            {
                float x=ox+(m.pos.x+.5f)*s,b=oy+(m.pos.y+1)*s;
                if(!walk.Position.Equals(m.pos)) Figure(CastId(m.id),x,b,s*1.22f);
                if(r.enemies.Contains(m)) Pic("Threat",x+s*.16f,b-s,s*.34f,s*.34f);
            }
            if(walk.Run!=null){
                foreach(var t in walk.Run.Here.Where(z=>!z.Down)){
                    for(int y=0;y<rows;y++)for(int x=0;x<cols;x++)
                        if(walk.Run.InSight(t,new Cell(x,y))){
                            var before=GUI.color;GUI.color=new Color(1f,.25f,.15f,t.Alert>0?.30f:.15f);
                            GUI.DrawTexture(new Rect(ox+x*s,oy+y*s,s,s),Texture2D.whiteTexture);GUI.color=before;
                        }
                }
                foreach(var t in walk.Run.Here){
                    float ex=ox+(t.Cell.x+.5f)*s,b=oy+(t.Cell.y+1)*s;
                    if(t.Down){Text("×",ex-s/2,b-s,s,s,25,dim,false,true);continue;}
                    Figure(CastId(t.Marker.id),ex,b,s*1.22f);
                    Text(t.Alert>0?"!":t.Facing.x>0?"→":t.Facing.x<0?"←":t.Facing.y>0?"↓":"↑",ex-s/2,b-s,s,22,20,gold,false,true);
                }
            }
            float cx=ox+(walk.Position.x+.5f)*s,bot=oy+(walk.Position.y+1)*s;
            Pic("Player",cx-s*.56f,bot-s*.46f,s*1.12f,s*.54f);
            Figure(0,cx,bot,s*1.26f);
            foreach(var m in r.spots)
                Pic("Note",ox+(m.pos.x+.63f)*s,oy+(m.pos.y+.06f)*s,.41f*s,.41f*s);
        }
        void DrawBook()
        {
            SelectTheme();
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            switch(view){
                case ScreenId.Title:Front();return;
                case ScreenId.Create:Creation();return;
                case ScreenId.Shop:Shop();return;
                case ScreenId.Hub:Hub();return;
                case ScreenId.Pause:case ScreenId.Result:ReturnPage();return;
            }
            Pic("Spread",0,0,1280,720);
            var r=walk.Here;
            Heading("惊变公寓    /    一层",r.name);
            Plate("Inset",550,26,298,48);
            Text("09.13    夜间记录     /     "+(Array.IndexOf(walk.Data.rooms,r)+1).ToString("00")+"  /  11",550,26,298,48,16,dim,false,true);
            FieldBar();
            Map(r);
            if(walk.Run!=null&&walk.Run.Locked){ DrawEncounter();return; } var current=r.npcs.Concat(r.spots).FirstOrDefault(m=>m.pos.Equals(walk.Position));
            string hint=current==null?"点击地面移动，Q 等一步看巡逻":"E   调查  ·  "+current.label;
            Text(hint,55,562,456,33,19,gold);
            Text("钥匙 "+(walk.Key?"已取":"未取")+"     陈叔 "+(walk.Saved?"已送药":"未送药")+"     物证 "+walk.Notes.Count+" / 6",519,563,338,35,16,cream,false,true);
            KeyHint("WASD","移动",48,63);
            KeyHint("E","调查",176,34);
            KeyHint("J","翻阅物证",279,34);
            KeyHint("Esc","暂停",417,49);
            Pic("Note",618,609,21,21);Text("调查",646,601,65,37,16,cream);
            Pic("Threat",712,609,21,21);Text("敌人方向 / 警戒",740,601,130,37,16,cream);
            Text(card.alias+"    生命 "+(walk.Run?.Health??card.Hp)+"    意志 "+card.Will+"    防御 "+card.Defense,45,654,422,49,16,dim);
            Text(result,475,654,377,49,16,dim);
            var actor=r.npcs.Concat(r.enemies).OrderBy(m=>Math.Abs(m.pos.x-walk.Position.x)+Math.Abs(m.pos.y-walk.Position.y)).FirstOrDefault();
            int n=actor==null?0:CastId(actor.id);
            string name=actor==null?card.alias:actor.label??walk.Data.enemies.First(e=>e.id==actor.id).name;
            PortraitMount("现场速写","档 01",true);
            Plate("Leaf",951,374,312,208);
            Plate("Caption",946,366,220,42);
            Plate("Caption",951,643,312,54);
            Figure(n,1103,300,208);
            Text(name,967,309,280,44,21,ink,true,true);
            var notes=walk.Data.clues.Where(c=>walk.Notes.Contains(c.id)).ToArray();
            string body=walk.Message;
            if(journal)body=notes.Length==0?"还没有找到物证。":notes[page%notes.Length].text;
            Text(journal?"物证摘录    "+(notes.Length==0?"":(page%notes.Length+1)+" / "+notes.Length):"现场手记",962,365,196,42,21,rust,true);
            NoteBody(body);
            if(journal){
                if(Button("上一页",960,589,92,39,false,notes.Length>1,16))page=(page+notes.Length-1)%notes.Length;
                if(Button("下一页",1057,589,92,39,false,notes.Length>1,16))page=(page+1)%notes.Length;
                if(Button("收起",1154,589,92,39,false,true,16))journal=false;
            }else if(Button("翻阅物证   /   J",965,586,274,44,false,true,17)){journal=true;page=0;}
            Text(walk.Escaped?"这页写完了。":walk.Key?"去大堂东侧的消防门。":"先找值班室的钥匙。",955,643,304,54,20,ink,true,true);
        }
    }
}

