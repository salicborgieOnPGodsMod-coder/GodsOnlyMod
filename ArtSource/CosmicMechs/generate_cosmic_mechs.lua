local root = "C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/GodsOnlyMod"
local art = root .. "/ArtSource/CosmicMechs"
local texture = root .. "/Content/NPCs/CosmicMechs"
local names = { "Fr2Tumiriz", "Ds6Tomiris", "Zx8Thumatoz", "Va7Thariz" }
local layers = { "Cosmic_Halo_Back", "Chassis_Outline", "Armor_Base", "Mechanical_Shadows", "Bevel_Highlights", "Cables_And_Details", "Cosmic_Core_Glow" }
local motion = { 0, -1, -2, -1, 1, 0 }
local spread = { 0, 1, 2, 1, -1, 0 }
local ramps = {
  { Color{r=12,g=8,b=22,a=255}, Color{r=36,g=20,b=48,a=255}, Color{r=76,g=36,b=58,a=255}, Color{r=146,g=48,b=66,a=255}, Color{r=226,g=72,b=82,a=255}, Color{r=255,g=138,b=126,a=255}, Color{r=255,g=218,b=174,a=255} },
  { Color{r=9,g=18,b=24,a=255}, Color{r=23,g=42,b=43,a=255}, Color{r=34,g=82,b=60,a=255}, Color{r=54,g=133,b=77,a=255}, Color{r=84,g=190,b=99,a=255}, Color{r=158,g=232,b=133,a=255}, Color{r=218,g=255,b=176,a=255} },
  { Color{r=8,g=10,b=27,a=255}, Color{r=24,g=28,b=58,a=255}, Color{r=39,g=56,b=104,a=255}, Color{r=58,g=88,b=157,a=255}, Color{r=91,g=137,b=208,a=255}, Color{r=157,g=204,b=246,a=255}, Color{r=225,g=245,b=255,a=255} },
  { Color{r=12,g=9,b=22,a=255}, Color{r=32,g=24,b=45,a=255}, Color{r=56,g=48,b=72,a=255}, Color{r=91,g=86,b=120,a=255}, Color{r=142,g=142,b=172,a=255}, Color{r=207,g=214,b=220,a=255}, Color{r=255,g=242,b=212,a=255} }
}
local glow = {
  Color{r=255,g=76,b=92,a=255}, Color{r=118,g=255,b=130,a=255},
  Color{r=92,g=190,b=255,a=255}, Color{r=255,g=194,b=80,a=255}
}

local function cell(img,x,y,c)
  local px,py=x*2,y*2
  if px>=0 and py>=0 and px+1<img.width and py+1<img.height then
	img:drawPixel(px,py,c); img:drawPixel(px+1,py,c)
	img:drawPixel(px,py+1,c); img:drawPixel(px+1,py+1,c)
  end
end
local function line(img,x1,y1,x2,y2,c)
  local dx,dy=math.abs(x2-x1),math.abs(y2-y1)
  local sx,sy=x1<x2 and 1 or -1,y1<y2 and 1 or -1
  local err=dx-dy
  while true do
	cell(img,x1,y1,c)
	if x1==x2 and y1==y2 then break end
	local e=err*2
	if e>-dy then err,x1=err-dy,x1+sx end
	if e<dx then err,y1=err+dx,y1+sy end
  end
end
local function disk(img,cx,cy,rx,ry,c,inner)
  for y=math.max(0,cy-ry),math.min(119,cy+ry) do
	for x=math.max(0,cx-rx),math.min(109,cx+rx) do
	  local d=((x-cx)/rx)^2+((y-cy)/ry)^2
	  if d<=1 and (not inner or d>=inner) then cell(img,x,y,c) end
	end
  end
end
local function shape(img,kind,p,phase,shade)
  local y=45+phase
  if kind==1 then
	disk(img,55,y,26,25,shade[1]); disk(img,55,y,22,21,shade[2]); disk(img,55,y,17,16,shade[3]); disk(img,55,y,12,11,shade[4]);
	line(img,35,y-13,25,y-22,shade[2]); line(img,75,y-13,85,y-22,shade[2]);
	line(img,31,y+12,22,y+23,shade[2]); line(img,79,y+12,88,y+23,shade[2]);
	line(img,39,y+23,36,y+36,shade[1]); line(img,71,y+23,74,y+36,shade[1])
  elseif kind==2 then
	disk(img,55,y,25,23,shade[1]); disk(img,55,y,20,19,shade[2]); disk(img,55,y,15,14,shade[3]); disk(img,55,y,10,9,shade[4]);
	line(img,36,y-14,29,y-29,shade[2]); line(img,74,y-14,81,y-29,shade[2]);
	line(img,34,y+10,23,y+17,shade[2]); line(img,76,y+10,87,y+17,shade[2]);
	line(img,42,y+23,36,y+35,shade[1]); line(img,68,y+23,74,y+35,shade[1])
  elseif kind==3 then
	for i=0,17 do
	  local x=18+i*4
	  local cy=52+math.floor(math.sin((i+phase*0.8)*0.38)*18)
	  local r=10-math.floor(i/4)
	  disk(img,x,cy,math.max(4,r+2),math.max(4,r+1),shade[1])
	  disk(img,x,cy,math.max(3,r),math.max(3,r-1),i%2==0 and shade[3] or shade[2])
	  if i%2==0 then line(img,x,cy-3,x+2,cy+3,shade[4]) end
	end
	disk(img,87,52+math.floor(math.sin((17+phase*0.8)*0.38)*18),12,9,shade[1])
	disk(img,87,52+math.floor(math.sin((17+phase*0.8)*0.38)*18),8,6,shade[3])
  else
	disk(img,55,y,19,25,shade[1]); disk(img,55,y,15,21,shade[2]); disk(img,55,y,11,15,shade[3])
	disk(img,55,y-20,14,10,shade[1]); disk(img,55,y-20,10,7,shade[3])
	for i=0,2 do
	  local gy=34+i*14
	  disk(img,19,gy+phase,7,5,shade[1]); disk(img,19,gy+phase,5,3,shade[3])
	  disk(img,91,gy-phase,7,5,shade[1]); disk(img,91,gy-phase,5,3,shade[3])
	  line(img,25,gy+phase,39,gy+phase,shade[2]); line(img,85,gy-phase,71,gy-phase,shade[2])
	end
	for i=0,1 do
	  local by=56+i*21
	  line(img,38,by+phase,29,by+8+phase,shade[1]); line(img,29,by+8+phase,23,by+15+phase,shade[2])
	  line(img,72,by+phase,81,by+8+phase,shade[1]); line(img,81,by+8+phase,87,by+15+phase,shade[2])
	end
  end
end
local function drawPass(img,kind,pass,frame,p)
  local phase=motion[frame]
  if pass==1 then
	disk(img,55,45+phase,33+spread[frame],30,p[1],0.78)
	for i=1,12 do cell(img,(i*17+frame*3)%108,(i*23+frame*2)%116,p[2]) end
  elseif pass==2 then
	shape(img,kind,p,phase,p)
  elseif pass==3 then
	shape(img,kind,p,phase,{p[1],p[3],p[4],p[5],p[6],p[7]})
  elseif pass==4 then
	if kind==1 or kind==2 then disk(img,55,45+phase,14,14,p[2],0.50)
	elseif kind==4 then disk(img,55,45+phase,12,18,p[2],0.48)
	else for x=25,82,8 do cell(img,x,55+phase,p[2]) end end
  elseif pass==5 then
	if kind==1 or kind==2 then line(img,40,34+phase,48,27+phase,p[6]); line(img,70,34+phase,62,27+phase,p[6])
	elseif kind==4 then line(img,44,31+phase,50,27+phase,p[6]); line(img,66,31+phase,60,27+phase,p[6])
	else for i=0,4 do cell(img,32+i*8,44+phase,p[6]) end end
  elseif pass==6 then
	line(img,46,43+phase,51,48+phase,p[2]); line(img,64,43+phase,59,48+phase,p[2])
	if kind==4 then line(img,47,63+phase,55,69+phase,p[2]); line(img,63,63+phase,55,69+phase,p[2]) end
  else
	local g=glow[kind]
	if kind==1 or kind==2 then
	  disk(img,55,45+phase,8,7,g); disk(img,55,45+phase,3,3,p[7])
	  line(img,46,45+phase,64,45+phase,g)
	elseif kind==3 then
	  disk(img,88,52+phase,5,4,g); disk(img,88,52+phase,2,2,p[7])
	  for i=2,14,4 do cell(img,18+i*4,52+math.floor(math.sin((i+phase)*0.38)*18),g) end
	else
	  disk(img,55,45+phase,7,9,g); disk(img,55,45+phase,3,4,p[7])
	  for i=0,2 do cell(img,19,34+i*14+phase,g); cell(img,91,34+i*14-phase,g) end
	  cell(img,39,68+phase,g); cell(img,71,68+phase,g)
	end
  end
end
local function makeHead(name,kind)
  app.command.NewFile{width=56,height=56,colorMode=ColorMode.RGB}
  local sprite=app.activeSprite
  local image=Image(56,56,ColorMode.RGB)
  sprite:newCel(sprite.layers[1],sprite.frames[1],image,Point(0,0))
  local p=ramps[kind]
  local cx,cy=13,13
  for y=0,27 do
    for x=0,27 do
      local d=((x-cx)/11)^2+((y-cy)/11)^2
      local c
      if d<=1 then
        c=d>0.8 and p[1] or d>0.56 and p[3] or d>0.3 and p[5] or glow[kind]
        if kind<=2 and ((x-cx)^2+(y-cy)^2<10) then c=p[7] end
        for ox=0,1 do for oy=0,1 do image:drawPixel(x*2+ox,y*2+oy,c) end end
      end
    end
  end
  app.command.SaveFileAs{filename=texture.."/"..name.."_Head.png"}
end

local function make(name,kind)
  app.command.NewFile{width=220,height=240,colorMode=ColorMode.RGB}
  local s=app.activeSprite
  assert(s,"Could not create sprite "..name)
  local ls={s.layers[1]}; ls[1].name=layers[1]
  for i=2,#layers do ls[i]=s:newLayer(); ls[i].name=layers[i] end
  local p=ramps[kind]
  for f=1,6 do
	local frame=f==1 and s.frames[1] or s:newEmptyFrame()
	frame.duration=0.12
	for k=1,#ls do
	  local image=Image(220,240,ColorMode.RGB)
	  s:newCel(ls[k],frame,image,Point(0,0))
	  drawPass(image,kind,k,f,p)
	end
  end
  app.command.SaveFileAs{filename=art.."/"..name..".aseprite"}
  app.command.ExportSpriteSheet{
    ui=false,
    askOverwrite=false,
    type=SpriteSheetType.VERTICAL,
    columns=1,
    textureFilename=texture.."/"..name..".png"
  }
end
local function makeSimpleTexture(path,kind,mode)
  app.command.NewFile{width=64,height=64,colorMode=ColorMode.RGB}
  local sprite=app.activeSprite
  local image=Image(64,64,ColorMode.RGB)
  sprite:newCel(sprite.layers[1],sprite.frames[1],image,Point(0,0))
  local p=ramps[kind]
  for y=0,31 do
    for x=0,31 do
      local dx,dy=x-15.5,y-15.5
      local inside
      if mode==1 then
        local center=15.5+math.sin(x*0.34)*3
        local radius=10-math.floor(math.abs(x-15.5)/4)
        inside=math.abs(y-center)<=radius
      else
        inside=dx*dx+dy*dy<=150 and (math.abs(dx)>4 or math.abs(dy)>4)
        if math.abs(dx)<=3 and math.abs(dy)<=3 then inside=true end
      end
      if inside then
        local d=(dx*dx+dy*dy)/500
        local c=d>0.72 and p[1] or d>0.4 and p[3] or d>0.18 and p[5] or (mode==1 and p[6] or glow[kind])
        for ox=0,1 do for oy=0,1 do image:drawPixel(x*2+ox,y*2+oy,c) end end
      end
    end
  end
  app.command.SaveFileAs{filename=path}
end

for i,name in ipairs(names) do
  make(name,i)
  makeHead(name,i)
end
makeSimpleTexture(texture.."/Zx8Thumatoz_Body.png",3,1)
makeSimpleTexture(texture.."/Zx8Thumatoz_Tail.png",3,2)
local itemTexture="C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/GodsOnlyMod/Content/Items/CosmicMechs/"
makeSimpleTexture(itemTexture.."TumirizSigil.png",1,2)
makeSimpleTexture(itemTexture.."TomirisSigil.png",2,2)
makeSimpleTexture(itemTexture.."ThumatozSigil.png",3,1)
makeSimpleTexture(itemTexture.."TharizSigil.png",4,2)
