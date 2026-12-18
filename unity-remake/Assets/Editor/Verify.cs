using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Corridor;

public static class Verify
{
    static void Require(bool ok,string context)
    {
        if(!ok) throw new Exception(context);
    }
    [MenuItem("Corridor/Verify")]
    public static void Run()
    {
        foreach(string asset in new[]{"Aperture","Clip","Tack","Stamp","Stub","Console","Transit","Pilot","Inverse","Emblem","Slate","Badge0","Badge1","Badge2","Badge3","Badge4","Binding","Inset","Active","Strip","Tag","Over","Dormant","Tile","Muted","Stroke"})
            Require(Resources.Load<Texture2D>("Terminal/"+asset)!=null,"Terminal/"+asset);
        Require(Resources.Load<Texture2D>("Terminal/Spread")==null && Resources.Load<Texture2D>("Night/Pilot")==null,"theme separation");
        Debug.Log("THEME PASS terminal / apartment");
        var data=JsonUtility.FromJson<Apartment>(Resources.Load<TextAsset>("Apartment").text);
        var walk=new Walk(data);
        var seen=new HashSet<string>();
        var todo=new Queue<Room>();
        todo.Enqueue(walk.Here);
        while(todo.Count>0)
        {
            var r=todo.Dequeue();
            if(!seen.Add(r.id)) continue;
            foreach(var m in r.enemies) Require(data.enemies.Any(e=>e.id==m.id),m.id);
            foreach(var d in r.exits)
            {
                Require(r.Tile(d.cell)=='D',r.id);
                var next=data.Find(d.room);
                next.Arrival(r.id);
                todo.Enqueue(next);
            }
        }
        Require(seen.Count==data.rooms.Length && seen.Count==11,"room graph");
        var stream=new Queue<int>(new[]{10,10,8});
        Require(Check.Roll(stream.Dequeue,1,0).Total==3,"exploding dice");
        Require(Check.Roll(()=>1,6,5).BonusVoid,"zero gate");
        Require(Check.Roll(stream.Dequeue,4,0,Category.Mental).AutomaticFailure,"mental");
        Require(Check.Roll(()=>8,3,0,Category.Social).Total==1,"social");
        var a=new Actor("A",5,1,1);
        var t=new Timeline(a,new Actor("B",8,3,1),new Actor("dead",99,99,0));
        var forecast=t.Preview(24).ToArray();
        Require(a.Turns==0 && forecast.Length==24,"preview");
        foreach(var n in forecast) Require(n!="dead" && n==t.Advance().Name,"CTB");
        var mouse=new Walk(data);
        Require(!mouse.GoTo(new Cell(0,0)) && mouse.GoTo(new Cell(5,6)) && mouse.Here.id=="corridor_n","click entry");
        Require(mouse.GoTo(new Cell(18,1)) && mouse.GoTo(new Cell(1,2)) && mouse.Key,"click key");
        foreach(var r in data.rooms)Require(Resources.Load<Texture2D>("Night/Room_"+r.id)!=null,r.id+" artwork");
        var c=new Record();
        Require(c.AttrLeft==30 && c.SkillLeft==20 && c.Problem()!="","creation");
        Require(c.Adjust(true,0,1) && c.AttrLeft==28 && c.Adjust(true,0,-1) && c.AttrLeft==30,"refund");
        c.Recommend();
        Require(c.Problem()=="" && c.AttrLeft==0 && c.SkillLeft==0 && c.Hp==28 && c.Skill(3)==4,"recommended");
        Require(!c.Adjust(true,1,1) && !c.Adjust(false,1,1),"overspend");
        Route(walk);
        Require(c.Reward(walk)==1560,"solo");
        c.team=true;c.points=c.Reward(walk);
        Require(c.points==1040 && c.Buy(1,0) && c.Skill(0)==2 && c.points==980,"exchange");
        Require(Record.Read(JsonUtility.ToJson(c)).Skill(0)==2,"save");
        Debug.Log("RECORD PASS creation / refund / talent / reward / exchange / save");
        Debug.Log("CORRIDOR PASS rooms="+seen.Count+" doors="+data.rooms.Sum(r=>r.exits.Length)+" D10 CTB");
    }
    static void Reach(Walk w, Cell target)
    {
        var q=new Queue<Cell>();
        var paths=new Dictionary<Cell,List<Cell>>();
        q.Enqueue(w.Position);
        paths[w.Position]=new List<Cell>();
        while(q.Count>0)
        {
            var p=q.Dequeue();
            if(p.Equals(target))
            {
                foreach(var step in paths[p]) w.Move(step);
                return;
            }
            foreach(var delta in Cell.Directions)
            {
                var n=p+delta;
                var tile=w.Here.Tile(n);
                if(paths.ContainsKey(n) || tile=='#' || (tile=='D' && !n.Equals(target))) continue;
                paths[n]=new List<Cell>(paths[p]){delta};
                q.Enqueue(n);
            }
        }
        throw new Exception("Unreachable in "+w.Here.id);
    }
    static void Visit(Walk w,params string[] route)
    {
        foreach(var id in route)
        {
            Reach(w,w.Here.exits.Single(d=>d.room==id).cell);
            Require(w.Here.id==id,id);
        }
    }
    static void Route(Walk w)
    {
        Visit(w,"corridor_n","lobby","exit_hall");
        Reach(w,new Cell(4,3));
        Require(!w.Escaped,"locked door");
        Visit(w,"lobby","corridor_n","duty_room");
        Reach(w,new Cell(1,2));
        w.Inspect();
        w.Inspect();
        Require(w.Key && w.Notes.Count==1,"key");
        Visit(w,"corridor_n","room_402");
        Reach(w,new Cell(4,3));
        w.Inspect();
        Require(w.Saved && w.Notes.Count==2,"Chen");
        Visit(w,"corridor_n","lobby","exit_hall");
        Reach(w,new Cell(4,3));
        Require(w.Escaped,"exit");
        Debug.Log("ROUTE PASS locked / key / repeat / Chen / exit");
    }
    public static void WindowsProbe()
    {
        Setup();
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        var build=BuildPipeline.BuildPlayer(new[]{"Assets/Apartment.unity"},"../Windows/LoopProbe.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        Require(build.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded,"Windows build");
    }
    public static void Setup()
    {
        Run();
        const string path="Assets/Apartment.unity";
        if(!System.IO.File.Exists(path))
        {
            var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var go=new GameObject("Apartment probe");
            go.AddComponent<Camera>().clearFlags=CameraClearFlags.SolidColor;
            go.AddComponent<Probe>();
            EditorSceneManager.SaveScene(s,path);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
            PlayerSettings.productName="LoopUnity";
            PlayerSettings.companyName="Corridor";
        }
    }
}


