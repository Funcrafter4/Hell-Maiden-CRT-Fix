using System;
public sealed class BorderTracker {
 public const int W=160,H=90;
 public int X,Y;
 int nextX,nextY,count;
 // Require paired edges with a sharp transition to picture on both sides.
 static int Edge(byte[] a,int start,int step,int n) {
  int k=0;
  while(k<n/4 && a[start+k*step]<=12) k++;
  if(k<3 || k>=n/4) return 0;
  int lit=0;
  for(int i=0;i<4;i++) if(a[start+(k+i)*step]>27) lit++;
  return lit>=2?k:0;
 }
 public void Sample(byte[] pixels) {
  int x1=0,x2=0,y1=0,y2=0,bright=0;
  for(int j=0;j<H;j++) for(int i=0;i<W;i++) {
   if(pixels[j*W+i]<32) continue;
   bright++;
  }
  if(bright<W*H/12){count=0;return;}
  for(int j=0;j<H;j++){
   if(pixels[j*W]>22 || pixels[j*W+W-1]>22) continue;
   int l=Edge(pixels,j*W,1,W),r=Edge(pixels,j*W+W-1,-1,W);
   if(l>0 && r>0 && Math.Abs(l-r)<=2){x1+=Math.Min(l,r);x2++;}
  }
  for(int i=0;i<W;i++){
   int t=Edge(pixels,i,W,H),b=Edge(pixels,(H-1)*W+i,-W,H);
   if(t>0 && b>0 && Math.Abs(t-b)<=2){y1+=Math.Min(t,b);y2++;}
  }
  int x=x2>=H/3?x1/x2:0,y=y2>=W/3?y1/y2:0;
  // Reject a proposed crop if it cuts into illuminated content.
  int badX=0,badY=0;
  for(int j=0;j<H;j++) for(int i=0;i<W;i++){
   if(pixels[j*W+i]<=22) continue;
   if(i<x-1 || i>=W-x+1) badX++;
   if(j<y-1 || j>=H-y+1) badY++;
  }
  if(badX>H/4)x=0;
  if(badY>W/4)y=0;
  if(Math.Abs(x-nextX)>1 || Math.Abs(y-nextY)>1){nextX=x;nextY=y;count=0;}
  if(++count>=2){X=nextX;Y=nextY;}
 }
}
