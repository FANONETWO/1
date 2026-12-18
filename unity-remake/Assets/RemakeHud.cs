namespace Corridor {
 public partial class Probe {
    void DrawEncounter(){
        var run=walk.Run; var f=run.Fight;
        Plate("Inset",32,555,826,140);
        Text(run.Failed?"这次没能撤离":f.Preview,51,562,755,34,21,gold);
        Text("你的生命 "+run.Health+"    "+run.OpponentName+" 生命 "+f.EnemyHp+"    行动点 "+f.AP+" / 6",51,603,755,35,19,cream);
        PortraitMount("遭遇记录","CTB",true); Plate("Leaf",950,374,315,220);
        Text("同房间战斗 / D10",965,367,260,43,23,rust,true);
        NoteBody(f.Text);
        if(run.Failed){if(Button("重试  R",52,647,195,38))ResetProbe();return;}
        if(Button("攻击  F / 3 AP",52,647,181,38,false,f.AP>=3,16))run.Command(0);
        else if(Button("防御  G / 2 AP",240,647,180,38,false,f.AP>=2,16))run.Command(1);
        else if(Button("结束  空格",427,647,172,38,false,true,16))run.Command(2);
        else if(Button("撤回  R",606,647,185,38,false,run.CanFlee,16))run.Command(3);
    }
 }
}