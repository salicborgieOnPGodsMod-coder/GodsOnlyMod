local root = "C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/GodsOnlyMod"
local art = root .. "/ArtSource"

local bar = {
  outline = Color { r=31, g=43, b=62, a=255 },
  shadow = Color { r=64, g=88, b=112, a=255 },
  base = Color { r=126, g=153, b=166, a=255 },
  highlight = Color { r=199, g=220, b=217, a=255 },
  accent = Color { r=245, g=204, b=123, a=255 }
}

local ore = {
  outline = Color { r=30, g=25, b=49, a=255 },
  shadow = Color { r=61, g=48, b=91, a=255 },
  base = Color { r=116, g=76, b=147, a=255 },
  highlight = Color { r=116, g=209, b=202, a=255 },
  accent = Color { r=234, g=216, b=143, a=255 }
}

local function cell(image, gx, gy, color)
  assert(gx >= 0 and gy >= 0 and gx * 2 + 1 < image.width and gy * 2 + 1 < image.height, "2x2 cell outside canvas")
  local x, y = gx * 2, gy * 2
  image:drawPixel(x, y, color)
  image:drawPixel(x + 1, y, color)
  image:drawPixel(x, y + 1, color)
  image:drawPixel(x + 1, y + 1, color)
end

local function drawMap(image, rows, colorMap)
  for gy, row in ipairs(rows) do
	for gx = 1, #row do
	  local color = colorMap[string.sub(row, gx, gx)]
	  if color then cell(image, gx - 1, gy - 1, color) end
	end
  end
end

local function newSprite(width, height)
  app.command.NewFile { width=width, height=height, colorMode=ColorMode.RGB }
  local sprite = app.activeSprite
  assert(sprite ~= nil, "Aseprite did not create a sprite")
  local layers = {}
  local names = { "Outline", "Base", "Shadow", "Highlight", "Details" }
  layers[1] = sprite.layers[1]
  for i = 1, #names do
	if i > 1 then layers[i] = sprite:newLayer() end
	layers[i].name = names[i]
	layers[i].opacity = 255
  end
  return sprite, layers
end

local function frameImage(sprite, layer, frame, width, height)
  local cel = layer:cel(frame)
  if cel then return cel.image end
  local image = Image(width, height, ColorMode.RGB)
  sprite:newCel(layer, frame, image, Point(0, 0))
  return image
end

local barOutline = {
  "..........",
  "...XXXX...",
  "..XXXXXX..",
  ".XXXXXXXX.",
  "XXXXXXXXXX",
  "XXXXXXXXXX",
  ".XXXXXXXX.",
  "..XXXXXX..",
  "...XXXX...",
  ".........."
}

local barBase = {
  "..........",
  "..........",
  "..TTTT....",
  "..TTTTTT..",
  ".TTTTTTTT.",
  ".FFFFFRRR.",
  "..FFFFRR..",
  "...FFRR...",
  "..........",
  ".........."
}

local barShadow = {
  "..........",
  "..........",
  "..........",
  "..........",
  ".......S..",
  ".....SSS..",
  "....SSS...",
  "...SSS....",
  "..........",
  ".........."
}

local function drawBarFrame(sprite, layers, frame, phase)
  local outlineImage = frameImage(sprite, layers[1], frame, 20, 20)
  local baseImage = frameImage(sprite, layers[2], frame, 20, 20)
  local shadowImage = frameImage(sprite, layers[3], frame, 20, 20)
  local highlightImage = frameImage(sprite, layers[4], frame, 20, 20)
  local detailsImage = frameImage(sprite, layers[5], frame, 20, 20)

  drawMap(outlineImage, barOutline, { X=bar.outline })
  drawMap(baseImage, barBase, { T=bar.base, F=bar.base, R=bar.base })
  drawMap(shadowImage, barShadow, { S=bar.shadow })

  for step = 0, 3 do
	cell(shadowImage, 3 + step, 4 + step, bar.shadow)
  end
  cell(shadowImage, 5, 5, bar.shadow)
  cell(shadowImage, 6, 5, bar.shadow)
  cell(shadowImage, 5, 6, bar.shadow)

  cell(highlightImage, 3, 2, bar.highlight)
  cell(highlightImage, 4, 2, bar.highlight)
  cell(highlightImage, 2, 3, bar.highlight)
  cell(highlightImage, 1, 4, bar.highlight)
  cell(highlightImage, 2, 5, bar.highlight)
  cell(highlightImage, 3 + phase, 3, bar.accent)
  cell(highlightImage, 4 + phase, 2, bar.highlight)
  cell(highlightImage, 5 + phase, 3, bar.highlight)

  cell(detailsImage, 3, 6, bar.accent)
  cell(detailsImage, 4, 6, bar.highlight)
  cell(detailsImage, 5, 7, bar.accent)
  cell(detailsImage, 6, 6, bar.shadow)
  cell(detailsImage, 2 + phase, 2, bar.accent)
end

local function exportBar()
  local sprite, layers = newSprite(20, 20)
  local first = sprite.frames[1]
  first.duration = 0.12
  drawBarFrame(sprite, layers, first, 0)

  app.command.SaveFileCopyAs { filename=art .. "/MyModBar.png" }
  app.command.SaveFileCopyAs { filename=root .. "/Content/Items/UnhallowedBar.png" }

  for phase = 1, 3 do
	local frame = sprite:newEmptyFrame()
	frame.duration = 0.12
	drawBarFrame(sprite, layers, frame, phase)
  end

  app.command.SaveFileAs { filename=art .. "/MyModBar.aseprite" }
end

local oreOutline = {
  "..........",
  "...XXXX...",
  "..XXXXXX..",
  ".XXXXXXXX.",
  "XXXXXXXXXX",
  "XXXXXXXXXX",
  ".XXXXXXXX.",
  "..XXXXXX..",
  "...XXXX...",
  ".........."
}

local oreBase = {
  "..........",
  "...BBBB...",
  "..BBBBBB..",
  ".BBBBBBBB.",
  "BBBBBBBBBB",
  "BBBBBBBBBB",
  ".BBBBBBBB.",
  "..BBBBBB..",
  "...BBBB...",
  ".........."
}

local function drawOreFrame(sprite, layers, frame, phase)
  local outlineImage = frameImage(sprite, layers[1], frame, 20, 20)
  local baseImage = frameImage(sprite, layers[2], frame, 20, 20)
  local shadowImage = frameImage(sprite, layers[3], frame, 20, 20)
  local highlightImage = frameImage(sprite, layers[4], frame, 20, 20)
  local detailsImage = frameImage(sprite, layers[5], frame, 20, 20)

  drawMap(outlineImage, oreOutline, { X=ore.outline })
  drawMap(baseImage, oreBase, { B=ore.base })
  for gx, gy in ipairs({ 1, 2, 3, 4, 5, 6, 7, 8 }) do
	cell(shadowImage, gx, 5, ore.shadow)
  end
  cell(shadowImage, 6, 6, ore.shadow)
  cell(shadowImage, 7, 6, ore.shadow)
  cell(shadowImage, 5, 7, ore.shadow)

  cell(highlightImage, 3, 2, ore.highlight)
  cell(highlightImage, 4, 3, ore.highlight)
  cell(highlightImage, 5, 4, ore.highlight)
  cell(highlightImage, 6, 3, ore.highlight)
  cell(highlightImage, 3 + phase, 3, ore.accent)

  cell(detailsImage, 2, 5, ore.accent)
  cell(detailsImage, 3, 6, ore.highlight)
  cell(detailsImage, 6, 5, ore.accent)
  cell(detailsImage, 7, 4, ore.highlight)
end

local function exportOre()
  local sprite, layers = newSprite(20, 20)
  local first = sprite.frames[1]
  first.duration = 0.16
  drawOreFrame(sprite, layers, first, 0)

  app.command.SaveFileCopyAs { filename=art .. "/MyModOre.png" }
  app.command.SaveFileCopyAs { filename=root .. "/Content/Items/UnhallowedOre.png" }

  for phase = 1, 3 do
	local frame = sprite:newEmptyFrame()
	frame.duration = 0.16
	drawOreFrame(sprite, layers, frame, phase)
  end

  app.command.SaveFileAs { filename=art .. "/MyModOre.aseprite" }
end

exportBar()
exportOre()
