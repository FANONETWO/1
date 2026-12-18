using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Corridor {
 public static class RemakeVerification {
    static void Need(bool ok,string id){if(!ok)throw new Exception("REMAKE FAIL: "+id);}
    static int rolls;
    static int D10(){int k=rolls++%6;return k<4?8:1;}
    static void Combat(Walk w){
        for(int i=0;i<12&&w.Run.Fight!=null&&!w.Run.Failed;i++){
            if(w.Run.Fight.AP>=3)w.Run.Command(0);else w.Run.Command(2);
        }
        Need(!w.Run.Failed&&w.Run.Fight==null,"resolve actual encounter");
    }
    static void Reach(Walk w,Cell c){
        for(int i=0;i<120;i++){
            if(w.Run.Fight!=null){Combat(w);continue;}
            if(w.Position.Equals(c))return;
            var room=w.Here;
            Need(w.GoTo(c)||w.Run.Fight!=null,"path exists "+room.id);
            if(room!=w.Here)return;
        }
        throw new Exception("route timeout in "+w.Here.id);
    }
    static void Door(Walk w,string room){
        Reach(w,w.Here.exits.Single(d=>d.room==room).cell);
        Need(w.Here.id==room,"enter "+room);
    }
    static void Rules(){
        var o=new Cell(0,0);var e=new Cell(1,0);
        Need(RemakeSight.Sees(o,e,new Cell(2,2),3,c=>false),"45 degrees");
        Need(!RemakeSight.Sees(o,e,new Cell(-1,0),3,c=>false),"cannot see behind");
        Need(!RemakeSight.Sees(o,e,new Cell(3,0),3,c=>c.Equals(e)),"wall occludes");
        Need(!RemakeSight.Sees(o,e,new Cell(1,1),3,c=>c.Equals(e)||c.Equals(new Cell(0,1))),"closed corner");
        Need(RemakeSight.Next(o,new Cell(2,0),c=>c.x>=0&&c.x<3&&c.y>=0&&c.y<3&&!c.Equals(e)).Equals(new Cell(0,1)),"BFS");
        int n=0;
        var f=new RemakeFight(false,8,()=>n++%6<4?8:1);
        Need(f.AP==6&&f.Preview==f.Preview,"pure preview");
        Need(f.Attack()&&f.AP==3&&f.EnemyHp==2,"first attack");
        Need(f.Attack()&&f.Won&&!f.Attack(),"win terminal");
        var g=new RemakeFight(false,7,()=>1);
        Need(g.Guard()&&g.AP==4&&!g.Guard(),"guard cannot stack");
        Need(g.Attack()&&g.AP==1&&!g.Attack()&&g.End()&&g.AP==6,"AP and next turn");
        int loss=0; var l=new RemakeFight(true,2,()=>loss++<3?8:1);
        Need(l.Lost&&!l.Won&&!l.End(),"ambush loss");
        Debug.Log("DOT RULES PASS sight / wall / cone / BFS / D10 / AP / CTB / win / loss");
    }
    public static void Run(){
        Verify.Run(); Rules();
        var data=JsonUtility.FromJson<Apartment>(Resources.Load<TextAsset>("Apartment").text);
        var w=new Walk(data);w.Run=new RemakeRun(w,70,D10);
        w.Move(new Cell(-1,0));Need(w.Run.Turns==0,"wall does not advance");
        Door(w,"corridor_n");
        var first=w.Run.Here[0];var before=first.Cell;
        w.Run.Tick();Need(w.Run.Turns>0&&!first.Cell.Equals(before),"one patrol tick");
        var room=w.Here;
        Need(!w.Run.BeforeMove(first.Cell)&&w.Run.Fight!=null&&w.Here==room,"same room encounter");
        int hp=w.Run.Health;
        Need(w.Run.Command(3)&&w.Here.id=="stair_hall"&&!first.Down&&w.Run.Health==hp,"flee without victory");
        Door(w,"corridor_n");Need(!w.Run.BeforeMove(first.Cell),"re-encounter");
        Combat(w);Need(first.Down&&w.Here==room,"defeat persists");
        Door(w,"duty_room");Reach(w,new Cell(1,2));w.Inspect();Need(w.Key,"key");
        Door(w,"corridor_n");Need(first.Down,"defeated after room revisit");
        Door(w,"lobby");Door(w,"exit_hall");Reach(w,new Cell(4,3));
        Need(w.Escaped&&w.Key,"key opens fire exit");
        Debug.Log("DOT LOOP PASS patrol / fight / flee / revisit / key / escape");
    }
    public static void Build(){
        Run();
        Verify.WindowsProbe();
        Debug.Log("DOT WINDOWS BUILD PASS");
    }
 }
}