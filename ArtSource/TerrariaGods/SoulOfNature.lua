local root = "C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/TerrariaGods"
local output = root .. "/ArtSource/SoulOfNature.aseprite"

local palette = {
  outline = Color { r=13, g=34, b=24, a=255 },
  shadow = Color { r=30, g=89, b=46, a=255 },
  deep = Color { r=44, g=132, b=59, a=255 },
  base = Color { r=74, g=181, b=75, a=255 },
  light = Color { r=127, g=222, b=94, a=255 },
  glow = Color { r=196, g=255, b=144, a=255 },
  mint = Color { r=126, g=238, b=177, a=255 }
}

local function cell(image, gx, gy, color)
  for x = 0, 1 do
	for y = 0, 1 do
	  image:drawPixel(gx * 2 + x, gy * 2 + y, color)
	end
  end
end

local function frameImage(sprite, layer, frame)
  local cel = layer:cel(frame)
  if cel then return cel.image end
  local image = Image(32, 32, ColorMode.RGB)
  sprite:newCel(layer, frame, image, Point(0, 0))
  return image
end

local function drawFrame(sprite, layer, frame, phase)
  local image = frameImage(sprite, layer, frame)
  local center = 7.5

  for gy = 0, 15 do
	for gx = 0, 15 do
	  local dx, dy = gx - center, gy - center
	  local distance = dx * dx + dy * dy
	  if distance <= 52 then
		local color = palette.outline
		if distance <= 40 then
		  color = palette.shadow
		  if distance <= 30 then color = palette.deep end
		  if distance <= 21 then color = palette.base end
		  if distance <= 11 then color = palette.light end
		end
		if gy > 9 and distance < 35 then color = palette.deep end
		cell(image, gx, gy, color)
	  end
	end
  end

  cell(image, 7, 1, palette.deep)
  cell(image, 8, 1, palette.deep)
  cell(image, 6, 2, palette.base)
  cell(image, 7, 2, palette.light)
  cell(image, 8, 2, palette.light)
  cell(image, 9, 2, palette.base)
  cell(image, 7, 3, palette.light)
  cell(image, 8, 3, palette.glow)

  cell(image, 7, 5, palette.glow)
  cell(image, 8, 5, palette.light)
  cell(image, 6, 6, palette.light)
  cell(image, 7, 6, palette.glow)
  cell(image, 8, 6, palette.glow)
  cell(image, 9, 6, palette.light)
  cell(image, 7, 7, palette.glow)
  cell(image, 8, 7, palette.glow)
  cell(image, 7, 8, palette.mint)
  cell(image, 8, 8, palette.light)
  cell(image, 7, 9, palette.base)
  cell(image, 8, 9, palette.light)
  cell(image, 7, 10, palette.deep)
  cell(image, 8, 10, palette.base)

  local shimmerX = 4 + phase * 2
  cell(image, shimmerX, 4, palette.glow)
  cell(image, shimmerX + 1, 4, palette.light)
  cell(image, 10 - phase, 10, palette.mint)
end

app.command.NewFile { width=32, height=32, colorMode=ColorMode.RGB }
local sprite = app.activeSprite
assert(sprite ~= nil, "Aseprite did not create the Soul of Nature sprite")
local layer = sprite.layers[1]
layer.name = "Living Verdure"

local frame = sprite.frames[1]
frame.duration = 0.12
drawFrame(sprite, layer, frame, 0)

for phase = 1, 3 do
  frame = sprite:newEmptyFrame()
  frame.duration = 0.12
  drawFrame(sprite, layer, frame, phase)
end

app.command.SaveFileAs { filename=output }
