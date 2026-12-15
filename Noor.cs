using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;

class Noor : Form {
 [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr child,IntPtr parent);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out RECT r);
 [DllImport("user32.dll")] static extern bool IsWindow(IntPtr hwnd);
 struct RECT {public int x,y,w,h;}
 static Stopwatch clock=new Stopwatch();
 static Point start;
 static List<Noor> views=new List<Noor>();
 static Random rng=new Random();
 int W,H,C,L; Bitmap sky,frame; IntPtr parent; Timer timer=new Timer();
 Bitmap[] ink=new Bitmap[2];
 string[] names="Beams|Binary Path|Black Hole|Bouncy Balls|Bubbles|Burn|Color Shift|Crumble|Decrypt|Error Correct|Expand|Fireworks|Highlight|Laser Etch|Matrix|Middle Out|Orbiting Volley|Overflow|Pour|Print|Rain|Random Sequence|Rings|Scattered|Slice|Slide|Smoke|Spotlights|Spray|Swarm|Sweep|Synth Grid|Thunderstorm|Unstable|VHS Tape|Waves|Wipe".Split('|');
 int[] order=new int[37];int index=0,artIndex=0;
 double epoch; const double PI=Math.PI;
 string[] fonts={"Arabic Typesetting","DecoType Thuluth","Diwani Letter","Traditional Arabic","Aldhabi","DecoType Naskh","Sakkal Majalla"};
 int fontIndex,roundSlot;int[] deck;
 string[] blessings;
 static string[] Available(string[] candidates){
 var found=new List<string>();
 foreach(string name in candidates){
 try{using(var family=new FontFamily(name))if(family.IsStyleAvailable(FontStyle.Regular))found.Add(name);}
 catch(ArgumentException){}
 }
 if(found.Count==0)found.Add("Segoe UI");
 return found.ToArray();
 }
 void ChooseFont(){
 if(roundSlot>=deck.Length){for(int i=0;i<deck.Length;i++){int j=rng.Next(i+1);deck[i]=deck[j];deck[j]=i;}
 if(deck.Length>1 && deck[0]==fontIndex){int q=deck[0];deck[0]=deck[1];deck[1]=q;}roundSlot=0;}
 fontIndex=deck[roundSlot++];MakeInk(artIndex);
 }
 void Shuffle(){int prior=order[36];for(int i=0;i<37;i++){int j=rng.Next(i+1);order[i]=order[j];order[j]=i;}if(order[0]==prior){order[0]=order[1];order[1]=prior;}}
 static double Sat(double x){return Math.Max(0,Math.Min(1,x));}
 static double Ease(double x){x=Sat(x);return x*x*(3-2*x);}
 static Color Mix(Color a,Color b,double f){return Color.FromArgb((int)(a.R+(b.R-a.R)*f),(int)(a.G+(b.G-a.G)*f),(int)(a.B+(b.B-a.B)*f));}
 static void Rosette(Graphics g,Pen p,float x,float y,float radius,int count){
 PointF[] pts=new PointF[count*2+1];
 for(int k=0;k<=count*2;k++){
 double a=k*Math.PI/count,r=radius*(k%2==0?1:.58);
 pts[k]=new PointF(x+(float)(r*Math.Cos(a)),y+(float)(r*Math.Sin(a)));
 }
 g.DrawLines(p,pts);
 for(int k=0;k<count;k++)g.DrawLine(p,pts[k*2],pts[((k+count/2-1)%count)*2]);
 }
 string[] palettes={"Peacock Gold","Sapphire Pearl","Emerald Silk","Damask Rose","Amethyst","Moonstone","Amber Dusk","Midnight Ice"};
 string[] scenes={"Lanterns","Celestial Atlas","Arcades","Silk Dunes","Mosaic","Lotus Court"};
 int[,] hues={
 {0x020916,0x05343b,0xffd681,0xca862d,0x74ddcc},
 {0x030721,0x143768,0xe4f3ff,0x84acdb,0xffd899},
 {0x010f0d,0x0a4033,0xfae6aa,0xd1a152,0x73edd1},
 {0x150611,0x502038,0xffd6bd,0xe28b79,0xffbfcb},
 {0x0a061a,0x362058,0xecd4ff,0xc096e8,0xffd894},
 {0x06121a,0x1e394c,0xacf4ec,0x58bdbb,0xf7d4ac},
 {0x120909,0x462313,0xffdc96,0xf89f57,0xffbd8d},
 {0x030919,0x12224b,0xb9eaff,0x76abe0,0xb9afff}};
 int palette=-1,scene=-1;
 Queue<int> colors=new Queue<int>(),designs=new Queue<int>();
 Color metal,accent,shadow;
 int Pick(Queue<int> deck,int count,int prev){
 if(deck.Count==0){int[] a=new int[count];for(int i=0;i<count;i++){int j=rng.Next(i+1);a[i]=a[j];a[j]=i;}
 if(a[0]==prev){a[0]=a[1];a[1]=prev;}foreach(int x in a)deck.Enqueue(x);}
 return deck.Dequeue();}
 Color Hue(int i){return Color.FromArgb(hues[palette,i]|unchecked((int)0xff000000));}
 void Theme(int c,int d){
 palette=c;scene=d;metal=Hue(2);shadow=Hue(3);accent=Hue(4);
 sky=Sky();using(Graphics g=Graphics.FromImage(frame)){g.DrawImageUnscaled(sky,-L,0);}
 Array.Copy(live,back,live.Length);}
 void Change(){Theme(Pick(colors,palettes.Length,palette),Pick(designs,scenes.Length,scene));}
 void Pattern(Graphics g,float s){
 float wing=Math.Max(W*.18f,(W-1.4f*s)/2);
 using(Pen p=new Pen(Gold(.42),1.5f))
 using(Pen q=new Pen(Jade(.21),1.15f)){
 Random stars=new Random(141);
 if(scene==1){
 for(int i=0;i<610;i++){float x=stars.Next(W),y=stars.Next(H);p.Color=Gold(.12+stars.NextDouble()*.56);Star(g,p,x,y,i%23==0?7:1.35);}
 p.Color=Gold(.35);}
 for(int side=0;side<2;side++){
 g.ResetTransform();g.TranslateTransform(side*W,0);g.ScaleTransform(1-2*side,1);
 float x=wing*.56f,y=H*.5f;
 if(scene==1){
 for(int i=0;i<7;i++){float r=s*(.17f+i*.037f);Ring(g,q,x,y,r);double a=i*2.4;Rosette(g,p,x+r*(float)Cos(a),y+r*(float)Sin(a),s*.011f,8);}
 using(GraphicsPath path=new GraphicsPath()){
 float r=s*.096f;path.AddArc(x-r,y-r,2*r,2*r,54,252);
 path.AddBezier(x+r*.588f,y-r*.809f,x-r*.75f,y-r*.43f,x-r*.75f,y+r*.43f,x+r*.588f,y+r*.809f);
 path.CloseFigure();using(SolidBrush tint=new SolidBrush(Gold(.58)))g.FillPath(tint,path);}
 Star(g,p,x+s*.041,y,s*.017);}
 if(scene==2){
 for(int j=0;j<3;j++){
 float X=wing*(.21f+.31f*j),Y=H*(j==1?.092f:.21f);
 for(int i=0;i<5;i++){
 float r=wing*(.146f-i*.009f),top=Y+i*.012f*s;
 using(GraphicsPath arch=new GraphicsPath()){
 arch.AddLine(X-r,H*.964f,X-r,top+s*.23f);
 arch.AddBezier(X-r,top+s*.23f,X-r,top+s*.11f,X-r*.45f,top+s*.084f,X,top);
 arch.AddBezier(X,top,X+r*.45f,top+s*.084f,X+r,top+s*.11f,X+r,top+s*.23f);
 arch.AddLine(X+r,top+s*.23f,X+r,H*.964f);g.DrawPath(i==0?p:q,arch);}}
 for(int k=0;k<3;k++)Rosette(g,k==0?p:q,X,Y+.235f*s,wing*(.086f-.021f*k),10);
 g.DrawLine(p,X,Y+.33f*s,X,H*.83f);Rosette(g,p,X,H*.84f,.013f*s,8);}}
 if(scene==3){
 for(int i=0;i<45;i++){
 float a=i/44f;p.Color=Gold(.075+.33*(1-a));
 g.DrawBezier(i%3==0?p:q,0,H*(.29f+a*.63f),wing*.52f,H*(1.18f-a*.69f),wing*1.07f,H*(.43f+a*.67f),W*.5f,H*.92f);}
 p.Color=Gold(.5);Rosette(g,p,x,H*.25f,s*.064f,12);Ring(g,p,x,H*.25f,s*.082f);
 for(int j=1;j<5;j++)Ring(g,q,x,H*.25f,s*(.082+j*.013));}
 if(scene==4){
 float r=s*.091f;
 for(int j=-1;j<10;j++)for(int i=0;i*r*1.414<wing*1.2;i++){
 float X=i*r*1.414f,Y=j*r*1.414f;
 q.Color=Jade(.31*Sat(1-X/(wing*1.2)));
 Rosette(g,q,X,Y,r,8);if((i+j)%2==0)Rosette(g,q,X,Y,r*.62f,8);}
 Rosette(g,p,x,y,s*.212f,16);Ring(g,p,x,y,s*.214f);Rosette(g,p,x,y,s*.124f,12);}
 if(scene==5){
 for(int k=0;k<3;k++){
 g.ResetTransform();g.TranslateTransform(side*W,0);g.ScaleTransform(1-2*side,1);
 g.TranslateTransform(x,y);float r=s*(.39f-.10f*k);
 for(int j=0;j<24;j++){g.DrawBezier(j%3==0?p:q,0,0,-r*.32f,-r*.55f,r*.08f,-r*.7f,0,-r);
 g.DrawBezier(q,0,0,r*.32f,-r*.55f,-r*.08f,-r*.7f,0,-r);g.RotateTransform(15);}
 Ring(g,q,0,0,r);}
 Rosette(g,p,0,0,s*.1f,12);Ring(g,p,0,0,s*.11f);}
 }
 g.ResetTransform();}}
 unsafe Bitmap Sky(){
 Bitmap b=sky??new Bitmap(W,H,PixelFormat.Format32bppRgb);
 BitmapData d=b.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,b.PixelFormat);
 int[] lut=new int[1025];for(int i=0;i<=1024;i++)lut[i]=Mix(Hue(0),Hue(1),i/1024.0).ToArgb();
 double[] edge=new double[W];for(int i=0;i<W;i++){double a=i/(double)W-.5;edge[i]=3*a*a;}
 for(int y=0;y<H;y++){double v=y/(double)H-.5;double baseLight=1-3*v*v;
 int* line=(int*)((byte*)d.Scan0+y*d.Stride);
 for(int x=0;x<W;x++){
 double f=Math.Max(0,baseLight-edge[x]);
 line[x]=lut[(int)(1024*f*f)]+((x*73+y*53+x*y*7)&3)*65793;
 }}
 b.UnlockBits(d);
 using(Graphics g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 float s=Math.Min(W,H),r=s*.094f;
 if(H>W*1.12f){
 using(Pen p=new Pen(Gold(.39),1.3f))
 using(Pen q=new Pen(Jade(.24),1)){
 for(int k=0;k<2;k++){
 g.ResetTransform();g.TranslateTransform(W*.5f,k*H);g.ScaleTransform(1,1-2*k);
 float gap=(H-W*.86f)*.5f;
 float radius=Math.Min(gap*.31f,W*.15f);
 for(int j=-1;j<=1;j++){
 float x=j*W*.28f,y=gap*(j==0?.53f:.32f),z=j==0?radius:radius*.52f;
 g.DrawLine(p,x,s*.032f,x,y-z);
 Rosette(g,p,x,y,z,8+scene*2);Rosette(g,q,x,y,z*.68f,8);
 Ring(g,q,x,y,z*1.07);
 }
 }}g.ResetTransform();
 }else if(scene!=0)Pattern(g,s);else if(W>2.2*H)for(int side=0;side<2;side++){
 g.ResetTransform();g.TranslateTransform(side*W,0);g.ScaleTransform(1-2*side,1);
 float wing=(W-1.65f*H)/2;
 using(Pen p=new Pen(Color.FromArgb(46,accent),1.1f))
 using(Pen q=new Pen(Color.FromArgb(145,metal),1.4f)){
 for(int a=0;a<3;a++){
 float x=wing*(.34f+a*.29f),y=H*(a==1?.44f:.29f),z=H*(a==1?.081f:.045f);
 g.DrawLine(q,x,r*.34f,x,y-z);
 for(float k=r*.65f;k<y-z;k+=r*.36f)g.DrawEllipse(q,x-2,k,4,4);
 using(GraphicsPath circle=new GraphicsPath()){
 circle.AddEllipse(x-z*2,y-z*2,z*4,z*4);
 using(PathGradientBrush glow=new PathGradientBrush(circle)){glow.CenterColor=Color.FromArgb(160,shadow);glow.SurroundColors=new[]{Color.Transparent};g.FillPath(glow,circle);}}
 Rosette(g,q,x,y,z,12);Rosette(g,q,x,y,z*.78f,8);Rosette(g,q,x,y,z*.51f,8);
 g.DrawEllipse(q,x-z,y-z,z*2,z*2);
 g.FillEllipse(Brushes.Cornsilk,x-4,y-4,8,8);
 g.DrawLine(q,x,y+z,x,y+1.51f*z);Rosette(g,q,x,y+1.6f*z,z*.11f,8);
 }
 for(int j=0;j<4;j++){
 float z=wing*(.46f-j*.08f);
 Rosette(g,p,wing*.63f,H*.97f,z,16);
 }
 }
 }
 g.ResetTransform();
 g.TranslateTransform(W/2f,H/2f);
 using(Pen halo=new Pen(Color.FromArgb(44,accent),1)){
 float R=s*.422f;
 foreach(float f in new[]{.94f,1f,1.025f})g.DrawEllipse(halo,-R*f,-R*f,R*f*2,R*f*2);
 for(int i=0;i<120;i++){
 halo.Color=Color.FromArgb(i%5==0?100:48,metal);
 g.DrawLine(halo,R*.95f,0,R*(i%5==0?.996f:.968f),0);
 if(i%15==0)Rosette(g,halo,R*1.025f,0,R*.035f,8);
 g.RotateTransform(3);
 }
 halo.Color=Color.FromArgb(21,accent);
 Rosette(g,halo,0,0,R*.93f,24);
 }
 g.ResetTransform();
 using(Pen p=new Pen(Color.FromArgb(30,accent),.85f))
 using(Pen gold=new Pen(Color.FromArgb(116,metal),1f)){
 for(int a=0;a<2;a++)for(int c=0;c<2;c++){
 g.ResetTransform();g.TranslateTransform(a*W,c*H);g.ScaleTransform(1-a*2,1-c*2);
 for(int j=0;j<4;j++)for(int i=0;i<5-j;i++){
 p.Color=Color.FromArgb(43-(i+j)*9,accent);
 Rosette(g,p,i*r*1.414f,j*r*1.414f,r,8);
 }
 Rosette(g,gold,0,0,r*2,12);Rosette(g,gold,0,0,r*1.51f,12);
 g.DrawEllipse(gold,-r*1.74f,-r*1.74f,r*3.48f,r*3.48f);
 g.DrawLine(gold,r*.34f,r*.34f,W*.5f-r*.44f,r*.34f);
 g.DrawLine(gold,r*.34f,r*.34f,r*.34f,H*.5f-r*.44f);
 }
 g.ResetTransform();
 foreach(PointF q in new[]{new PointF(W/2f,r*.34f),new PointF(W/2f,H-r*.34f),new PointF(r*.34f,H/2f),new PointF(W-r*.34f,H/2f)}){
 Rosette(g,gold,q.X,q.Y,r*.2f,8);
 g.FillEllipse(Brushes.Wheat,q.X-2,q.Y-2,4,4);
 }
 }}
 return b;
 }
 int[] back,live;GCHandle pin;
 void Init(int w,int h){
 fonts=Available(fonts);
 blessings=Available(new[]{"Arabic Typesetting","Traditional Arabic","Aldhabi"});
 roundSlot=fonts.Length;deck=new int[roundSlot];
 W=w;H=h;C=Math.Min(W,(int)(H*1.84))&~3;C=Math.Max(4,C);L=(W-C)/2;
 Shuffle();
 back=new int[C*H];live=new int[C*H];pin=GCHandle.Alloc(live,GCHandleType.Pinned);
 frame=new Bitmap(C,H,4*C,PixelFormat.Format32bppPArgb,pin.AddrOfPinnedObject());
 Change();
 fontIndex=rng.Next(fonts.Length);MakeInk(0);MakeInk(1);
 }
 void MakeInk(int i){
 if(ink[i]!=null)ink[i].Dispose();last[i]=-1;
 float scale=Math.Min(H/1440f,W/(H>W*1.12f && i==0?1500f:2050f));
 int a=Math.Max(2,(int)((i==0?900:1780)*scale)),b=Math.Max(2,(int)(1200*scale));
 ink[i]=new Bitmap(a,b,PixelFormat.Format32bppPArgb);
 using(Graphics g=Graphics.FromImage(ink[i])){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 DrawWord(g,fonts[fontIndex],i==0?"الله":"محمد",a*.025f,b*.04f,a*.95f,b*.54f);
 DrawWord(g,blessings[fontIndex%blessings.Length],i==0?"ﷻ":"ﷺ",a*.05f,b*.665f,a*.90f,b*.295f);
 }
 }
 void DrawWord(Graphics g,string face,string word,float x,float y,float w,float h){
 using(FontFamily family=new FontFamily(face))
 using(GraphicsPath path=new GraphicsPath(FillMode.Winding)){
 path.AddString(word,family,0,2048,PointF.Empty,StringFormat.GenericTypographic);
 RectangleF r=path.GetBounds();float k=Math.Min(w/r.Width,h/r.Height);
 using(Matrix transform=new Matrix(k,0,0,k,x+(w-r.Width*k)/2-r.X*k,y+(h-r.Height*k)/2-r.Y*k))path.Transform(transform);
 r=path.GetBounds();
 using(LinearGradientBrush gold=new LinearGradientBrush(new PointF(r.Left,r.Top-1),new PointF(r.Left,r.Bottom+1),Color.White,Color.Gold)){
 gold.InterpolationColors=new ColorBlend{Positions=new float[]{0,.18f,.36f,.53f,.69f,.84f,1},Colors=new Color[]{Mix(metal,Color.White,.72),metal,shadow,metal,Mix(metal,Color.White,.81),metal,shadow}};
 g.FillPath(gold,path);
 }
 }}
 protected override void OnPaint(PaintEventArgs e){
 if(frame==null)return;
 if(demo){e.Graphics.ScaleTransform(ClientSize.Width/(float)W,ClientSize.Height/(float)H);}
 if(L>0 && (demo||e.ClipRectangle.Left<L))e.Graphics.DrawImage(sky,new Rectangle(0,0,L,H),0,0,L,H,GraphicsUnit.Pixel);
 int right=W-L-C;
 if(right>0 && (demo||e.ClipRectangle.Right>L+C))e.Graphics.DrawImage(sky,new Rectangle(L+C,0,right,H),L+C,0,right,H,GraphicsUnit.Pixel);
 e.Graphics.DrawImage(frame,L,0,C,H);
 }
 static double F(double x){return x-Math.Floor(x);}
 static double Sin(double x){return Math.Sin(x);}
 static double Cos(double x){return Math.Cos(x);}
 Color Gold(double a){return Color.FromArgb((int)(Sat(a)*255),metal);}
 Color Jade(double a){return Color.FromArgb((int)(Sat(a)*255),accent);}
 static void Dot(Graphics g,SolidBrush b,double x,double y,double r,Color c){b.Color=c;g.FillEllipse(b,(float)(x-r),(float)(y-r),(float)(2*r),(float)(2*r));}
 static void Line(Graphics g,Pen p,double x,double y,double u,double v){g.DrawLine(p,(float)x,(float)y,(float)u,(float)v);}
 static void Ring(Graphics g,Pen p,double x,double y,double r){g.DrawEllipse(p,(float)(x-r),(float)(y-r),(float)(r*2),(float)(r*2));}
 static void Star(Graphics g,Pen p,double x,double y,double r){Line(g,p,x-r,y,x+r,y);Line(g,p,x,y-1.6*r,x,y+1.6*r);}
 void Glow(Graphics g,SolidBrush b,double x,double y,double r,double a){for(int j=5;j>0;j--)Dot(g,b,x,y,r*j/5,Gold(a*.052));Dot(g,b,x,y,r*.08,Gold(a));}
 struct Fleck {public int pos,len;public double key;}
 List<Fleck>[] paths={new List<Fleck>(),new List<Fleck>()};
 int[] last={-1,-1};
 static double LightPath(int id,double x,double y){
 double a=x-.5,b=y-.5,r=Math.Sqrt(a*a+b*b),theta=Math.Atan2(b,a);
 switch(id){
 case 0:return x+.13*b;
 case 1:return F((int)(y*12)*.43)*.36+.64*x;
 case 2:return .88-r+.1*Sin(3*theta+12*r);
 case 3:return .55*x+.45*Math.Abs(Sin(10*x))-.12*b;
 case 4:return 1-y+.1*Sin(x*28);
 case 5:return 1-y+.07*Sin(x*44)+.03*Sin(x*76);
 case 6:return .5+.38*Sin(6*x+3*y);
 case 7:return .6*y+.4*F(Math.Floor(x*34)*.73+Math.Floor(y*24)*.31);
 case 8:return .36*F(Math.Floor(x*21)*.29)+.64*(1-x);
 case 9:return Math.Abs(b)*1.4+.28*F(Math.Floor(y*30)*.618);
 case 10:return 1.5*r;
 case 11:return Math.Sqrt(Math.Pow(Math.Abs(a)-.28,2)+b*b)*1.7;
 case 12:return .5+.45*Sin(theta);
 case 13:return .66*(1-x)+.34*y;
 case 14:return .63*y+.37*F(Math.Floor(x*44)*.618);
 case 15:return 2*Math.Abs(a);
 case 16:return .5+.45*Sin(2*theta+3*r);
 case 17:return .9-y+.14*Cos(8*x);
 case 18:return .7*y+.6*Math.Abs(a);
 case 19:return (Math.Floor(y*10)+1-x)*.1;
 case 20:return y+.22*a;
 case 21:return F(Math.Floor(x*14)*.33+Math.Floor(y*12)*.83);
 case 22:return .5+.46*Cos(14*r);
 case 23:return .6*F(Math.Floor(17*x)*.42+Math.Floor(y*13)*.712)+.6*r;
 case 24:return Math.Floor(y*9)%2==0?x:1-x;
 case 25:return 1-x+.12*Sin(24*y);
 case 26:return 1-y+.15*Cos(x*15+y*8);
 case 27:return .5+.23*Sin(x*7)+.24*Cos(y*8);
 case 28:return .7*(1-y)+.3*Sin(7*x);
 case 29:return .5+.42*Sin(3*theta+8*r);
 case 30:return .5+theta/(2*PI);
 case 31:return .77*y+.2*Math.Abs(a);
 case 32:return x+.1*Sin(46*y)+.049*Cos(91*y);
 case 33:return .5+.32*Sin(14*x+12*y)+.15*Cos(22*y);
 case 34:return .86*y+.13*Sin(160*y);
 case 35:return y+.11*Sin(13*x);
 default:return x+.22*b;
 }}
 unsafe void Illuminate(Bitmap art,int id,int left,int top,double time,double fade){
 int w=art.Width,h=art.Height;
 List<Fleck> list=paths[artIndex];
 if(last[artIndex]!=id){
 last[artIndex]=id;list.Clear();
 BitmapData data=art.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,art.PixelFormat);
 for(int y=0;y<h;y++){
 uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
 for(int x=0;x<w;){
 if(row[x]>>24<175){x++;continue;}
 int begin=x++;
 while(x<w&&x-begin<9&&row[x]>>24>=175)x++;
 list.Add(new Fleck{pos=y*C+begin,len=x-begin,key=LightPath(id,(begin+x)*.5/w,(double)y/h)});
 }}
 art.UnlockBits(data);}
 double phase=F((time+.25)/7.7)*1.52-.26;
 int offset=top*C+left;
 if(left<0||top<0||left+w>C||top+h>H)return;
 foreach(Fleck f in list){
 double q=1-Math.Abs(phase-f.key)*6;
 if(q<=0)continue;
 int power=(int)(fade*q*q*(id==6?149:116)),end=offset+f.pos+f.len;
 for(int k=offset+f.pos;k<end;k++){
 int c=live[k],r=(c>>16)&255,g=(c>>8)&255,b=c&255;
 r+=(((id==6?121:255)-r)*power)>>8;g+=((255-g)*power)>>8;b+=((249-b)*power)>>8;
 live[k]=unchecked((int)0xff000000)|(r<<16)|(g<<8)|b;
 }
 }}
 void Render(double t){
 int id=order[index];
 if(demo){string title="Noor    |    "+palettes[palette]+" / "+scenes[scene]+"    |    "+fonts[fontIndex]+"    |    "+names[id]+"    |    Left / Right to change    |    Esc to close";if(Text!=title)Text=title;}
 Array.Copy(back,live,live.Length);
 double fade=Ease(t/1.65)*Ease((16-t)/1.8),tm=t*.44;
 float unit=Math.Min(H,W/1.65f)/1000f;
 using(Graphics g=Graphics.FromImage(frame))
 using(Pen p=new Pen(Gold(.42),1.8f))
 using(SolidBrush b=new SolidBrush(Gold(.5))){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.TranslateTransform(C*.5f,H*.5f);g.ScaleTransform(unit,unit);
 for(int i=0;i<105;i++){
 double x=1760*(F(i*.61803)-.5)+7*Sin(i+t*.32),y=910*(F(i*.4142-t*.008)-.5),a=.26+.25*Sin(t+i);
 Dot(g,b,x,y,1+i%3*.38,Gold(a));if(i%11==0){p.Color=Gold(a);Star(g,p,x,y,5);}
 }
 p.Color=Gold(.37*fade);
 for(int i=0;i<12;i++){
 double r=2*PI*i/12+tm*.07;
 Dot(g,b,422*Cos(r),422*Sin(r),2.4,Gold(.8*fade));
 }
 switch(id){
 case 0: // beams
 for(int i=-6;i<=6;i++){
 double x=128*i+115*Sin(tm+i);
 for(int j=1;j<=2;j++){p.Width=j*12;p.Color=Gold(.045*fade);Line(g,p,x,-441,x*.46+80*Sin(tm),420);}
 p.Width=1.6f;p.Color=Gold(.35*fade);Line(g,p,x,-441,x*.46+80*Sin(tm),420);}
 break;
 case 1: // binary path
 for(int i=0;i<6;i++)for(int j=0;j<24;j++){
 double a=(i%2==0?1:-1)*tm*.56+j*.05+i,r=345+i*22,x=r*Cos(a),y=r*Sin(a);
 p.Color=i%2==0?Jade(fade*j/32):Gold(fade*j/32);
 if((i+j)%3==0)Ring(g,p,x,y,3);else Line(g,p,x,y-4,x,y+4);}
 break;
 case 2:
 for(int i=0;i<290;i++){
 double k=F(i*.38197-t*.078),a=9*k+2*PI*(i%5)/5-tm,r=95+680*k;
 Dot(g,b,r*Cos(a),r*Sin(a)*.55,2.7-k,Gold(fade*(1-k)));}
 break;
 case 3:
 for(int i=0;i<9;i++)for(int j=0;j<10;j++){
 double z=t*.63+i*1.7-j*.034;
 Dot(g,b,695*Sin(z*.56),388-710*Math.Abs(Sin(z)),9-j*.77,Gold(fade*(1-j*.1)));}
 break;
 case 4:
 for(int i=0;i<48;i++){
 double x=1610*(F(i*.618)-.5)+25*Sin(i+tm),y=908*(.5-F(i*.27+t*.046)),r=6+i%8*3;
 p.Color=Jade(fade*.34);Ring(g,p,x,y,r);p.Color=Gold(.7*fade);g.DrawArc(p,(float)(x-r),(float)(y-r),(float)(r*2),(float)(r*2),210,55);}
 break;
 case 5:
 for(int i=0;i<225;i++){
 double k=F(.19*t+i*.3484),x=1550*(F(i*.618)-.5)+23*Sin(k*8+i);
 Dot(g,b,x,415-k*(200+105*Sin(x*.016+tm)),(1-k)*4,Gold(fade*(1-k)));}
 break;
 case 6:
 for(int i=0;i<12;i++){p.Color=Color.FromArgb((int)(fade*75),Mix(accent,metal,.5+.5*Sin(i*.29+tm)));p.Width=2;Ring(g,p,0,0,330+8*i+11*Sin(tm+i*.25));}
 break;
 case 7:
 for(int i=0;i<128;i++){
 double k=F(i*.341+t*.12),a=i*.78+tm*.24;
 b.Color=Gold(fade*(1-k));float r=(float)(8*(1-k));
 g.FillRectangle(b,(float)((420+95*k)*Cos(a)),(float)(420*Sin(a)+160*k*k),r,r);}
 break;
 case 8:
 for(int i=0;i<48;i++){
 double a=i*PI/24,r=378+45*Sin(i*13+tm);p.Color=Gold(fade*(.45+.36*Sin(i+tm)));
 Rosette(g,p,(float)(r*Cos(a)),(float)(r*Sin(a)),10,4+(int)(F(i*.72)*5));}
 break;
 case 9:
 for(int i=0;i<48;i++){
 double a=i*PI/24,k=Math.Pow(.5+.5*Sin(a*3-tm),4);
 p.Color=Jade(fade*(1-k)*.77);Line(g,p,390*Cos(a),390*Sin(a),(418+55*k)*Cos(a),(418+55*k)*Sin(a));
 Dot(g,b,(418+55*k)*Cos(a),(418+55*k)*Sin(a),3,Gold(fade));}
 break;
 case 10:
 for(int i=0;i<5;i++){double k=F(t*.105+i*.2);p.Color=Gold(fade*(1-k)*.58);Rosette(g,p,0,0,(float)(k*710),16);}
 break;
 case 11:
 for(int i=0;i<6;i++){
 double k=F(t*.28+i*.37),x=(i%2==0?1:-1)*(410+95*(i/2)),y=245*Sin(i*13);
 for(int j=0;j<28;j++){double a=PI*j/14,r=(1-(1-k)*(1-k))*(110+j%2*50);
 p.Width=2.5f;p.Color=Gold(fade*(1-k*k));Line(g,p,x+r*Cos(a),y+r*Sin(a)+65*k*k,x+.74*r*Cos(a),y+.74*r*Sin(a)+65*k*k);}}
 break;
 case 12:
 for(int i=0;i<3;i++){double a=t*.53+2*PI*i/3;Glow(g,b,415*Cos(a),415*Sin(a),49,fade);p.Color=Gold(fade);Star(g,p,415*Cos(a),415*Sin(a),18);}
 break;
 case 13:
 for(int i=0;i<8;i++){
 double a=i*PI/4+tm*.4,x=410*Cos(a),y=410*Sin(a);
 Line(g,p,770*Cos(a+.37),425*Sin(a+.37),x,y);Glow(g,b,x,y,24,fade);}
 break;
 case 14:
 for(int i=0;i<32;i++)for(int j=0;j<11;j++){
 double x=i*49-760,y=880*(F(t*(.1+i%4*.022)+i*.388)-.5)-j*11;
 if(y> -440)Dot(g,b,x,y,2,j==0?Gold(fade):Jade(fade*(1-j*.09)));}
 break;
 case 15:
 for(int i=0;i<8;i++){double k=F(i*.125+t*.12);p.Color=Gold((1-k)*.6*fade);
 for(int j=-1;j<=1;j+=2){double x=j*k*735;Line(g,p,x,-330*(1-k),x,330*(1-k));Star(g,p,x,0,8);}}
 break;
 case 16:
 for(int i=0;i<6;i++)for(int j=0;j<28;j++){double a=t*.91+i*PI/3-j*.019;
 Dot(g,b,560*Cos(a),315*Sin(a*2),5-j*.15,Gold(fade*(1-j/28.0)));}
 break;
 case 17:
 for(int i=0;i<165;i++){double k=F(i*.318+t*.22),a=i*.89;
 Dot(g,b,(i%2==0?1:-1)*(395+260*k),-165+565*k*k+55*Sin(a),3.8-k*3,Jade(fade*(1-k)));}
 break;
 case 18:
 for(int i=0;i<175;i++){double k=F(i*.143+t*.17);
 Dot(g,b,(i%2==0?1:-1)*(565-165*k+18*Sin(i)+42*Sin(k*6+tm)),790*k-400,1+i%3,Gold(fade*(1-k*.7)));}
 break;
 case 19:
 for(int i=0;i<24;i++){
 double k=F(t*.11-i*.032);
 p.Color=Gold(fade*(1-k)*.6);
 for(int j=-1;j<=1;j+=2)Line(g,p,j*440,i*28-322,j*(440+212*Math.Min(1,k*8)),i*28-322);}
 break;
 case 20:
 for(int i=0;i<175;i++){
 double x=1600*(F(i*.618-t*.027)-.5),y=870*(F(i*.32+t*(.19+i%3*.036))-.5);
 p.Color=Jade(fade*(.13+.095*(i%5)));Line(g,p,x,y,x-4,y+21);}
 break;
 case 21:
 for(int i=0;i<96;i++){
 double a=PI*i/48,k=Math.Pow(.5+.5*Sin(i*715+t*2),5);p.Color=Gold(fade*k);
 Star(g,p,425*Cos(a),425*Sin(a),k*11);}
 break;
 case 22:
 for(int i=0;i<7;i++){double k=F(t*.18+i/7.0);p.Color=Jade(fade*(1-k));Ring(g,p,0,0,k*560);}
 break;
 case 23:
 for(int i=0;i<180;i++){double k=.5+.5*Sin(tm+i%3),a=i*2.4;
 Dot(g,b,411*Cos(a)*(1-k)+1500*(F(i*.73)-.5)*k,411*Sin(a)*(1-k)+780*(F(i*.329)-.5)*k,2.4,Gold(.75*fade));}
 break;
 case 24:
 for(int i=0;i<24;i++){double a=i*PI/12+tm*.1,r=400+40*Sin(i*3+tm*2);
 p.Width=4;g.DrawArc(p,(float)-r,(float)-r,(float)(2*r),(float)(2*r),(float)(a*180/PI),11);}
 break;
 case 25:
 for(int i=-4;i<=4;i++)for(int j=-1;j<=1;j+=2){
 double x=j*(525+100*Sin(tm+i*.53));Line(g,p,x,i*66,x+j*125,i*66);Star(g,p,x,i*66,6);}
 break;
 case 26:
 for(int i=0;i<55;i++){double k=F(i*.341+t*.083);
 Dot(g,b,520*Sin(i*18+tm*.47)+60*Sin(k*7),390-780*k,32+74*k,Jade(.026*fade*Sin(PI*k)));}
 break;
 case 27:
 for(int i=0;i<3;i++)Glow(g,b,550*Sin(tm+i*2.09),324*Sin(2*tm+i),147,fade*.66);
 break;
 case 28:
 for(int i=0;i<220;i++){double k=F(i*.734+t*.26),d=F(i*.618);
 Dot(g,b,(i%2==0?1:-1)*(360+310*k*d),370-(430+250*d)*4*k*(1-k),3.1-k*2,Gold(fade*(1-k)));}
 break;
 case 29:
 for(int i=0;i<225;i++){double a=tm+i*.005+Sin(i*51)*.19+i%3*2.094,r=417+43*Sin(i+3*tm);
 Dot(g,b,r*Cos(a),r*Sin(a),1+i%3,Gold(.76*fade));}
 break;
 case 30:
 for(int i=0;i<55;i++){double a=t*.59-i*.006;p.Color=Jade(.29*fade*(1-i/55.0));Line(g,p,175*Cos(a),175*Sin(a),420*Cos(a),420*Sin(a));}
 break;
 case 31:
 for(int i=-12;i<=12;i++)Line(g,p,i*22,268,i*81,445);
 for(int i=0;i<10;i++){double k=F(t*.145+i*.1);p.Color=Jade(.44*fade*k);Line(g,p,-265-700*k*k,268+177*k*k,265+700*k*k,268+177*k*k);}
 break;
 case 32:
 for(int j=0;j<3;j++){double k=F(t*.31+j*.333),x=(j%2==0?1:-1)*(465+67*j);
 p.Color=Jade(fade*.73*Sin(PI*k)*Sin(PI*k));for(int i=0;i<18;i++){double u=x+32*Sin(i*71+j*19+tm*.35);Line(g,p,x,-430+i*31,u,-399+i*31);x=u;}}
 break;
 case 33:
 for(int i=0;i<128;i++){double a=i*PI/64,r=415+22*Sin(a*9+tm*3)*Sin(tm*2);
 Line(g,p,r*Cos(a),r*Sin(a),(r+13)*Cos(a),(r+13)*Sin(a));}
 break;
 case 34:
 for(int i=0;i<50;i++){double y=846*(F(t*.065+i*.002)-.5),x=22*Sin(i*.13+tm*1.2);
 p.Color=Gold(fade*.17);Line(g,p,x-680,y,x+680,y);}
 break;
 case 35:
 for(int j=0;j<5;j++){double y=0;
 for(int i=0;i<=125;i++){double x=i*12-750,u=285+j*19+40*Sin(x*.01+tm*2+j*.42)+20*Sin(x*.014-tm);
 if(i>0)Line(g,p,x-12,y,x,u);y=u;}}
 break;
 case 36:
 for(int i=0;i<12;i++){double x=(F(t*.17)-.5)*1640-i*6;p.Color=Gold(fade*(1-i/12.0)*.41);Line(g,p,x-135,383,x+135,-383);}
 break;
 }
 g.ResetTransform();
 Bitmap art=ink[artIndex];
 int X=(int)((C-art.Width)*.5+unit*8*Sin(id*2.4)),Y=(int)((H-art.Height)*.5+unit*8*Cos(id*2.4));
 if(fade>.999)g.DrawImageUnscaled(art,X,Y);
 else if(fade>.001)using(ImageAttributes attr=new ImageAttributes()){
 ColorMatrix cm=new ColorMatrix();cm.Matrix33=(float)fade;attr.SetColorMatrix(cm);
 g.DrawImage(art,new Rectangle(X,Y,art.Width,art.Height),0,0,art.Width,art.Height,GraphicsUnit.Pixel,attr);}
  }
 Illuminate(ink[artIndex],id,(int)((C-ink[artIndex].Width)*.5+unit*8*Sin(id*2.4)),(int)((H-ink[artIndex].Height)*.5+unit*8*Cos(id*2.4)),t,fade);
 }
 bool demo; protected override void OnMouseMove(MouseEventArgs e){if(!demo&&clock.ElapsedMilliseconds>1200&&parent==IntPtr.Zero&&(Math.Abs(Cursor.Position.X-start.X)>5||Math.Abs(Cursor.Position.Y-start.Y)>5))Application.Exit();}
 protected override CreateParams CreateParams {get{CreateParams cp=base.CreateParams;if(parent!=IntPtr.Zero){cp.Style=(cp.Style & 0x7fffffff)|0x40000000;cp.Parent=parent;}return cp;}}
 void Run(Rectangle bounds,IntPtr host){
 parent=host;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;BackColor=Color.Black;
 SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
 if(demo){DoubleBuffered=true;Text="Noor - Preview";FormBorderStyle=FormBorderStyle.Sizable;ShowInTaskbar=true;KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape)Close();};FormClosed+=(o,e)=>Application.ExitThread();}else if(host!=IntPtr.Zero){SetParent(Handle,host);}else{TopMost=true;KeyDown+=(o,e)=>Application.Exit();MouseDown+=(o,e)=>Application.Exit();MouseWheel+=(o,e)=>Application.Exit();}
 Bounds=bounds;Init(ClientSize.Width,ClientSize.Height);Render(2);Show();if(demo){Activate();BringToFront();KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Right||e.KeyCode==Keys.Left){index=(index+(e.KeyCode==Keys.Right?1:36))%37;artIndex^=1;Change();ChooseFont();epoch=clock.Elapsed.TotalSeconds;Render(2);Invalidate();}};}
 timer.Interval=host==IntPtr.Zero?76:145;
 timer.Tick+=(o,e)=>{if(host!=IntPtr.Zero&&!IsWindow(host)){Application.Exit();return;}double t=clock.Elapsed.TotalSeconds-epoch+2;if(t>=16){epoch=clock.Elapsed.TotalSeconds+2;t=0;artIndex^=1;Change();ChooseFont();if(++index==37){index=0;Shuffle();}} Render(t);if(t==0 || demo && (ClientSize.Width!=W||ClientSize.Height!=H))Invalidate();else Invalidate(new Rectangle(L,0,C,H));};timer.Start();
 }
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
 [STAThread] static void Main(string[] args){
 try{if(!SetProcessDpiAwarenessContext(new IntPtr(-4)))SetProcessDPIAware();}catch(EntryPointNotFoundException){SetProcessDPIAware();}
 string mode=args.Length==0?"demo":args[0].ToLowerInvariant();
 if(mode=="demo" || mode.StartsWith("/c")){Rectangle b=Screen.PrimaryScreen.WorkingArea;Noor win=new Noor();win.demo=true;win.Run(new Rectangle(b.X+b.Width/10,b.Y+b.Height/10,b.Width*8/10,b.Height*8/10),IntPtr.Zero);clock.Start();Application.Run();return;} if(mode.StartsWith("/p")){
 long id;RECT r;if(!long.TryParse(mode.Length>3?mode.Substring(3):args.Length>1?args[1]:"",out id)||!GetClientRect(new IntPtr(id),out r)||r.w<1||r.h<1)return;
 new Noor().Run(new Rectangle(0,0,r.w,r.h),new IntPtr(id));
 }else if(mode=="/s"){
 start=Cursor.Position;Cursor.Hide();
 foreach(Screen screen in Screen.AllScreens){Noor n=new Noor();views.Add(n);n.Run(screen.Bounds,IntPtr.Zero);}
 }else{MessageBox.Show("Noor runs automatically. To preview, right-click Noor.scr and choose Test.","Noor");return;}
 clock.Start();Application.Run();if(mode=="/s")Cursor.Show();
 }
}



