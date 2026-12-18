using System.Collections.Generic;
using UnityEngine;

namespace Corridor
{
    public partial class Probe
    {
        // Freeze the palette for one GUI event. A button may change the next screen mid-draw.
        readonly Dictionary<string,Texture2D> terminal=new Dictionary<string,Texture2D>();
        readonly Dictionary<string,Texture2D> apartment=new Dictionary<string,Texture2D>();
        Dictionary<string,Texture2D> art;
        bool fieldPage;
        readonly Color signal=Hex("a03824"), soot=Hex("282526"), blue=Hex("3c4847"), accent=Hex("872e1d");
        void SelectTheme()
        {
            fieldPage=view==ScreenId.Explore || view==ScreenId.Pause;
            art=fieldPage?apartment:terminal;
            ink=fieldPage?Hex("242231"):soot;
            rust=fieldPage?Hex("962e28"):Hex("a13917");
            cream=fieldPage?Hex("e8dec8"):soot;
            gold=fieldPage?Hex("ffcb80"):accent;
            dim=fieldPage?Hex("a4b7be"):Hex("43423d");
        }
        void Band(float x,float y,float w,float h,Color c){
            GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        void Type(string label,float x,float y,float width,float height,int size,Color color,bool strong=false,bool center=false)
        {
            var style=new GUIStyle {font=brush,fontSize=size,fontStyle=strong && size>=22?FontStyle.Bold:FontStyle.Normal,
                alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,wordWrap=false};
            style.normal.textColor=color;
            GUI.Label(new Rect(x,y,width,height),label,style);
        }
        void Front()
        {
            GUI.color=Color.white;
            Pic("Aperture",0,0,1280,720);
            Pic("Emblem",86,84,57,57);
            Type("主神空间  ·  轮回者手册",151,86,287,28,21,soot);
            Type("第  01  册     /     通行记录",151,116,275,20,15,blue);
            Type("轮回回廊",88,141,352,108,80,soot,true);
            Type("R E C U R S I O N    C O R R I D O R",92,271,330,29,16,blue,true);
            string[] actions={"新的开始","继续","退出"};
            for(int i=0;i<3;i++){
                float y=365+i*74;
                var hit=new Rect(82,y,317,57);
                bool available=i!=1 || saved!=null;
                bool hover=available && hit.Contains(Event.current.mousePosition);
                Plate(!available?"Muted":hover?"Over":i==0?"Active":"Strip",82,y,317,57);
                Color fg=!available?Hex("514940"):hover||i==0?soot:Hex("fff4d5");
                Type("0"+(i+1),100,y,40,57,15,fg);
                Band(137,y+17,1,23,fg);
                Type(actions[i],158,y,197,57,21,fg,true);
                Type("→",350,y-1,40,57,23,fg);
                if(available && GUI.Button(hit,"",GUIStyle.none)){
                    if(i==0)Begin();
                    if(i==1){card=Record.Read(JsonUtility.ToJson(saved));view=ScreenId.Hub;}
                    if(i==2)Application.Quit();
                }
            }
            Type("档号    RC  —  0001",196,642,241,32,16,soot);
        }
        void Passage(bool returned)
        {
            Pic("Stub",41,103,816,309);
            Pic("Transit",63,127,598,252);
            Pic("Clip",110,95,80,46);
            Type("世界通行票",678,138,175,40,23,soot,true,true);
            Type("第  01  界",684,186,160,29,18,blue,false,true);
            if(returned)Pic("Stamp",708,218,107,107);
            else{
                Pic("Emblem",733,226,67,67);
                var ticket=new Rect(48,111,798,292);
                bool hover=ticket.Contains(Event.current.mousePosition);
                Type(hover?"点击进入 →":"准予进入",684,298,160,32,19,signal,false,true);
                if(GUI.Button(ticket,"",GUIStyle.none))Enter();
            }
            Type(returned?"已回归":"惊变公寓",687,382,158,18,15,soot,false,true);
        }
        void TerminalHeader(string title,string tag)
        {
            Pic("Console",0,0,1280,720);
            Plate("Binding",36,15,826,80);
            Pic("Emblem",52,28,53,53);
            if(view!=ScreenId.Hub && view!=ScreenId.Result)Pic("Clip",440,0,83,48);
            Type(tag,118,21,504,24,14,dim);
            Type(title,116,41,512,48,29,cream,true);
            Type("轮回者档案",954,24,212,40,24,ink,true);
            Type("ID   /   01",1162,29,101,33,15,blue,true);
            Band(954,71,293,2,soot);
            Band(954,71,66,4,signal);
            Pic("Pilot",949,78,302,215);
            if(view!=ScreenId.Create)Pic("Stamp",1173,200,81,81);
            Plate("Active",947,293,304,47);
            Type(string.IsNullOrWhiteSpace(card.alias)?"未登记":card.alias,950,293,298,47,21,cream,true,true);
            Type(card.Mode+"   /   "+(card.talent<0?"未选天赋":Record.Talents[card.talent]),942,341,315,40,16,blue,false,true);
            Plate("Tile",947,388,305,166);
            string[] labels={"生命上限","意志上限","防御","行动速度"};
            int[] values={card.Hp,card.Will,card.Defense,card.a[1]+card.a[8]/2+2};
            for(int i=0;i<4;i++){
                int y=392+39*i;
                Type(labels[i],966,y,144,39,17,blue);
                Type(values[i].ToString(),1187,y,49,39,20,ink,true,true);
                Band(1089,y+18,78,3,Hex("a6977f"));
                Band(1089,y+18,78*Mathf.Clamp01(values[i]/(i==0?36f:12f)),4,i==0?signal:blue);
                for(int notch=1;notch<6;notch++)Band(1089+13*notch,y+16,2,8,Hex("dfceaa"));
            }
            Pic("Tack",946,573,27,27);
            Type(card.team?"铁闸  ·  快刀  ·  药箱":"独狼撤离奖励 × 1.5",944,565,311,44,17,blue,true,true);
            Plate("Inset",946,623,307,67);
            Type(view==ScreenId.Create?"属性剩余 "+card.AttrLeft+"    技能剩余 "+card.SkillLeft:"奖励点 "+card.points+"    撤离 "+card.runs,948,623,303,67,17,accent,true,true);
        }
    }
}
