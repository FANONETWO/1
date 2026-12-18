using System;
using System.Linq;
using UnityEngine;

namespace Corridor
{
    [Serializable] public class Record
    {
        public string alias="";
        public bool team;
        public int[] a=Enumerable.Repeat(1,9).ToArray(),s=new int[12];
        public bool[] items=new bool[8];
        public int talent=-1,points,runs;
        public static readonly string[] Attributes={"力量","敏捷","耐力","智力","感知","决心","风度","操控","沉着"};
        public static readonly string[] Skills={"肉搏","白刃","枪械","躲藏","求生","调查","医学","神秘学","交际","胁迫","掩饰","感受"};
        public static readonly string[] Talents={"街头格斗者","末世学者","天生话术","老练幸存者","射击俱乐部会员"};
        public static readonly string[] Descriptions={"肉搏、白刃各 +1    ·    近战伤害 +1","调查、医学、神秘学各 +1    ·    知识检定 +1 成功","交际、胁迫、掩饰各 +1    ·    互动检定 +1 成功","求生、躲藏各 +1    ·    生命上限 +4","枪械 +1    ·    远程伤害 +1    ·    弹药 +4"};
        static readonly int[][] bonus={new[]{0,1},new[]{5,6,7},new[]{8,9,10},new[]{3,4},new[]{2}};
        public static readonly string[] Goods={"钢管","开山刀","手枪","防刺背心","战术背心","急救包","镇定剂","血脉稳定剂"};
        static readonly int[] prices={80,140,200,100,180,50,40,200};
        public int AttrLeft=>30-a.Sum(v=>v*(v+1)/2-1);
        public int SkillLeft=>20-s.Sum();
        public int Hp=>8+4*a[2]+(talent==3?4:0);
        public int Will=>a[5]*2;
        public int Skill(int i)=>s[i]+trained[i]+(talent>=0 && bonus[talent].Contains(i)?1:0);
        public int Defense=>a[1]+Skill(3)/2;
        public string Mode=>team?"四人小队":"独狼";
        public string Problem(){
            if(string.IsNullOrWhiteSpace(alias))return "请填写代号";
            if(a.Any(v=>v<6 && v+1<=AttrLeft))return "还有可分配的属性点";
            if(talent<0)return "请选择出身天赋";
            return "";
        }
        public void Recommend(){
            a=new[]{3,3,4,1,3,2,2,1,2};
            s=new[]{1,3,2,3,2,3,2,0,1,1,0,2};
            if(talent<0)talent=3;
            if(string.IsNullOrWhiteSpace(alias))alias="幸存者";
        }
        public bool Adjust(bool attr,int i,int delta){
            int[] values=attr?a:s;
            int val=values[i]+delta;
            if(Math.Abs(delta)!=1 || val<(attr?1:0) || val>(attr?6:5))return false;
            if(delta>0 && (attr?AttrLeft<val:SkillLeft==0))return false;
            values[i]=val;return true;
        }
        public int Price(int tab,int i){
            if(tab==0)return a[i]>=6?-1:a[i]*80;
            if(tab==1)return Skill(i)>=5?-1:SkillLeft>0?0:Skill(i)==0?90:60;
            return items[i]?-1:prices[i];
        }
        // Store purchases are tracked separately from the creation budget.
        public int[] trained=new int[12];
        public bool Buy(int tab,int i){
            int cost=Price(tab,i);
            if(cost<0 || cost>points)return false;
            points-=cost;
            if(tab==0)a[i]++;
            else if(tab==1){if(cost==0)s[i]++;else trained[i]++;}
            else items[i]=true;
            return true;
        }
        public int Reward(Walk run){
            if(!run.Escaped)return 0;
            int total=1000+20+(run.Saved?10:0)+run.Notes.Count*5;
            return team?total:(total*3+1)/2;
        }
        public static Record Read(string json){
            try{
                var c=JsonUtility.FromJson<Record>(json);
                return c!=null && c.a?.Length==9 && c.s?.Length==12 && c.trained?.Length==12 && c.items?.Length==8 &&
                    c.talent>=0 && c.talent<5 && !string.IsNullOrWhiteSpace(c.alias) ? c:null;
            }catch(ArgumentException){return null;}
        }
    }
}
