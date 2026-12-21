using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
class PetDesk:Form{
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h,IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
 [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dc,ref Point dest,ref Size size,IntPtr src,ref Point zero,int key,ref uint blend,int flags);
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x8080080;return p;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 @PALETTE@
 static Brush pink=new SolidBrush(Color.Salmon),white=Brushes.White,black=Brushes.Black,cyan=Brushes.Turquoise;
 static Pen ink=new Pen(black,8){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
 static Pen thin=new Pen(black,4){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
 static void shape(Graphics g,Brush b,Pen p,params int[] a){
 using(var path=new GraphicsPath()){for(int i=2;i<a.Length;i+=6)path.AddBezier(a[i-2],a[i-1],a[i],a[i+1],a[i+2],a[i+3],a[i+4],a[i+5]);if(b!=null)g.FillPath(b,path);if(p!=null)g.DrawPath(p,path);}}
 static void dot(Graphics g,Brush b,int x,int y,int r,int h){g.FillEllipse(b,x-r,y-h,2*r,2*h);}
 static Pen cream=new Pen(Color.FromArgb(246,233,207),6){StartCap=LineCap.Round,EndCap=LineCap.Round};
 static void sleeve(Graphics g,int cx,int cy,int rx,int ry,params int[] a){
 if(!socks){shape(g,pawColor,ink,a);return;}
 using(var path=new GraphicsPath()){
 for(int i=2;i<a.Length;i+=6)path.AddBezier(a[i-2],a[i-1],a[i],a[i+1],a[i+2],a[i+3],a[i+4],a[i+5]);
 g.FillPath(fur,path);var saved=g.Save();g.SetClip(path);dot(g,pawColor,cx,cy,rx,ry);g.Restore(saved);g.DrawPath(ink,path);}}
 static void paw(Graphics g,int x,bool down){
 var s=g.Save();g.TranslateTransform(x,0);
 if(down)shape(g,pawColor,ink,-45,-28,-48,91,43,91,45,-28);
 else {sleeve(g,0,-70,65,57,-44,-6,-46,-145,42,-145,44,-6);
 dot(g,pads,0,-33,13,18);dot(g,pads,0,-75,7,9);dot(g,pads,-18,-60,7,9);dot(g,pads,18,-60,7,9);}
 g.Restore(s);}

 [StructLayout(LayoutKind.Sequential)] struct LastInput {public uint size,tick;}
 [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput info);
 static uint IdleMs(){var v=new LastInput{size=8};return GetLastInputInfo(ref v)?unchecked((uint)Environment.TickCount-v.tick):0;}
 long frame=-1,petAt=-5000;float nap;bool sleeping;
 double clockSec{get{return frame/20.0;}}
 bool happy{get{return petOn&&frame*50-petAt>=0&&frame*50-petAt<1450;}}
 static bool canine{get{return model=="corgi"||model=="shiba"||model=="golden"||model=="poodle";}}
 static int[] outline(int[] classic){
 switch(model){
 case "ragdoll":return new int[]{-248,15,-252,-7,-253,-27,-240,-50,-245,-48,-254,-46,-261,-48,-250,-70,-239,-81,-216,-94,-225,-91,-233,-94,-236,-97,-203,-133,-155,-165,-102,-168,-20,-191,95,-178,161,-141,191,-129,217,-104,229,-83,221,-84,213,-83,210,-82,236,-64,246,-49,251,-33,243,-35,236,-34,231,-34,244,-18,246,2,246,12};
 case "british":return new int[]{-243,12,-256,-63,-224,-91,-187,-110,-154,-173,-95,-182,-12,-182,77,-182,143,-161,180,-111,231,-81,246,-40,241,15};
 case "fold":return new int[]{-233,11,-242,-121,-127,-181,-14,-181,116,-181,223,-124,238,16};
 case "siamese":return new int[]{-233,13,-229,-35,-217,-73,-178,-110,-160,-160,-78,-178,-9,-171,95,-176,146,-139,169,-111,204,-90,233,-34,242,14};
 case "corgi":return new int[]{-240,12,-238,-40,-222,-69,-182,-100,-156,-153,-89,-166,-11,-166,78,-166,131,-144,165,-104,208,-80,232,-40,239,14};
 case "shiba":return new int[]{-243,15,-236,-42,-217,-60,-198,-79,-206,-73,-212,-71,-223,-71,-197,-111,-173,-119,-149,-131,-79,-187,62,-190,145,-130,167,-122,194,-109,215,-74,202,-79,201,-77,192,-80,225,-48,233,-24,239,16};
 case "golden":return new int[]{-224,12,-213,-145,-112,-181,-12,-181,86,-181,210,-135,226,12};
 case "poodle":return new int[]{-219,10,-232,-22,-221,-53,-202,-63,-222,-92,-192,-139,-164,-133,-165,-169,-123,-194,-91,-179,-77,-203,-39,-211,-14,-192,7,-213,49,-206,62,-188,90,-205,133,-182,133,-157,163,-166,196,-142,192,-110,222,-92,228,-58,214,-38,231,-24,228,-3,221,15};
 default:return classic;}
 }
 void breedEars(Graphics g,int flick){
 if(model=="classic")return;
 foreach(int side in new[]{-1,1}){
 var t=g.Save();g.ScaleTransform(side,1);
 int wob=side<0?flick:(happy||motion&&clockSec%13.3>12.8?(int)(12*Math.Pow(Math.Sin(clockSec*10),2)*(1-nap)):0);
 g.TranslateTransform(133,model=="corgi"?-109:model=="siamese"?-115:-120);g.RotateTransform(wob*.75f);
 switch(model){
 case "fold":
 shape(g,ear,ink,-43,-18,-16,-58,55,-38,66,-3,71,16,48,37,30,39,13,41,17,3,-43,-18);
 shape(g,null,thin,30,36,33,13,31,-1,18,-12);break;
 case "ragdoll":
 shape(g,ear,ink,-46,-30,-28,-59,5,-91,22,-86,37,-77,41,-21,36,10);
 shape(g,inner,null,-16,-35,3,-61,15,-71,16,-60,21,-48,21,-32,18,-13);break;
 case "siamese":
 shape(g,ear,ink,-56,-31,-36,-55,38,-101,54,-91,69,-81,54,-15,29,16);
 shape(g,inner,null,-23,-33,-5,-48,25,-71,36,-67,41,-62,34,-39,21,-15);break;
 case "british":
 shape(g,ear,ink,-42,-30,-27,-54,8,-76,23,-69,36,-63,37,-22,31,4);
 shape(g,inner,null,-15,-34,6,-55,17,-60,17,-47,20,-39,19,-31,15,-17);break;
 case "corgi":
 shape(g,ear,ink,-63,-27,-35,-77,16,-122,54,-100,88,-73,74,-12,42,29);
 shape(g,inner,null,-34,-24,-11,-63,20,-96,41,-79,61,-66,51,-19,30,7);break;
 case "shiba":
 shape(g,ear,ink,-42,-29,-30,-51,4,-87,17,-84,30,-77,37,-22,29,1);
 shape(g,inner,null,-13,-34,-4,-48,8,-65,10,-57,14,-44,16,-33,15,-21);break;
 case "golden":
 shape(g,ear,ink,-26,-29,21,-45,79,-7,102,60,116,108,71,135,36,119,1,104,22,52,-26,-29);
 shape(g,null,thin,62,97,78,81,81,67,76,53);break;
 case "poodle":
 shape(g,ear,ink,12,-12,31,-47,77,-29,82,5,113,4,131,49,111,69,140,101,107,134,74,119,43,145,6,109,20,83,-3,69,-5,39,9,26);
 shape(g,null,thin,45,77,61,90,85,79,81,61);break;
 }
 g.Restore(t);}
 }
 void dogMouth(Graphics g){
 var t=g.Save();g.TranslateTransform(-10,-52);
 if(model=="poodle"){
 shape(g,snout,null,-59,18,-79,-5,-58,-31,-32,-24,-19,-45,14,-44,29,-24,62,-36,79,3,55,19,51,35,24,36,8,30,-12,41,-49,34,-59,18);
 }else{
 dot(g,snout,-20,1,39,29);dot(g,snout,20,1,39,29);}
 if(tongue&&nap<.35f){
 shape(g,pink,thin,-17,8,-19,44,17,44,17,8);
 g.DrawLine(thin,0,10,0,19);}
 shape(g,null,lightMouth?cream:thin,-35,4,-28,17,-12,18,0,4,12,18,29,17,35,4);
 g.DrawLine(lightMouth?cream:thin,0,0,0,7);
 shape(g,nose,null,-20,-13,-21,-27,20,-27,20,-13,19,-6,6,3,0,3,-5,3,-19,-4,-20,-13);
 dot(g,Brushes.LightGray,-7,-16,5,2);g.Restore(t);}

 void tail(Graphics g){
 var save=g.Save();g.TranslateTransform(204,9);
 g.RotateTransform((float)(9*Math.Sin(clockSec*2.3)*(1-nap)+28*nap));
 using(var path=new GraphicsPath()){
 if(model=="shiba"){
 path.AddBezier(-22,18,54,23,134,-17,125,-94);
 path.AddBezier(125,-94,117,-161,8,-157,14,-84);
 path.AddBezier(14,-84,23,-42,77,-58,58,-92);
 path.AddBezier(58,-92,81,-113,104,-30,-20,-27);
 }else if(model=="ragdoll"||model=="golden"){
 path.AddBezier(-22,18,59,21,121,-15,127,-87);
 path.AddLine(127,-87,111,-79);path.AddBezier(111,-79,136,-158,58,-167,47,-98);
 path.AddLine(47,-98,35,-105);path.AddBezier(35,-105,46,-68,36,-31,-22,-29);
 }else if(model=="corgi"){
 path.AddBezier(-22,18,109,23,84,-92,31,-49);path.AddLine(31,-49,-22,-29);
 }else if(model=="poodle"){
 path.AddBezier(-22,18,44,14,92,-23,93,-72);
 path.AddBezier(93,-72,161,-83,120,-172,74,-147);
 path.AddBezier(74,-147,26,-163,8,-100,55,-78);
 path.AddBezier(55,-78,51,-40,18,-34,-22,-29);
 }else{
 path.AddBezier(-22,18,30,20,108,-16,108,-95);
 path.AddBezier(108,-95,108,-132,57,-131,57,-96);
 path.AddBezier(57,-96,57,-51,24,-29,-22,-29);}
 path.CloseFigure();g.FillPath(tailBase,path);
 var clip=g.Save();g.SetClip(path);
 if(model=="classic")g.FillRectangle(tip,43,-140,78,40);else dot(g,tip,99,-150,80,57);
 if(bands)for(int i=0;i<3;i++){var t=g.Save();g.TranslateTransform(85-i*i*6,-81+i*26);g.RotateTransform(9+20*i);
 shape(g,stripe,null,-36,-7,-7,0,7,-12,36,-6,36,-1,36,3,36,8,5,0,-6,13,-36,6);
 g.Restore(t);}
 g.Restore(clip);g.DrawPath(ink,path);}
 g.Restore(save);}
 void mood(Graphics g){
 if(happy){
 double t=(frame*50-petAt)/1450.0;
 var a=g.Save();g.TranslateTransform(model=="classic"?-212:-251,-99-(int)(58*t));float scale=(float)Math.Min(1,Math.Min(t*9,(1-t)*5));g.ScaleTransform(scale+.01f,scale+.01f);
 shape(g,Brushes.LightCoral,thin,0,19,-51,-12,-13,-34,0,-13,13,-34,51,-12,0,19);g.Restore(a);}
 if(nap>.7f){
 for(int i=0;i<3;i++){int x=-196-27*i,y=-86-24*i+(int)(4*Math.Sin(clockSec*2+i)),w=12+4*i;
 var pts=new[]{new Point(x,y),new Point(x+w,y),new Point(x,y+w),new Point(x+w,y+w)};using(var outline=new Pen(white,9){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLines(outline,pts);g.DrawLines(thin,pts);}}
 }
 bool head(Point loc){
 double x=loc.X*800.0/width-400,y=loc.Y*800.0/width-250;
 double a=x*.992546+y*.121869,b=y*.992546-x*.121869;
 return b<0&&a*a/54000+(b+14)*(b+14)/24900<1.08;}
 Bitmap draw(bool blink){
 bool l=target!=0,r=active[1]||active[2]||active[4];
 Bitmap b=new Bitmap(width,width*3/5,PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(width/800f,width/800f);g.TranslateTransform(400,250);g.RotateTransform(7);
 if(tailOn)tail(g);if(model=="classic")mood(g);
 var save=g.Save();g.TranslateTransform(0,(l?4:0)+(r?4:0)+13*nap);
 float breath=motion?(float)Math.Sin(clockSec*1.85)*.021f:0;
 g.ScaleTransform(1-breath*.23f,1+breath-.21f*nap);
 int[] body={-241,12,-232,-79,-182,-118,-136,-146,-128,-172,-119,-197,-109,-198,-100,-199,-84,-179,-70,-164,-9,-179,62,-171,123,-145,151,-166,167,-185,174,-176,181,-166,178,-124,171,-106,213,-79,235,-31,241,14};
 double phase=clockSec%8.9;
 double twitch=motion&&phase>3&&phase<3.6?Math.Pow(Math.Sin((phase-3)*Math.PI/.30),2):0;
 int flick=(int)(twitch*18*(1-nap));
 for(int i=10;i<=16;i+=2){body[i]-=flick;body[i+1]+=flick;}
 if(happy||motion&&clockSec%13.3>12.8){
 int f=(int)(14*Math.Pow(Math.Sin(clockSec*10),2)*(1-nap));
 for(int i=28;i<=34;i+=2){body[i]+=f;body[i+1]+=f;}}
 if(floppy){int[] alt={-241,12,-227,-104,-143,-168,-12,-168,116,-168,216,-112,241,14};body=alt;}
 body=outline(body);
 shape(g,fur,null,body);
 var faceClip=g.Save();using(var mask=new GraphicsPath()){for(int i=2;i<body.Length;i+=6)mask.AddBezier(body[i-2],body[i-1],body[i],body[i+1],body[i+2],body[i+3],body[i+4],body[i+5]);g.SetClip(mask);}
 if(blaze)shape(g,bib,null,-236,12,-192,-52,-100,-10,-46,-54,-20,-74,-28,-100,-18,-126,-13,-114,-13,-106,-10,-103,-7,-107,-5,-117,-1,-122,6,-36,39,-50,88,-33,149,-12,193,-38,235,15);
 if(moustache)shape(g,ginger,null,-39,-67,-44,-52,-69,-32,-52,-23,-40,-17,-24,-24,-13,-33,-37,-35,-28,-70,-39,-67);
 if(moustache)shape(g,ginger,null,-8,-33,4,-19,32,-19,31,-31,30,-39,13,-45,7,-42,4,-36,0,-34,-8,-33);
 @MARKS@
 g.Restore(faceClip);
 foreach(int sign in new[]{-1,1}){
 var q=g.Save();g.TranslateTransform(-10,0);g.ScaleTransform(sign,1);
 if(tabby)shape(g,stripe,null,5,-168,7,-145,12,-132,15,-122,19,-130,20,-152,21,-168);
 if(tabby)shape(g,stripe,null,20,-105,30,-114,40,-139,45,-140,50,-136,61,-119,62,-115,62,-130,54,-150,43,-156,37,-157,20,-116,20,-105);
 if(tabby)shape(g,stripe,null,112,-67,145,-92,176,-85,193,-77,167,-78,144,-72,112,-67);
 if(tabby)shape(g,stripe,null,124,-48,153,-68,197,-64,211,-51,176,-58,154,-48,124,-48);
 if(whiskers){
 using(var pen=new Pen(Color.FromArgb(200,((SolidBrush)whiskerColor).Color),2.8f)){
 g.DrawBezier(pen,83,-38,102,-43,121,-47,144,-45);
 g.DrawBezier(pen,86,-31,108,-32,119,-31,139,-26);}}
 if(canine)g.TranslateTransform(5,-18);
 var lid=lightEyes?cream:ink;
 if(model=="shiba"&&lightEyes&&(happy||nap>.45f||blink))dot(g,fur,65,-62,24,15);
 if(happy){shape(g,null,lid,51,-60,57,-75,73,-75,79,-60);dot(g,Brushes.LightSalmon,76,-41,13,5);}
 else if(nap>.45f)shape(g,null,lid,51,-62,57,-54,73,-54,79,-62);
 else if(blink)g.DrawLine(lid,55,-61,74,-61);else {if(rim)dot(g,iris,65,-61,16,15);
 dot(g,black,65,-61,slit?5:10,slit?13:11);
 if(rim||canine)dot(g,white,65-sign*4,-67,3,3);}
 g.Restore(q);}
 shape(g,null,ink,body);
 breedEars(g,flick);
 if(floppy)foreach(int side in new[]{-1,1}){var earState=g.Save();g.ScaleTransform(side,1);
 g.TranslateTransform(146,-123);g.RotateTransform(flick/2);
 shape(g,ear,ink,-17,-11,22,-43,92,11,106,62,116,98,66,109,53,88,38,66,42,13,-17,-11);g.Restore(earState);}
 if(canine)dogMouth(g);else{
 if(tongue&&nap<.4f){dot(g,black,-10,-32,12,11);dot(g,pink,-10,-29,8,6);}
 shape(g,null,lightMouth?cream:ink,-38,-44,-34,-30,-17,-30,-10,-42,-3,-29,12,-30,17,-44);
 shape(g,nose,null,-18,-51,-14,-54,-5,-54,-2,-51,-3,-48,-7,-44,-10,-42,-13,-43,-17,-48,-18,-51);}
 g.Restore(save);if(model!="classic")mood(g);

 g.FillRectangle(white,-360,0,720,172);g.DrawLine(ink,-360,0,360,0);
 var desk=g.Save();using(var m=new Matrix(1,0,-0.15f,1,210,0))g.MultiplyTransform(m);
 using(var font=new Font("Arial",15,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var small=new Font("Arial",11,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap}){
 if(board==null||board.Width!=width){
 if(board!=null)board.Dispose();
 board=new Bitmap(width,width*3/5,PixelFormat.Format32bppPArgb);
 using(var bg=Graphics.FromImage(board)){
 bg.SmoothingMode=SmoothingMode.AntiAlias;
 using(var tr=g.Transform)bg.Transform=tr;
 bg.FillRectangle(Brushes.Gainsboro,-330,9,469,155);bg.DrawRectangle(thin,-330,9,469,155);

 foreach(var k in layout)if(!pad(k.code))key(bg,k,font,small,fmt,false);}}
 var original=g.Save();g.ResetTransform();g.DrawImageUnscaled(board,0,0);g.Restore(original);
 foreach(var k in layout)if(!pad(k.code)&&active[k.code])key(g,k,font,small,fmt);
 if(pad(target)){
 g.FillRectangle(Brushes.Gainsboro,-128,23,154,130);g.DrawRectangle(thin,-128,23,154,130);
 foreach(var k in layout)if(pad(k.code))key(g,k,font,small,fmt);}
 g.Restore(desk);
 if(!l){if(nap>.5f)sleeve(g,159,27,60,32,115,-17,113,41,202,41,203,-17);else paw(g,162,false);}
 else{
 var a=layout.Find(k=>k.code==target);int y=a.y+3,x=210+a.x+a.w/2-(int)(y*.15);
 int root=Math.Max(68,Math.Min(172,x+32));sleeve(g,x,y,37,32,root-34,-20,root-38,12,x-31,y-37,x-27,y-12,x-25,y+18,x+24,y+18,x+27,y-12,x+28,y-38,root+39,14,root+34,-20);
 var t=g.Save();using(var m=new Matrix(1,0,-0.15f,1,210,0))g.MultiplyTransform(m);
 foreach(var k in layout)if(active[k.code]&&(!pad(k.code)||pad(target)))key(g,k,font,small,fmt);g.Restore(t);}
 }
 int u=mx,v=my;
 var z=g.Save();g.TranslateTransform(u,v);g.ScaleTransform(.85f,.85f);
 dot(g,black,0,0,53,65);dot(g,white,0,0,46,58);
 if(active[1])g.FillPie(cyan,-46,-58,92,116,90,180);
 if(active[2])g.FillPie(pink,-46,-58,92,116,270,180);
 g.DrawLine(thin,0,8,0,59);dot(g,black,0,30,9,16);dot(g,active[4]?cyan:Brushes.LightGray,0,30,5,12);g.Restore(z);
 int h=v-5+(r?5:0);int shoulder=-191+(u+233)/3;
 sleeve(g,u,h+3,49,36,shoulder-35,-15,shoulder-42,-2,u-39,h-36,u-35,h-9,u-30,h+21,u+30,h+21,u+35,h-9,u+42,h-21,shoulder+36,18,shoulder+35,-18);
 g.DrawLine(thin,u-13,h+4,u-13,h+11);g.DrawLine(thin,u+13,h+4,u+13,h+11);
 }
 return b;}
 class Cap{public int x,y,w,code;public string name;}
 System.Collections.Generic.List<Cap> layout=new System.Collections.Generic.List<Cap>();
 void row(int i,string spec){
 var parts=spec.Split(' ');int total=0;
 foreach(string a in parts){var f=a.Split(':');total+=f.Length>2?int.Parse(f[2]):10;}
 int n=0;foreach(string a in parts){var f=a.Split(':');int x=n*460/total;n+=f.Length>2?int.Parse(f[2]):10;
 layout.Add(new Cap{x=x-325,y=14+24*i,w=n*460/total-x,code=int.Parse(f[0]),name=f[1]});}}
 void build(){
 row(0,"27:Esc:14 112:F1 113:F2 114:F3 115:F4 116:F5 117:F6 118:F7 119:F8 120:F9 121:F10 122:F11 123:F12 45:Ins 46:Del");
 row(1,"192:~ 49:1 50:2 51:3 52:4 53:5 54:6 55:7 56:8 57:9 48:0 189:- 187:= 8:Back:20 36:Home:14");
 row(2,"9:Tab:15 81:Q 87:W 69:E 82:R 84:T 89:Y 85:U 73:I 79:O 80:P 219:[ 221:] 220:\\:15 35:End:14");
 row(3,"20:Caps:18 65:A 83:S 68:D 70:F 71:G 72:H 74:J 75:K 76:L 186:; 222:' 13:Enter:22 33:PgUp:14");
 row(4,"160:Shift:22 90:Z 88:X 67:C 86:V 66:B 78:N 77:M 188:, 190:. 191:/ 161:Shift:16 38:↑:12 34:PgDn:14");
 row(5,"162:Ctrl:14 91:Win:12 164:Alt:12 32:Space:55 165:Alt:12 92:Win:12 163:Ctrl:12 37:←:12 40:↓:12 39:→:12");
 string[] labels={"0","1","2","3","4","5","6","7","8","9","×","+","-",".","/","Num"};
 int[] codes={96,97,98,99,100,101,102,103,104,105,106,107,109,110,111,144};
 int[] slots={16,12,13,14,8,9,10,4,5,6,2,7,3,18,1,0};
 for(int i=0;i<codes.Length;i++)layout.Add(new Cap{code=codes[i],name=labels[i],x=-123+slots[i]%4*36,y=28+slots[i]/4*24,w=i==0?72:36});}
 static bool pad(int code){return code==144||code>=96&&code<=111;}
 Bitmap board;
 void key(Graphics g,Cap k,Font f,Font small,StringFormat fmt,bool lights=true){
 var box=new Rectangle(k.x,k.y,k.w-1,23);
 g.FillRectangle(lights&&active[k.code]?cyan:white,box);g.DrawRectangle(Pens.Black,box);
 g.DrawString(k.name,k.name.Length>2?small:f,black,box,fmt);}
 void showFrame(Bitmap b){
 var dc=GetDC(IntPtr.Zero);var mem=CreateCompatibleDC(dc);var hb=b.GetHbitmap(Color.FromArgb(0));var old=SelectObject(mem,hb);
 try{Point pos=Location,z=Point.Empty;Size sz=b.Size;uint blend=0x01000000u|((uint)(alpha*255/100)<<16);if(!UpdateLayeredWindow(Handle,dc,ref pos,ref sz,mem,ref z,0,ref blend,2))throw new System.ComponentModel.Win32Exception();}
 finally{SelectObject(mem,old);DeleteObject(hb);DeleteDC(mem);ReleaseDC(IntPtr.Zero,dc);}}

 int width=560,target,mx=-233,my=62;Timer timer=new Timer{Interval=15};
 bool paused,dirty=true,blink;bool[] active=new bool[256],held=new bool[256];long[] until=new long[256],order=new long[256];long serial;
 System.Diagnostics.Stopwatch time=System.Diagnostics.Stopwatch.StartNew();
 Func<int,bool> pressed=k=>GetAsyncKeyState(k)<0;
 void check(int k,long now){
 bool down=!paused&&pressed(k);
 if(down&&!held[k]){order[k]=++serial;until[k]=now+95;dirty=true;}
 held[k]=down;bool on=down||(!paused&&until[k]>now);if(active[k]!=on){dirty=true;active[k]=on;}}
 void tick(){if(saveAt>=0&&time.ElapsedMilliseconds>=saveAt)savePrefs();update(time.ElapsedMilliseconds,Cursor.Position,SystemInformation.VirtualScreen,IdleMs());}
 void update(long now,Point pos,Rectangle bounds,uint idle=0){
 if(now/50!=frame){frame=now/50;dirty=true;}
 uint delay=(uint)minutes*60000;sleeping=delay>0&&idle>=delay&&!happy;
 float next=sleeping?Math.Min(1f,(idle-delay)/650f):0f;
 if(nap!=next){nap=next;dirty=true;}
 int x=paused?-233:-266+posTo(pos.X-bounds.Left,bounds.Width,66),y=paused?62:49+posTo(pos.Y-bounds.Top,bounds.Height,26);
 if(sleeping){x=-213;y=58;}bool b=now%5000>4840;
 if(x!=mx||y!=my||blink!=b)dirty=true;mx=x;my=y;blink=b;
 check(1,now);check(2,now);check(4,now);
 int best=0;
 foreach(var cap in layout){int k=cap.code;check(k,now);if(active[k]&&(best==0||held[k]&&!held[best]||held[k]==held[best]&&order[k]>order[best]))best=k;}
 if(target!=best)dirty=true;target=best;
 if(dirty){using(var bmp=draw(blink))showFrame(bmp);dirty=false;}}
 static int posTo(int p,int n,int span){return Math.Max(0,Math.Min(span,p*span/Math.Max(1,n-1)));}
 int alpha=100,minutes=3,wheelDelta;
 bool locked,tailOn=true,motion=true,petOn=true,scrollOn=true,testing;
 long saveAt=-1;
 string settings=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PetDesk_@ID@","settings-v1.txt");
 int limit(Rectangle a){return Math.Max(160,Math.Min(1280,Math.Min(a.Width,a.Height*5/3)));}
 void changed(){dirty=true;saveAt=time.ElapsedMilliseconds+400;}
 void savePrefs(){
 saveAt=-1;if(testing)return;
 try{
 System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(settings));
 System.IO.File.WriteAllText(settings,string.Join(",",new int[]{width,Left,Top,alpha,minutes,locked?1:0,tailOn?1:0,motion?1:0,petOn?1:0,scrollOn?1:0,TopMost?1:0,paused?1:0}));
 }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}}
 void loadPrefs(){
 try{
 if(!System.IO.File.Exists(settings))return;
 int[] v=Array.ConvertAll(System.IO.File.ReadAllText(settings).Split(','),int.Parse);
 if(v.Length!=12||v[0]<160||v[0]>1280||v[3]<30||v[3]>100||v[4]<0||v[4]>60)return;
 Rectangle a=Screen.FromPoint(new Point(v[1]+v[0]/2,v[2]+v[0]*3/10)).WorkingArea;
 width=Math.Min(limit(a),v[0]);Location=new Point(v[1],v[2]);alpha=v[3];minutes=v[4];locked=v[5]==1;tailOn=v[6]==1;motion=v[7]==1;petOn=v[8]==1;scrollOn=v[9]==1;TopMost=v[10]==1;paused=v[11]==1;fit(a);
 }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}catch(FormatException){}catch(OverflowException){}}
 Rectangle workArea(){return Screen.FromPoint(new Point(Left+width/2,Top+width*3/10)).WorkingArea;}
 void fit(Rectangle a){Left=Math.Max(a.Left,Math.Min(Left,a.Right-width));Top=Math.Max(a.Top,Math.Min(Top,a.Bottom-width*3/5));}
 void resizePet(int w,Point anchor){
 var a=workArea();w=Math.Max(160,Math.Min(limit(a),w));
 if(w==width)return;
 Location=new Point(Left+anchor.X*(width-w)/width,Top+anchor.Y*(width-w)/width);
 width=w;fit(a);changed();tick();}
 void sizeTo(int w){resizePet(w,new Point(width/2,width*3/10));}
 void corner(int n){
 var a=workArea();Location=new Point(n%2==0?a.Left+16:a.Right-width-16,n<2?a.Top+16:a.Bottom-width*3/5-16);fit(a);changed();}
 void chooseSize(){
 using(var d=new Form{Text="调整@NAME@的大小",FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,TopMost=true,MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false,ClientSize=new Size(342,154)}){
 var max=limit(workArea());var original=width;var pos=Location;
 var label=new Label{Text="宽度（像素）",AutoSize=true,Location=new Point(18,20)};
 var num=new NumericUpDown{Minimum=160,Maximum=max,Value=Math.Min(max,width),Location=new Point(144,16),Width=170};
 var slider=new TrackBar{Minimum=160,Maximum=max,Value=(int)num.Value,TickFrequency=80,SmallChange=1,LargeChange=20,Location=new Point(10,52),Width=320};
 var ok=new Button{Text="确定",DialogResult=DialogResult.OK,Location=new Point(148,108),Size=new Size(78,30)};
 var cancel=new Button{Text="取消",DialogResult=DialogResult.Cancel,Location=new Point(236,108),Size=new Size(78,30)};
 slider.ValueChanged+=delegate{num.Value=slider.Value;};
 num.ValueChanged+=delegate{slider.Value=(int)num.Value;sizeTo(slider.Value);};
 d.Controls.AddRange(new Control[]{label,num,slider,ok,cancel});d.AcceptButton=ok;d.CancelButton=cancel;
 if(d.ShowDialog(this)!=DialogResult.OK){sizeTo(original);Location=pos;changed();}}}
 ContextMenuStrip menu=new ContextMenuStrip();
 ToolStripMenuItem entry(ToolStripItemCollection list,string title,Action run,Func<bool> check=null){
 var item=new ToolStripMenuItem(title);list.Add(item);
 if(run!=null)item.Click+=delegate{run();changed();};
 if(check!=null)menu.Opening+=delegate{item.Checked=check();};return item;}
 void setupMenu(){
 ContextMenuStrip=menu;var root=menu.Items;
 var header=entry(root,"大小",null);var sz=header.DropDownItems;
 menu.Opening+=delegate{header.Text="大小    "+width+" × "+(width*3/5)+" px";};
 entry(sz,"自定义宽度…",()=>BeginInvoke(new Action(chooseSize)));
 entry(sz,"放大 20 px",()=>sizeTo(width+20));entry(sz,"缩小 20 px",()=>sizeTo(width-20));
 entry(sz,"滚轮缩放",()=>scrollOn=!scrollOn,()=>scrollOn);
 sz.Add(new ToolStripSeparator());
 foreach(int n in new[]{160,200,240,280,320,360,400,480,560,640,720,800,960,1120,1280}){
 int w=n;var item=entry(sz,w+" px"+(w==560?"  默认":""),()=>sizeTo(w),()=>width==w);
 menu.Opening+=delegate{item.Enabled=w<=limit(workArea());};}
 var opacity=entry(root,"透明度",null);menu.Opening+=delegate{opacity.Text="不透明度    "+alpha+"%";};
 for(int i=100;i>=30;i-=10){int n=i;entry(opacity.DropDownItems,n+"%",()=>alpha=n,()=>alpha==n);}
 var where=entry(root,"移动到屏幕角落",null).DropDownItems;
 string[] names={"左上角","右上角","左下角","右下角"};for(int i=0;i<4;i++){int n=i;entry(where,names[i],()=>corner(n));}
 entry(root,"锁定拖动",()=>locked=!locked,()=>locked);
 entry(root,"始终置顶",()=>TopMost=!TopMost,()=>TopMost);
 root.Add(new ToolStripSeparator());
 var actions=entry(root,"动作与互动",null).DropDownItems;
 entry(actions,"呼吸和抖耳",()=>motion=!motion,()=>motion);
 entry(actions,"显示摇摆尾巴",()=>tailOn=!tailOn,()=>tailOn);
 entry(actions,"摸头爱心",()=>petOn=!petOn,()=>petOn);
 var sleep=entry(root,"自动睡觉",null);menu.Opening+=delegate{sleep.Text="自动睡觉    "+(minutes==0?"关闭":minutes+" 分钟");};
 foreach(int i in new[]{1,3,5,10,15,30,60,0}){int n=i;entry(sleep.DropDownItems,n==0?"关闭":n+" 分钟",()=>minutes=n,()=>minutes==n);}
 entry(root,"暂停键鼠反应",()=>paused=!paused,()=>paused);
 root.Add(new ToolStripSeparator());
 entry(root,"恢复默认设置",delegate{alpha=100;minutes=3;locked=paused=false;scrollOn=tailOn=motion=petOn=TopMost=true;sizeTo(560);corner(3);});
 root.Add("退出@NAME@",null,delegate{Close();});
 MouseWheel+=(s,e)=>{if(!scrollOn||menu.Visible)return;wheelDelta+=e.Delta;int count=wheelDelta/120;wheelDelta%=120;if(count!=0)resizePet(width+count*20,e.Location);};}
 PetDesk(bool test=false){build();FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;Text="@NAME@";AutoScaleMode=AutoScaleMode.None;
 var area=Screen.PrimaryScreen.WorkingArea;Location=new Point(area.Right-width-24,area.Bottom-width*3/5-18);
 testing=test;if(!test)loadPrefs();setupMenu();
 Point grab=Point.Empty,start=Point.Empty;bool tracking=false,moved=false;
 MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){grab=e.Location;start=Cursor.Position;tracking=true;moved=false;Capture=true;}};
 MouseMove+=(s,e)=>{if(tracking){Point cur=Cursor.Position;if(Math.Abs(cur.X-start.X)>4||Math.Abs(cur.Y-start.Y)>4)moved=true;
 if(moved&&!locked)Location=new Point(cur.X-grab.X,cur.Y-grab.Y);}};
 MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Left&&tracking){
 if(!moved&&head(grab)){petAt=time.ElapsedMilliseconds;dirty=true;}
 tracking=false;Capture=false;if(moved&&!locked){fit(workArea());changed();}}};
 MouseCaptureChanged+=delegate{if(!Capture)tracking=false;};
 timer.Tick+=delegate{tick();};Shown+=delegate{tick();timer.Start();};FormClosed+=delegate{savePrefs();menu.Dispose();timer.Dispose();if(board!=null)board.Dispose();};}
 [STAThread]static int Main(string[] args){SetProcessDPIAware();Application.EnableVisualStyles();
 if(args.Length==1&&args[0]=="--verify-@ID@"){try{using(var p=new PetDesk(true)){p.Location=new Point(-20000,-20000);
 var bounds=new Rectangle(0,0,1000,1000);long t=0;
 foreach(var a in p.layout){p.pressed=k=>k==a.code;p.update(t+=120,Point.Empty,bounds);if(p.target!=a.code)return 2;}
 p.pressed=k=>k==162||k==67||k==1;p.update(t+=120,new Point(999,999),bounds);
 if(!p.active[162]||!p.active[67]||!p.active[1]||p.mx!=-200||p.my!=75)return 3;
 using(var b=p.draw(false))b.Save("work/combo.png");
 p.pressed=k=>false;p.update(t+=120,Point.Empty,bounds);if(p.target!=0||p.mx!=-266||p.my!=49)return 4;
 using(var b=p.draw(false))b.Save("work/rest.png");
 p.pressed=k=>k==87||k==2;p.update(t+=120,new Point(550,520),bounds);
 using(var b=p.draw(false))b.Save("work/new.png");
 p.pressed=k=>k==39;p.update(t+=120,Point.Empty,bounds);
 using(var b=p.draw(false))b.Save("work/end.png");
 p.pressed=k=>k==97;p.update(t+=120,Point.Empty,bounds);
 using(var b=p.draw(false))b.Save("work/pad.png");
 p.pressed=k=>false;p.update(t+=500,Point.Empty,bounds,179999);if(p.sleeping)return 6;
 p.update(t+=800,Point.Empty,bounds,180799);if(p.nap!=1)return 7;
 using(var b=p.draw(false))b.Save("work/sleep.png");
 p.pressed=k=>k==65;p.update(t+=50,Point.Empty,bounds);if(p.nap!=0||p.target!=65)return 8;
 if(!p.head(new Point(280,120))||p.head(new Point(280,245)))return 9;
 var click=new MouseEventArgs(MouseButtons.Left,1,280,120,0);p.OnMouseDown(click);p.OnMouseUp(click);if(p.petAt<0)return 12;p.petAt=t;p.pressed=k=>false;p.update(t+=550,new Point(480,550),bounds);if(!p.happy)return 10;
 using(var b=p.draw(false))b.Save("work/love.png");
 p.update(t+=1600,new Point(480,550),bounds);if(p.happy)return 11;
 using(var b=p.draw(false))b.Save("work/idle.png");
 long prev=p.frame;p.frame=63;using(var b=p.draw(false))b.Save("work/ears.png");p.frame=prev;
 if(model!="classic"){
 for(int z=0;z<20;z++){
 p.frame=z*9;
 using(var shot=p.draw(false)){
 for(int col=0;col<shot.Width;col+=2)if(shot.GetPixel(col,0).A!=0)return 21;
 for(int row=0;row<shot.Height;row+=2)if(shot.GetPixel(shot.Width-1,row).A!=0||shot.GetPixel(0,row).A!=0)return 22;
 }}
 p.frame=prev;}
 p.width=240;using(var b=p.draw(false))b.Save("work/small.png");p.width=560;
 p.Location=new Point(-20000,-20000);
 p.alpha=50;p.minutes=1;p.motion=false;p.tailOn=false;p.update(t+=2000,Point.Empty,bounds,62000);if(!p.sleeping)return 13;
 p.minutes=0;p.update(t+=50,Point.Empty,bounds,62000);if(p.sleeping)return 14;
 p.settings=System.IO.Path.GetFullPath("work/settings-test.txt");p.testing=false;p.savePrefs();p.alpha=100;p.minutes=3;p.loadPrefs();p.testing=true;
 if(p.alpha!=50||p.minutes!=0||p.motion||p.tailOn)return 15;
 p.Location=new Point(-20000,-20000);
 foreach(int w in new[]{160,317,560,800,1280}){p.width=w;p.dirty=true;p.update(t+=50,Point.Empty,bounds);if(p.board.Width!=w)return 16;}
 p.width=560;p.Location=new Point(100,100);p.alpha=30;
 p.OnMouseWheel(new MouseEventArgs(MouseButtons.None,0,250,100,120));if(p.width!=580)return 17;
 p.sizeTo(1);if(p.width!=160)return 18;p.sizeTo(2000);if(p.width!=p.limit(p.workArea()))return 19;
 p.sizeTo(560);Point start=p.Location;
 using(var timer=new Timer{Interval=80}){timer.Tick+=delegate{timer.Stop();foreach(Form f in Application.OpenForms){if(f==p)continue;foreach(Control c in f.Controls)if(c is NumericUpDown)((NumericUpDown)c).Value=325;f.DialogResult=DialogResult.Cancel;break;}};timer.Start();p.chooseSize();}
 if(p.width!=560||p.Location!=start)return 20;
 }return 0;}catch(Exception ex){System.IO.File.WriteAllText("work/error.txt",ex.ToString());return 1;}}
 using(var mutex=new System.Threading.Mutex(false,"PetDesk_@ID@Local")){bool acquired;try{acquired=mutex.WaitOne(0);}catch(System.Threading.AbandonedMutexException){acquired=true;}if(acquired)Application.Run(new PetDesk());}return 0;}
}
