using UnityEngine;
using System.Collections.Generic;

namespace Corridor
{
    public partial class Probe
    {
        // Each source reserves a 12 px border. The centre stretches without widening the bevel.
        readonly Dictionary<string, GUIStyle> frames=new Dictionary<string,GUIStyle>();
        void Plate(string id,float x,float y,float width,float height)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(height<40){
                Pic(id,x,y,width,height);
                return;
            }
            string frameKey=(fieldPage?"Night/":"Terminal/")+id;
            if(!frames.TryGetValue(frameKey,out var style)){
                style=new GUIStyle {border=new RectOffset(12,12,12,12)};
                style.normal.background=art[id];
                frames.Add(frameKey,style);
            }
            style.Draw(new Rect(x,y,width,height),false,false,false,false);
        }
        void Heading(string group,string title)
        {
            Plate("Binding",21,6,847,88);
            Pic("Bookmark",32,7,25,70);
            Text(group,72,11,510,28,15,dim);
            Text(title,69,35,500,53,36,cream,true);
        }
        void PortraitMount(string title,string seal,bool field)
        {
            Plate("Leaf",951,19,312,field?341:349);
            Plate("Binding",944,23,215,51);
            Text(title,962,23,193,51,26,cream,true);
            Pic("Seal",1183,22,68,61);
            Text(seal,1183,22,68,61,18,rust,true,true);
            Pic("Tape",1064,6,95,28);
            Plate("Caption",963,field?310:285,288,44);
        }
        void Memo()
        {
            Plate("Binding",29,561,839,66);
            if(fieldPage)Pic("Bookmark",39,561,18,47);else Pic("Tack",35,578,28,28);
        }
        void Brief()
        {
            Plate("Binding",29,421,839,126);
            if(fieldPage)Pic("Bookmark",39,421,17,50);else Pic("Tack",35,441,28,28);
            Memo();
        }
        void FieldBar()
        {
            Plate("Binding",21,555,847,86);
            Plate("Inset",24,649,843,61);
            Plate("Inset",519,563,338,35);
            Pic("Bookmark",30,555,16,43);
            Pic("Stroke",45,597,802,5);
        }
        void KeyHint(string key,string action,int x,int keyWidth)
        {
            Plate("Caption",x,605,keyWidth,28);
            Text(key,x,604,keyWidth,28,14,ink,false,true);
            Text(action,x+keyWidth+6,602,86,33,15,cream);
        }
        // Keep closing punctuation with the preceding character, including explicit paragraph breaks.
        void NoteBody(string body)
        {
            var style=new GUIStyle {font=brush,fontSize=19,alignment=TextAnchor.UpperLeft};
            style.normal.textColor=ink;
            string lines="";
            for(int size=19;size>=14;size--){
                style.fontSize=size;
                string row="";
                lines="";
                foreach(char c in body){
                    if(c=='\n'){lines+=row+"\n";row="";continue;}
                    if(row.Length>0 && style.CalcSize(new GUIContent(row+c)).x>271){
                        int cut=row.Length;
                        if("，。！？、；：」』）》…".IndexOf(c)>=0 || "「『（《".IndexOf(row[cut-1])>=0)cut--;
                        lines+=row.Substring(0,cut)+"\n";
                        row=row.Substring(cut);
                    }
                    row+=c;
                }
                lines+=row;
                if(style.CalcHeight(new GUIContent(lines),277)<=150)break;
            }
            GUI.Label(new Rect(968,419,279,152),lines,style);
        }
        bool Sign(string text,int x,int y)
        {
            var hit=new Rect(x-44,y,88,26);
            bool hover=!journal&&hit.Contains(Event.current.mousePosition);
            Plate(hover?"Caption":"Waymark",x-45,y-1,90,28);
            Text(text,x-44,y,88,26,16,hover?ink:gold,true,true);
            return !journal && GUI.Button(hit,"",GUIStyle.none);
        }
    }
}
