using System;
using System.Collections.Generic;
using System.Linq;
namespace Corridor
{
    public sealed class RemakeRun
    {
        public sealed class Threat
        {
            public Marker Marker; public Cell Cell, Facing, LastSeen;
            public bool Down; public int Patrol, Alert, Lost, Hp=5;
        }
        readonly Walk walk; readonly Func<int> die;
        readonly Dictionary<Room,Threat[]> rooms=new Dictionary<Room,Threat[]>();
        Room previous; Threat opponent;
        public int Health {get;private set;}
        public int Turns {get;private set;}
        public RemakeFight Fight {get;private set;}
        public bool Locked => Fight!=null || Health<=0;
        public bool Failed => Health<=0;
        public bool CanFlee => previous!=null && Fight!=null && !Failed;
        public bool Alerted => Here.Any(t=>!t.Down&&t.Alert>0);
        public Threat[] Here => rooms[walk.Here];
        public string OpponentName => opponent==null?"":walk.Data.enemies.FirstOrDefault(x=>x.id==opponent.Marker.id)?.name??opponent.Marker.id;
        public RemakeRun(Walk walk,int health,Func<int> die)
        {
            this.walk=walk;this.die=die;Health=Math.Max(1,health);
            foreach(var r in walk.Data.rooms)rooms.Add(r,r.enemies.Select(m=>new Threat{
                Marker=m,Cell=m.pos,Facing=m.facing.Equals(new Cell(0,0))?new Cell(0,1):m.facing
            }).ToArray());
        }
        static int Distance(Cell a,Cell b)=>Math.Abs(a.x-b.x)+Math.Abs(a.y-b.y);
        static int Range(Threat t)=>t.Marker.id=="hound"||t.Marker.id=="screamer"?4:3;
        static bool Opaque(Room r,Cell p)=>r.Tile(p)=='#'||r.Tile(p)=='D';
        public bool InSight(Threat t,Cell p)=>!t.Down&&RemakeSight.Sees(t.Cell,t.Facing,p,Range(t),v=>Opaque(walk.Here,v));
        public bool BeforeMove(Cell dest)
        {
            if(Locked)return false;
            var t=Here.FirstOrDefault(x=>!x.Down&&x.Cell.Equals(dest));
            if(t==null)return true;
            Turns++;
            Start(t,t.Alert>0||InSight(t,walk.Position));
            return false;
        }
        void Start(Threat t,bool ambush)
        {
            opponent=t;Fight=new RemakeFight(ambush,Health,die,t.Hp);Health=Fight.PlayerHp;
            walk.Message="接敌："+OpponentName+"。战斗仍在这个房间。";
        }
        public void AfterMove(Room from)
        {
            if(ReferenceEquals(from,walk.Here)){Tick();return;}
            foreach(var t in rooms[from]){t.Alert=0;t.Lost=0;}
            previous=from;Turns++;
        }
        public void Tick()
        {
            if(Locked||walk.Escaped)return;
            Turns++;
            var room=walk.Here;var p=walk.Position;
            foreach(var t in Here)
            {
                if(t.Down)continue;
                bool sees=InSight(t,p);
                if(sees){t.LastSeen=p;t.Lost=0;}
                if(t.Alert==0&&sees)
                {
                    t.Alert=1;
                    walk.Message="你被发现了！对方迟疑了一步。现在可以绕开或退回。";
                    continue;
                }
                if(t.Alert>0){
                    if(!sees&&++t.Lost>2){t.Alert=0;t.Lost=0;walk.Message="脚步声慢了下来。它丢了你的踪迹。";continue;}
                    if(Distance(t.Cell,p)<=1){Start(t,true);return;}
                    Step(t,t.LastSeen,room);
                    if(Distance(t.Cell,p)<=1){Start(t,true);return;}
                    continue;
                }
                var path=t.Marker.patrol;
                if(path==null||path.Length==0)continue;
                if(t.Cell.Equals(path[t.Patrol]))t.Patrol=(t.Patrol+1)%path.Length;
                Step(t,path[t.Patrol],room);
                if(InSight(t,p)){t.Alert=1;t.LastSeen=p;t.Lost=0;walk.Message="你被发现了！对方迟疑了一步。现在可以绕开或退回。";}
            }
        }
        void Step(Threat t,Cell goal,Room r){
            var n=RemakeSight.Next(t.Cell,goal,p=>!Opaque(r,p)&&r.Tile(p)!='E'&&!p.Equals(walk.Position)
                &&!Here.Any(q=>q!=t&&!q.Down&&q.Cell.Equals(p)));
            t.Facing=RemakeSight.Face(t.Cell,n,t.Facing);
            t.Cell=n;
        }
        public bool Command(int cmd){
            if(Fight==null||Failed)return false;
            if(cmd==3){
                if(!CanFlee)return false;
                var from=walk.Here;var target=previous;
                opponent.Hp=Fight.EnemyHp;
                foreach(var t in Here){t.Alert=0;t.Lost=0;}
                Fight=null;opponent=null;previous=from;
                walk.Relocate(target,target.Arrival(from.id));
                Turns++;
                walk.Message="你撤回了上一间。伤势、钥匙和物证都保留。";
                return true;
            }
            bool ok=cmd==0?Fight.Attack():cmd==1?Fight.Guard():cmd==2&&Fight.End();
            if(!ok)return false;
            Health=Fight.PlayerHp;
            if(Fight.Won){
                opponent.Hp=0;opponent.Down=true;opponent.Alert=0;
                walk.Message=Fight.Text+"\n回到探索。倒下的敌人留在原地。";
                Fight=null;opponent=null;
            }
            return true;
        }
    }
}