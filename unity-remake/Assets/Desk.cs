using UnityEngine;
using System;
using System.Linq;

namespace Corridor
{
    public partial class Probe
    {
        enum ScreenId {Title,Create,Hub,Shop,Explore,Result,Pause}
        ScreenId view;
        Record card=new Record(),saved;
        const string saveKey="Apartment.DotRemake.Record.v1";
        int step,tab,reward;
        bool shots,replace;
        string[] sections={"基础资料","属性","技能","天赋","确认"};
        static readonly string[] attrTips={"近战伤害","移动与先攻","生命上限","指挥点","观察与暴击","意志上限","小队光环","威慑","先攻与速度"};
        void Commit(){
            if(shots)return;
            var json=JsonUtility.ToJson(card);
            saved=Record.Read(json);
            PlayerPrefs.SetString(saveKey,json);
            PlayerPrefs.Save();
        }
        void Begin(){
            card=new Record();step=0;replace=false;view=ScreenId.Create;
        }
        void Enter(){
            ResetProbe();view=ScreenId.Explore;
        }
        void Finish(){
            if(view!=ScreenId.Explore || !walk.Escaped)return;
            reward=card.Reward(walk);
            if(walk.FoundPipe)card.items[0]=true;
            if(walk.Kits.Count>0)card.items[5]=true;
            card.points+=reward;card.runs++;view=ScreenId.Result;
            Commit();
        }
        bool Button(string text,float x,float y,float w,float h,bool on=false,bool enabled=true,int size=20){
            Rect r=new Rect(x,y,w,h);
            bool hot=enabled && r.Contains(Event.current.mousePosition);
            if(!fieldPage){
                Plate(!enabled?"Dormant":on?"Active":hot?"Over":"Strip",x,y,w,h);
                if(on)Band(x+12,y+h-10,w-25,hot?3:2,signal);
                Type(text,x,y,w,h,size-1,!enabled?Hex("544d42"):hot||on?ink:Hex("fff4d5"),on,true);
                return enabled && GUI.Button(r,"",GUIStyle.none);
            }
            GUI.color=enabled?Color.white:new Color(.8f,.8f,.8f,.55f);
            Pic(on?"Active":hot?"Tag":"Strip",x,y,w,h);
            GUI.color=Color.white;
            Text(text,x,y,w,h,size,!enabled?dim:!on&&hot?ink:cream,true,true);
            return enabled && GUI.Button(r,"",GUIStyle.none);
        }
        void Side(){
            PortraitMount("轮回者档案","D",false);
            Plate("Leaf",952,378,310,171);
            Plate("Caption",951,564,311,52);
            Plate("Leaf",951,625,311,68);
            for(int j=1;j<4;j++){
                GUI.color=new Color(.45f,.35f,.22f,.45f);
                GUI.DrawTexture(new Rect(973,386+j*39,262,1),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            Figure(0,1095,277,190);
            Text(string.IsNullOrWhiteSpace(card.alias)?"未署名":card.alias,966,285,280,42,24,ink,true,true);
            Text(card.Mode+"    /    "+(card.talent<0?"待选天赋":Record.Talents[card.talent]),949,332,320,32,17,rust,true,true);
            string[] labels={"生命上限","意志上限","防御","行动速度"};
            int[] values={card.Hp,card.Will,card.Defense,card.a[1]+card.a[8]/2+2};
            for(int i=0;i<4;i++){
                Text(labels[i],971,385+i*39,180,36,21,ink,true);
                Text(values[i].ToString(),1176,385+i*39,62,36,24,rust,true,true);
            }

            Text(card.team?"铁闸  ·  快刀  ·  药箱":"独狼撤离奖励 × 1.5",955,564,300,52,20,ink,true,true);
            Text(view==ScreenId.Create?"属性剩余 "+card.AttrLeft+"    技能剩余 "+card.SkillLeft:"奖励点  "+card.points+"    撤离  "+card.runs,955,625,300,68,20,rust,true,true);
        }
        void Header(string title,string tag){
            if(!fieldPage){TerminalHeader(title,tag);return;}
            Pic("Spread",0,0,1280,720);
            Heading(tag,title);
            Side();
        }
        void Creation(){
            Header("登记  /  "+sections[step],"主神空间     ·     轮回者登记");
            if(Button("推荐配点",681,34,177,49)) {card.Recommend();replace=false;GUI.FocusControl(null);}
            for(int i=0;i<5;i++)
                if(Button("0"+(i+1)+"  "+sections[i],42+i*164,111,157,49,step==i,true,18)){step=i;replace=false;GUI.FocusControl(null);}
            if(step==0){
                Plate("Binding",42,174,812,149);
                Plate("Inset",43,334,279,53);
                Text("登记轮回者代号",64,186,710,50,29,cream,true);
                Pic("Tag",59,246,552,66);
                var field=new GUIStyle(GUI.skin.textField){font=brush,fontSize=24,alignment=TextAnchor.MiddleLeft};
                field.normal.background=null;field.focused.background=null;field.hover.background=null;
                field.normal.textColor=field.focused.textColor=field.hover.textColor=ink;
                GUI.SetNextControlName("alias");
                card.alias=GUI.TextField(new Rect(92,256,480,46),card.alias,10,field);
                if(card.alias.Length==0 && GUI.GetNameOfFocusedControl()!="alias")Text("点击填写代号",98,257,426,43,21,rust,true);
                Text("最多十个字",632,253,200,45,17,dim);
                Text("选择入场方式",63,337,700,48,25,gold,true);
                for(int i=0;i<2;i++){
                    Plate("Binding",57+i*400,400,367,145);
                    if(Button(i==0?"独  狼":"四人小队",58+i*400,401,365,61,card.team==(i==1)))card.team=i==1;
                    Text(i==0?"只登记自己。成功撤离时，\n额外获得一半奖励点。":"登记铁闸、快刀和药箱。\n按基础倍率结算，暂未开放跟随。",71+i*400,468,359,76,18,cream,true);
                }
            }
            else if(step<=2){
                bool attr=step==1;
                Plate("Inset",41,167,817,44);
                Text(attr?"30 点预算    /    升到几级消耗几点，最高 6 级":"20 点预算    /    每级消耗 1 点，最高 5 级，天赋另计",62,167,710,43,19,cream,true);
                Text("剩余 "+(attr?card.AttrLeft:card.SkillLeft),739,164,115,46,23,gold,true);
                for(int i=0;i<(attr?9:12);i++){
                    int x=47+i%3*273,y=217+i/3*(attr?108:80);
                    int v=attr?card.a[i]:card.s[i];
                    Pic("Slate",x,y,261,attr?96:74);
                    Text((attr?Record.Attributes:Record.Skills)[i],x+22,y+9,83,50,22,cream,true);
                    if(Button("−",x+104,y+12,45,46,false,v>(attr?1:0),24))card.Adjust(attr,i,-1);
                    Text(v.ToString(),x+149,y+10,45,49,25,gold,true,true);
                    if(Button("+",x+194,y+12,45,46,false,v<(attr?6:5)&&(attr?v+1<=card.AttrLeft:card.SkillLeft>0),24))card.Adjust(attr,i,1);
                    if(attr){
                        Text(attrTips[i],x+21,y+56,108,27,15,dim,true);
                        Text(v==6?"满级":"下级 "+(v+1)+" 点",x+134,y+56,102,27,15,dim,true,true);
                    }
                }
            }
            else if(step==3){
                for(int i=0;i<5;i++){
                    int y=168+76*i;
                    bool active=card.talent==i;
                    if(Button("",45,y,812,75,active))card.talent=i;
                    Pic("Badge"+i,63,y+7,61,61);
                    Color tone=active || new Rect(45,y,812,75).Contains(Event.current.mousePosition)?ink:Hex("fff4d5");
                    Text(Record.Talents[i],139,y,204,75,21,tone,true);
                    Text(Record.Descriptions[i],338,y,506,75,17,tone,true);
                }
            }
            else{
                Plate("Binding",40,172,367,371);
                Plate("Binding",418,172,437,371);
                Pic("Stroke",61,223,321,5);
                Pic("Stroke",440,223,392,5);
                Text("属性记录",62,175,300,48,25,gold,true);
                Text("技能记录   ·   含天赋",442,175,370,48,25,gold,true);
                for(int i=0;i<12;i++){
                    if(i<9)Text(Record.Attributes[i]+"     "+card.a[i],65+(i%2)*167,236+i/2*54,160,42,22,cream,true);
                    Text(Record.Skills[i]+"     "+card.Skill(i),445+(i%2)*190,236+i/2*49,184,42,21,cream,true);
                }
            }
            Memo();
            string problem=card.Problem();
            Text(step==4?(problem!=""?problem:replace?"再次确认将替换当前角色存档。":"核对完毕。未使用的技能点可在兑换处继续分配。"):"可直接点选上方页签，推荐配点将重新分配属性和技能。",67,565,784,56,18,gold,true);
            if(Button(step==0?"返回标题":"上一步",41,654,168,53)){
                if(step==0)view=ScreenId.Title;else step--; replace=false;
            }
            if(Button(step==4?(replace?"确认替换存档":"确认，进入主神空间"):"下一步   →",557,654,304,53,true,step!=4||problem=="")){
                if(step<4)step++;
                else if(saved!=null && !replace)replace=true;
                else {card.alias=card.alias.Trim();Commit();view=ScreenId.Hub;}
                GUI.FocusControl(null);
            }
        }
        void Hub(){
            Header("主神空间","轮回回廊    /    通行处");
            if(Button("返回标题",683,35,175,48))view=ScreenId.Title;
            Brief();
            Passage(false);
            Text("01    惊变公寓",67,431,505,55,32,cream,true);
            Text("难度 D    /    历史存活率 12%",542,435,330,47,18,gold,true);
            Text("值班室里有一把消防门钥匙。找出它，活着离开这栋楼。",56,496,798,43,21,cream,true);
            Text("可选    给 402 室的陈叔送药，调查六份物证。敌人暂不行动。",67,565,780,54,19,dim,true);
            if(Button("档案与兑换",42,654,226,53)) {view=ScreenId.Shop;tab=0;}
            if(Button("进入副本  ·  惊变公寓",527,654,332,53,true))Enter();
        }
        void Shop(){
            Header("档案与兑换","主神空间    /    D 级兑换");
            for(int i=0;i<3;i++)if(Button(new[]{"属性强化","技能提升","物品收纳"}[i],46+i*272,111,258,50,tab==i))tab=i;
            var entries=tab==0?Record.Attributes:tab==1?Record.Skills:Record.Goods;
            for(int i=0;i<entries.Length;i++){
                int x=48+i%2*404,y=176+i/2*61;
                int cost=card.Price(tab,i);
                Plate("Binding",x-6,y-1,387,56);
                Text(entries[i]+(tab==2?"":"    "+(tab==0?card.a[i]:card.Skill(i))),x+13,y,175,53,22,cream,true);
                if(Button(cost<0?(tab==2?"已收纳":"已满级"):cost==0?"用 1 技能点":"兑换  "+cost,x+192,y,178,51,false,cost>=0&&card.points>=cost,18)){
                    if(card.Buy(tab,i))Commit();
                }
            }
            Memo();
            Text(tab==2?"物品仅登记入库，装备与消耗效果尚未接入。":"兑换后自动存档。优先使用未分配的技能点。",67,567,780,51,19,gold,true);
            if(Button("返回主神空间",45,655,246,50))view=ScreenId.Hub;
        }
        void ReturnPage(){
            bool end=view==ScreenId.Result;
            Header(end?"撤离记录":"暂停探索","惊变公寓    /    "+walk.Here.name);
            Brief();
            if(end)Passage(true);else Pic("Gate",65,114,768,292);
            Text(end?"回归完成    /    惊变公寓":"你在纸边折了个角。",67,425,777,60,29,cream,true);
            Text("物证 "+walk.Notes.Count+" / 6      陈叔 "+(walk.Saved?"已送药":"未送药"),56,492,705,45,21,dim,true);
            Text(end?"基础 1000   撤离 20   送药 "+(walk.Saved?10:0)+"   物证 "+walk.Notes.Count*5+"   × "+(card.team?"1":"1.5")+"    合计 +"+reward:"返回主神空间会放弃本次探索，保留已登记的角色。",67,566,779,56,20,gold,true);
            if(Button("返回主神空间",44,654,244,51,end))view=ScreenId.Hub;
            if(Button(end?"再次进入":"继续探索",620,654,233,51,!end)){
                if(end)Enter();else view=ScreenId.Explore;
            }
        }
    }
}
