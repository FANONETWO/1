using System;
namespace Corridor {
 public sealed class RemakeFight {
  readonly Func<int> die; int pTime, eTime; bool guarding;
  public int PlayerHp { get; private set; }
  public int EnemyHp { get; private set; }
  public int AP { get; private set; }
  public bool Won => EnemyHp==0 && PlayerHp>0;
  public bool Lost => PlayerHp==0;
  public bool PlayerTurn => !Won&&!Lost;
  public string Text { get; private set; }
  public string Preview { get {
   if(!PlayerTurn)return Won?"战斗结束：胜利":"战斗结束：倒下";
   int p=pTime+10,e=eTime;string s="当前：你";
   for(int i=0;i<3;i++){if(p<=e){s+=" → 你";p+=10;}else{s+=" → 敌";e+=12;}}return s;
  } }
  public RemakeFight(bool ambush,int playerHp,Func<int> d10,int enemyHp=5){
   die=d10??throw new ArgumentNullException(nameof(d10));PlayerHp=Math.Max(0,playerHp);EnemyHp=Math.Max(1,enemyHp);
   AP=PlayerHp>0?6:0;pTime=0;eTime=ambush?-1:5;
   Text=Lost?"你已倒下。":ambush?"敌人抢先出手！":"你抢先贴身。";
   if(ambush&&!Lost){EnemyAct();eTime+=12;}
  }
  int Roll(int dice){int hits=0;for(int i=0;i<dice;i++)for(int j=0;j<12;j++){
   int f=die();if(f<1||f>10)throw new InvalidOperationException("D10 应返回 1 至 10");if(f>=8)hits++;if(f!=10)break;}return hits;}
  void Add(string s){Text+="\n"+s;}
  public bool Attack(){
   if(!PlayerTurn||AP<3)return false;AP-=3;int a=Roll(4),b=Roll(2);string r="进攻 "+a+" : "+b+" 闪避。";
   if(a>b){int n=Math.Min(EnemyHp,Math.Min(3,1+a-b));EnemyHp-=n;Text=r+"敌人失去 "+n+" 点生命。";}
   else Text=r+"敌人闪开。";if(Won){AP=0;Add("敌人倒下了。");}return true;
  }
  public bool Guard(){if(!PlayerTurn||AP<2||guarding)return false;AP-=2;guarding=true;Text="架起防御：下次受击多掷两颗闪避骰，命中时少受 1 点伤害。";return true;}
  void EnemyAct(){bool g=guarding;guarding=false;int a=Roll(3),b=Roll(g?5:3);string r="敌袭 "+a+" : "+b+" 闪避。";
   if(a>b){int n=Math.Min(PlayerHp,Math.Max(0,Math.Min(3,a-b)-(g?1:0)));PlayerHp-=n;Add(r+(n==0?"你完全格挡。":"你失去 "+n+" 点生命。"));}
   else Add(r+"你避开了。");if(Lost){AP=0;Add("你倒下了。");}
  }
  public bool End(){if(!PlayerTurn)return false;Text="你结束了回合。";pTime+=10;
   while(eTime<pTime&&!Lost){EnemyAct();eTime+=12;}if(!Lost){AP=6;Add("轮到你：6 AP。");}
   eTime-=pTime;pTime=0;return true;
  }
 }
}