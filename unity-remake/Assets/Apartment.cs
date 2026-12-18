using System;
using System.Linq;
using System.Collections.Generic;

namespace Corridor
{
    [Serializable] public struct Cell
    {
        public int x,y;
        public Cell(int x,int y) { this.x=x; this.y=y; }
        public static Cell operator +(Cell a,Cell b) => new Cell(a.x+b.x,a.y+b.y);
        public static readonly Cell[] Directions = {new Cell(0,1), new Cell(0,-1), new Cell(1,0), new Cell(-1,0)};
    }
    [Serializable] public class Door { public string direction,room; public Cell cell; }
    [Serializable] public class Marker { public string id,label; public Cell pos,facing; public Cell[] patrol; }
    [Serializable] public class Enemy
    {
        public string id,name,desc;
        public int dp_attack,damage_bonus,defense,hp,init,move,reward;
        public bool melee,boss;
        public string[] tags;
    }
    [Serializable] public class Quest { public string id,name,desc,hint_active,kind; public int reward_points; }
    [Serializable] public class Clue { public string id,text; }
    [Serializable] public class Room
    {
        public string id,name,intro;
        public string[] tiles;
        public Door[] exits;
        public Marker[] enemies,npcs,spots;
        public char Tile(Cell p) => p.y<0 || p.y>=tiles.Length || p.x<0 || p.x>=tiles[p.y].Length
            ? '#' : tiles[p.y][p.x];
        public Cell Arrival(string from)
        {
            var gate = exits.Single(e => e.room == from).cell;
            return Cell.Directions.Select(d => gate+d).First(p => Tile(p)!='#' && Tile(p)!='D');
        }
    }
    [Serializable] public class Apartment
    {
        public Room[] rooms;
        public Enemy[] enemies;
        public Quest[] quests;
        public Clue[] clues;
        public Room Find(string id) => rooms.Single(r=>r.id==id);
    }
    public class Walk
    {
        public readonly Apartment Data;
        public Room Here { get; private set; }
        public Cell Position { get; private set; }
        public bool Key, Saved, Escaped, FoundPipe;
        public readonly HashSet<string> Kits=new HashSet<string>();
        public HashSet<string> Notes = new HashSet<string>();
        public string Message; public RemakeRun Run; internal void Relocate(Room room,Cell pos){Here=room;Position=pos;}
        public Walk(Apartment data)
        {
            Data=data;
            Here=data.Find("stair_hall");
            int y=Array.FindIndex(Here.tiles,row=>row.Contains("S"));
            Position=new Cell(Here.tiles[y].IndexOf('S'),y);
            Message=Here.intro;
        }
        public void Move(Cell delta)
        {
            if (Escaped || (Run!=null&&Run.Locked) || Math.Abs(delta.x)+Math.Abs(delta.y)!=1) return;
            var p=Position+delta;
            if (Here.Tile(p)=='#' || (Run!=null&&!Run.BeforeMove(p))) return; var from=Here;
            Position=p;
            var door=Here.exits.FirstOrDefault(e=>e.cell.Equals(p));
            if (door!=null)
            {
                var next=Data.Find(door.room);
                Position=next.Arrival(Here.id);
                Here=next;
                Message=Here.intro;
            }
            if (Here.Tile(Position)=='E')
            {
                Escaped=Key;
                Message=Key ? "撤离成功。按 R 重新验证。" : "消防门紧锁。先去值班室药柜取钥匙。";
            }
            if(!Escaped)Run?.AfterMove(from);
        }
        public bool GoTo(Cell target)
        {
            if(Escaped || (Run!=null&&Run.Locked) || Here.Tile(target)=='#')return false;
            var prev=new Dictionary<Cell,Cell>();
            var queue=new Queue<Cell>();
            prev[Position]=Position;
            queue.Enqueue(Position);
            while(queue.Count>0 && !prev.ContainsKey(target))
            {
                var current=queue.Dequeue();
                foreach(var delta in Cell.Directions)
                {
                    var next=current+delta;
                    char terrain=Here.Tile(next);
                    if(prev.ContainsKey(next) || terrain=='#' || ((terrain=='D'||terrain=='E') && !next.Equals(target)))continue;
                    prev[next]=current;
                    queue.Enqueue(next);
                }
            }
            if(!prev.ContainsKey(target))return false;
            var steps=new Stack<Cell>();
            for(Cell n=target;!n.Equals(Position);n=prev[n])
                steps.Push(new Cell(n.x-prev[n].x,n.y-prev[n].y));
            var start=Here;
            while(steps.Count>0 && Here==start && !Escaped){ Move(steps.Pop()); if(Run!=null&&(Run.Locked||Run.Alerted))break; }
            if(Here==start && Position.Equals(target) && Here.spots.Concat(Here.npcs).Any(m=>m.pos.Equals(Position))) Inspect();
            return true;
        }
        public void Inspect()
        {
            if (Escaped || (Run!=null&&Run.Locked)) return;
            var m=Here.spots.Concat(Here.npcs).FirstOrDefault(s=>s.pos.Equals(Position));
            if (m==null) { Message=Here.intro; return; }
            string clue;
            switch (m.id)
            {
                case "stairs": Message="卷帘门底下露出一截新焊缝。你把耳朵贴在门上。楼上有东西拖着脚，从左到右，又走了回来。";return;
                case "agui": Message="阿贵把手指压在嘴唇上。\n「轻点。你听见灯响了吗？它们也听得见。药柜在门边，钥匙压在最下面。」";return;
                case "storage_locker":
                    Message=FoundPipe?"柜子已经空了，只剩一圈锈迹。":"柜门没锁。你从旧报纸后面抽出一根钢管，收进背包。";
                    FoundPipe=true;return;
                case "medkit_box":
                    Message=Kits.Add(Here.id)?"玻璃碎了一地。里面还有一个没拆封的急救包。已收好，随身共 "+Kits.Count+" 个。":"急救箱已经空了。";
                    return;
                case "duty_locker": Key=true; clue="duty_roster"; break;
                case "chen":
                    if (!Key) { Message="陈叔需要值班室的降压药。"; return; }
                    Saved=true; clue="boss_weakness"; break;
                case "duty_desk": clue="duty_note"; break;
                case "bed_mattress": clue="twenty_shoes"; break;
                case "seal_912": case "blood_words": clue=m.id; break;
                default: Message=m.label; return;
            }
            Notes.Add(clue);
            Message=Data.clues.Single(c=>c.id==clue).text;
        }
    }
}
