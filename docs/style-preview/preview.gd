extends SceneTree
const W=600
const H=354
const DIR="res://"
const DIGITS=["111101101101111","010110010010111","111001111100111","111001111001111","101101111001001","111100111001111","111100111101111","111001010010010","111101111101111","111101111001111","001001010100100"]
var pivots=[
 [Vector2(218,400),Vector2(624,400),Vector2(1030,400),Vector2(187,799),Vector2(605,799),Vector2(997,799),Vector2(217,1151),Vector2(626,1151),Vector2(1045,1120)],
 [Vector2(245,394),Vector2(648,394),Vector2(1070,394),Vector2(241,811),Vector2(606,811),Vector2(1042,811),Vector2(225,1172),Vector2(619,1172),Vector2(1048,1112)]
]
var sprites=[[],[]]
var offsets=[[],[]]
var bg
func get_image(path):
 var im=Image.load_from_file(ProjectSettings.globalize_path(path))
 im.convert(Image.FORMAT_RGBA8)
 return im

func prep(s):
 var sheet=get_image(DIR+["Pixel","Chibi"][s]+".png")
 for j in 9:
  var x=[0,409,857][j%3]
  var y=[0,420,850][j/3]
  var r=Rect2i(x,y,[409,448,397][j%3],[420,430,404][j/3])
  if j==7: r.size.x=407
  if j==8: r.position.x=824; r.size.x=430
  var tile=sheet.get_region(r)
  var scale_factor=[[0.61,0.51],[0.57,0.42]][s][int(j>=6)]
  var sz=Vector2i((Vector2(r.size)*scale_factor).round())
  if s==0:
   tile.resize(roundi(sz.x/2.0),roundi(sz.y/2.0),Image.INTERPOLATE_LANCZOS)
   tile.resize(sz.x,sz.y,Image.INTERPOLATE_NEAREST)
  else:
   tile.resize(sz.x,sz.y,Image.INTERPOLATE_LANCZOS)
  sprites[s].append(tile)
  offsets[s].append(Vector2i(((pivots[s][j]-Vector2(r.position))*scale_factor).round()))
func put(dst,im,x,y):
 dst.blend_rect(im,Rect2i(Vector2i.ZERO,im.get_size()),Vector2i(roundi(x),roundi(y)))
func draw(dst,s,j,x,y):
 var o=offsets[s][j]
 put(dst,sprites[s][j],x-o.x,y-o.y)
func shadow(dst,x,y,w):
 for i in 11:
  var dx=roundi(w*sqrt(1-pow((i-5)/5.5,2)))
  dst.fill_rect(Rect2i(x-dx,y+i-5,2*dx,1),Color("0a1022"))
func sparkle(dst,x,y,n,color):
 x=roundi(x)
 y=roundi(y)
 if x<n or x>=W-n or y<n or y>=H-n: return
 dst.fill_rect(Rect2i(x-n,y,n*2+1,1),color)
 dst.fill_rect(Rect2i(x,y-n,1,n*2+1),color)
 if n>=3: dst.fill_rect(Rect2i(x-1,y-1,3,3),Color.WHITE)
func meter(dst,x,val,cap,tint):
 var y=311
 var w=126
 dst.fill_rect(Rect2i(x-65,y-2,130,20),Color("09101b"))
 dst.fill_rect(Rect2i(x-64,y-1,128,18),Color("8490a0"))
 dst.fill_rect(Rect2i(x-63,y,w,16),Color("0e1727"))
 var width=roundi(w*float(val)/cap)
 dst.fill_rect(Rect2i(x-63,y,width,16),tint)
 dst.fill_rect(Rect2i(x-63,y,width,2),tint.lightened(0.35))
 var label=str(val)+"/"+str(cap)
 for pass_id in 2:
  for i in label.length():
   var grid=DIGITS["0123456789/".find(label[i])]
   for k in 15:
    if grid[k]=="1":
     var a=x-4*label.length()+i*8+2*(k%3)+1
     var b=y+3+2*(k/3)
     dst.fill_rect(Rect2i(a-1+pass_id,b-1+pass_id,4-pass_id*2,4-pass_id*2),[Color("111622"),Color.WHITE][pass_id])
func render(s,t):
 var dst=bg.duplicate()
 var h=0
 var f=6
 var spirit=3
 var hx=165
 var fx=399
 var hy=287
 var fy=287
 if (t>=12 and t<=14) or (t>=84 and t<=86): h=1
 if t>=21 and t<38:
  h=2
  if t>=24: spirit=8
  if t>=26 and t<=30: f=7
  for k in 11:
   var u=fposmod((t-21)*0.067+k*0.179,1.0)
   var a=TAU*(k/11.0+u*0.16)
   sparkle(dst,fx+87*cos(a),fy-14-u*144+sin(a)*13,roundi(4*sin(u*PI)),Color("6afcff"))
 if t>=38 and t<53: spirit=8
 if t>=47 and t<53:
  h=3
  f=7
 if t>=53 and t<78:
  spirit=4
  h=3 if t<55 else 4 if t<60 else (5 if t<63 else 0)
  if t<=62: hx+=clampi((t-54)*11,0,27)
  elif t<68: hx+=roundi(27*(68-t)/6.0)
  var u=clampf((t-53)/11.0,0,1)
  if t<65:
   f=8
   fx+=roundi(78*(1-pow(1-u,2)))
   fy-=roundi(4*70*u*(1-u))
   for k in 12:
    var p=u-k/35.0
    if p>=0: sparkle(dst,fx-83-k*6,258-4*70*p*(1-p)+sin(k*3.4)*13,1+k%3,Color("93f5ff"))
  elif t<69:
   f=7
   fx+=78
  elif t<77:
   fx+=roundi(78*(77-t)/8.0)
   fy-=roundi(17*sin(PI*(t-69)/8.0))
 if t>=78: spirit=4
 shadow(dst,hx,288,77)
 shadow(dst,fx,288,45 if f==8 else 58)
 draw(dst,s,f,fx,fy)
 draw(dst,s,h,hx,hy)
 if t>=60 and t<=67:
  var cx=307+37*(t-59)
  var cy=175-5*(t-59)
  for j in 5: sparkle(dst,cx-j*12,cy+2*j,5-j,Color("c4fdff"))
 meter(dst,165,77,77,Color("be4355"))
 meter(dst,399,spirit,30,Color("18bbae"))
 return dst
func _initialize():
 bg=get_image("res://../../KirikoMod/images/actors/moonrise.png")
 bg.resize(W,H,Image.INTERPOLATE_LANCZOS)
 prep(0)
 prep(1)
 for t in 96:
  var both=Image.create(W*2+4,H,false,Image.FORMAT_RGBA8)
  both.fill(Color("141724"))
  for s in 2:
   var stage=render(s,t)
   both.blit_rect(stage,Rect2i(0,0,W,H),Vector2i((W+4)*s,0))
  if both.save_png(ProjectSettings.globalize_path("res://frame%03d.png"%t))!=OK:
   quit(1)
   return
 print("Rendered 96 frames")
 quit()
