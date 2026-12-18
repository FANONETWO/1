using System;
using System.Collections.Generic;
namespace Corridor {
 public static class RemakeSight {
  public static Cell Face(Cell from,Cell to,Cell fallback){
   long x=(long)to.x-from.x,y=(long)to.y-from.y;
   if(x==0&&y==0)return fallback;
   if(Math.Abs(x)==Math.Abs(y)&&fallback.x==0&&fallback.y==Math.Sign(y))return fallback;
   return Math.Abs(x)>=Math.Abs(y)?new Cell(Math.Sign(x),0):new Cell(0,Math.Sign(y));
  }
  public static bool Sees(Cell from,Cell facing,Cell target,int range,Func<Cell,bool> opaque){
   long dx=(long)target.x-from.x,dy=(long)target.y-from.y,nx=Math.Abs(dx),ny=Math.Abs(dy);
   if(range<0||nx>range||ny>range||nx*nx+ny*ny>(long)range*range)return false;
   if(nx+ny==0)return true;
   long dot=dx*facing.x+dy*facing.y,cross=dx*facing.y-dy*facing.x;
   if(dot<=0||Math.Abs(cross)>dot)return false;
   int x=from.x,y=from.y,sx=Math.Sign(dx),sy=Math.Sign(dy);long ix=0,iy=0;
   while(ix<nx||iy<ny){
    long a=(2*ix+1)*ny,b=(2*iy+1)*nx;
    if(a==b){if(opaque(new Cell(x+sx,y))&&opaque(new Cell(x,y+sy)))return false;x+=sx;y+=sy;ix++;iy++;}
    else if(a<b){x+=sx;ix++;}else{y+=sy;iy++;}
    if(opaque(new Cell(x,y)))return false;
   }
   return true;
  }
  public static Cell Next(Cell start,Cell goal,Func<Cell,bool> canStep,int maxVisited=400){
   if(start.Equals(goal)||maxVisited<2)return start;
   var first=new Dictionary<Cell,Cell>{{start,start}};var queue=new Queue<Cell>();queue.Enqueue(start);
   while(queue.Count>0&&first.Count<maxVisited){
    var cur=queue.Dequeue();
    foreach(var dir in Cell.Directions){var n=cur+dir;if(first.ContainsKey(n)||!canStep(n))continue;
     var step=cur.Equals(start)?n:first[cur];if(n.Equals(goal))return step;
     first.Add(n,step);queue.Enqueue(n);if(first.Count>=maxVisited)break;}
   }
   return start;
  }
 }
}