local root = "C:\\Users\\DepEd\\Documents\\My Games\\Terraria\\tModLoader\\ModSources\\GodsOnlyMod"
local art = root .. "\\ArtSource"
local npc = root .. "\\Content\\NPCs"

local palettes = {
  void = {
	ink = Color { r=18, g=16, b=36, a=255 },
	deep = Color { r=38, g=27, b=67, a=255 },
	shadow = Color { r=62, g=42, b=100, a=255 },
	base = Color { r=105, g=72, b=148, a=255 },
	light = Color { r=158, g=119, b=194, a=255 },
	shine = Color { r=218, g=190, b=248, a=255 },
	cyan = Color { r=78, g=218, b=232, a=255 },
	pink = Color { r=246, g=111, b=220, a=255 },
	tooth = Color { r=230, g=224, b=248, a=255 }
  },
  brood = {
	ink = Color { r=15, g=25, b=38, a=255 },
	deep = Color { r=24, g=47, b=71, a=255 },
	shadow = Color { r=35, g=78, b=103, a=255 },
	base = Color { r=48, g=123, b=143, a=255 },
	light = Color { r=84, g=177, b=174, a=255 },
	shine = Color { r=155, g=226, b=213, a=255 },
	cyan = Color { r=93, g=247, b=225, a=255 },
	pink = Color { r=211, g=118, b=218, a=255 },
	tooth = Color { r=209, g=239, b=229, a=255 }
  }
}

local names = { "Outline", "Armor", "Shadow", "Highlights", "Glow", "Details" }

local function cell(image, x, y, color, gridWidth, gridHeight, offsetY)
  if x < 0 or y < 0 or x >= gridWidth or y >= gridHeight then return end
  local px = x * 2
  local py = (y + (offsetY or 0)) * 2
  image:drawPixel(px, py, color)
  image:drawPixel(px + 1, py, color)
  image:drawPixel(px, py + 1, color)
  image:drawPixel(px + 1, py + 1, color)
end

local function scaledPoint(point, gridWidth, gridHeight)
  return {
	math.floor(point[1] * (gridWidth - 1) / 47 + 0.5),
	math.floor(point[2] * (gridHeight - 1) / 47 + 0.5)
  }
end

local function drawLine(image, x0, y0, x1, y1, color, gridWidth, gridHeight, offsetY)
  local a = scaledPoint({ x0, y0 }, gridWidth, gridHeight)
  local b = scaledPoint({ x1, y1 }, gridWidth, gridHeight)
  x0, y0, x1, y1 = a[1], a[2], b[1], b[2]
  local dx, sx = math.abs(x1 - x0), x0 < x1 and 1 or -1
  local dy, sy = -math.abs(y1 - y0), y0 < y1 and 1 or -1
  local err = dx + dy
  while true do
	cell(image, x0, y0, color, gridWidth, gridHeight, offsetY)
	if x0 == x1 and y0 == y1 then break end
	local twice = 2 * err
	if twice >= dy then err = err + dy; x0 = x0 + sx end
	if twice <= dx then err = err + dx; y0 = y0 + sy end
  end
end

local function pointInside(x, y, points)
  local inside = false
  local j = #points
  for i = 1, #points do
	local xi, yi = points[i][1], points[i][2]
	local xj, yj = points[j][1], points[j][2]
	if ((yi > y) ~= (yj > y)) and (x < (xj - xi) * (y - yi) / ((yj - yi) == 0 and 0.0001 or (yj - yi)) + xi) then
	  inside = not inside
	end
	j = i
  end
  return inside
end

local function fillPolygon(image, points, color, gridWidth, gridHeight, offsetY)
  local scaled = {}
  for i = 1, #points do scaled[i] = scaledPoint(points[i], gridWidth, gridHeight) end
  local minX, maxX, minY, maxY = gridWidth, 0, gridHeight, 0
  for i = 1, #scaled do
	minX, maxX = math.min(minX, scaled[i][1]), math.max(maxX, scaled[i][1])
	minY, maxY = math.min(minY, scaled[i][2]), math.max(maxY, scaled[i][2])
  end
  for y = minY, maxY do
	for x = minX, maxX do
	  if pointInside(x + 0.5, y + 0.5, scaled) then
		cell(image, x, y, color, gridWidth, gridHeight, offsetY)
	  end
	end
  end
end

local function ellipse(image, cx, cy, rx, ry, color, gridWidth, gridHeight, offsetY, outlineOnly)
  local center = scaledPoint({ cx, cy }, gridWidth, gridHeight)
  local edge = scaledPoint({ cx + rx, cy + ry }, gridWidth, gridHeight)
  local radiusX = math.max(1, math.abs(edge[1] - center[1]))
  local radiusY = math.max(1, math.abs(edge[2] - center[2]))
  for y = math.max(0, center[2] - radiusY), math.min(gridHeight - 1, center[2] + radiusY) do
	for x = math.max(0, center[1] - radiusX), math.min(gridWidth - 1, center[1] + radiusX) do
	  local dx = (x - center[1]) / radiusX
	  local dy = (y - center[2]) / radiusY
	  local d = dx * dx + dy * dy
	  if d <= 1 and (not outlineOnly or d >= 0.50) then
		cell(image, x, y, color, gridWidth, gridHeight, offsetY)
	  end
	end
  end
end

local silhouette = {
  {2,23},{4,18},{8,14},{12,11},{17,9},{20,5},{22,11},{26,8},{29,6},{31,11},
  {35,10},{38,13},{43,15},{46,19},{47,23},{45,26},{42,28},{39,29},{36,33},
  {32,35},{29,39},{23,41},{17,39},{12,37},{9,34},{7,30},{4,28},{2,26}
}

local armorShape = {
  {4,23},{6,18},{9,15},{13,12},{18,11},{21,8},{23,13},{27,10},{29,9},{32,13},
  {36,12},{39,15},{43,17},{45,20},{45,23},{43,25},{40,27},{37,28},{34,32},
  {31,34},{28,37},{23,39},{18,37},{13,35},{10,33},{8,29},{5,27},{4,25}
}

local function drawHorn(layers, points, palette, gridWidth, gridHeight, p2)
  fillPolygon(layers[1], points, palette.ink, gridWidth, gridHeight)
  fillPolygon(layers[2], points, p2 and palette.shadow or palette.deep, gridWidth, gridHeight)
  drawLine(layers[4], points[1][1], points[1][2], points[2][1], points[2][2], palette.light, gridWidth, gridHeight)
end

local function drawHead(layers, gridWidth, gridHeight, palette, p2, compact, offsetY)
  fillPolygon(layers[1], silhouette, palette.ink, gridWidth, gridHeight, offsetY)
  fillPolygon(layers[2], armorShape, palette.base, gridWidth, gridHeight, offsetY)

  local upperPlate = {{10,19},{14,14},{20,12},{24,14},{27,18},{24,21},{17,21},{12,23}}
  local crownPlate = {{19,13},{23,11},{27,12},{30,15},{28,18},{24,17},{21,18}}
  local jaw = {{12,27},{18,29},{25,29},{31,27},{36,27},{33,32},{28,36},{22,37},{16,35},{12,32}}
  fillPolygon(layers[3], jaw, palette.shadow, gridWidth, gridHeight, offsetY)
  fillPolygon(layers[2], upperPlate, palette.light, gridWidth, gridHeight, offsetY)
  fillPolygon(layers[2], crownPlate, palette.light, gridWidth, gridHeight, offsetY)

  drawLine(layers[4], 10,18,14,14,palette.shine,gridWidth,gridHeight,offsetY)
  drawLine(layers[4], 14,14,19,12,palette.shine,gridWidth,gridHeight,offsetY)
  drawLine(layers[4], 23,12,27,13,palette.shine,gridWidth,gridHeight,offsetY)
  drawLine(layers[4], 31,13,35,13,palette.light,gridWidth,gridHeight,offsetY)
  drawLine(layers[3], 12,31,18,35,palette.deep,gridWidth,gridHeight,offsetY)
  drawLine(layers[3], 20,36,26,37,palette.deep,gridWidth,gridHeight,offsetY)

  drawHorn(layers, {{15,13},{18,4},{21,14}}, palette, gridWidth, gridHeight, p2)
  drawHorn(layers, {{25,12},{29,3},{32,13}}, palette, gridWidth, gridHeight, p2)
  if p2 then
	drawHorn(layers, {{34,14},{39,7},{40,17}}, palette, gridWidth, gridHeight, true)
	drawHorn(layers, {{8,19},{4,12},{13,16}}, palette, gridWidth, gridHeight, true)
  end

  ellipse(layers[1], 35, 19, 4, 3, palette.ink, gridWidth, gridHeight, offsetY)
  ellipse(layers[2], 35, 19, 3, 2, p2 and palette.pink or palette.cyan, gridWidth, gridHeight, offsetY)
  ellipse(layers[5], 35, 19, 2, 1, palette.shine, gridWidth, gridHeight, offsetY)
  cell(layers[6], scaledPoint({35,19},gridWidth,gridHeight)[1], scaledPoint({35,19},gridWidth,gridHeight)[2], palette.tooth, gridWidth, gridHeight, offsetY)

  drawLine(layers[3], 37,25,44,23,palette.ink,gridWidth,gridHeight,offsetY)
  drawLine(layers[3], 37,26,43,25,palette.deep,gridWidth,gridHeight,offsetY)
  drawLine(layers[4], 39,23,42,23,palette.shine,gridWidth,gridHeight,offsetY)
  drawLine(layers[6], 39,24,40,26,palette.tooth,gridWidth,gridHeight,offsetY)
  drawLine(layers[6], 43,23,44,25,palette.tooth,gridWidth,gridHeight,offsetY)

  if not compact then
	for _, x in ipairs({13,18,23,28}) do
	  drawLine(layers[3], x,23, x + 1,29, palette.deep, gridWidth, gridHeight, offsetY)
	  drawLine(layers[4], x - 1,20, x,24, palette.light, gridWidth, gridHeight, offsetY)
	end
	drawLine(layers[6], 13,27,15,28,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 17,31,19,32,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 24,32,26,31,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 29,27,31,26,palette.cyan,gridWidth,gridHeight,offsetY)
  end

  if p2 then
	drawLine(layers[6], 16,17,19,20,palette.pink,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 19,20,17,25,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 28,18,31,21,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 31,21,29,25,palette.pink,gridWidth,gridHeight,offsetY)
	drawLine(layers[5], 33,18,37,18,palette.pink,gridWidth,gridHeight,offsetY)
	drawLine(layers[5], 37,20,40,20,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[4], 9,17,12,15,palette.cyan,gridWidth,gridHeight,offsetY)
  else
	drawLine(layers[6], 15,17,18,18,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 20,15,22,17,palette.cyan,gridWidth,gridHeight,offsetY)
	drawLine(layers[6], 25,16,27,18,palette.cyan,gridWidth,gridHeight,offsetY)
  end
end

local function drawBodySegment(layers, gridWidth, gridHeight, yOffset, alternate)
  ellipse(layers[1], 24, 24, 21, 14, palettes.void.ink, gridWidth, gridHeight, yOffset)
  ellipse(layers[2], 24, 24, 19, 12, palettes.void.base, gridWidth, gridHeight, yOffset)
  ellipse(layers[3], 24, 28, 17, 8, palettes.void.shadow, gridWidth, gridHeight, yOffset)
  ellipse(layers[4], 22, 17, 15, 5, palettes.void.light, gridWidth, gridHeight, yOffset)
  ellipse(layers[5], 24, 23, alternate and 5 or 4, 2, alternate and palettes.void.pink or palettes.void.cyan, gridWidth, gridHeight, yOffset)
  for _, x in ipairs({13,19,25,31,37,43,49,55,61,67,73,79,85}) do
	local logicalX = math.floor(x * 47 / 95 + 0.5)
	drawLine(layers[3], logicalX, 14, logicalX - 1, 34, palettes.void.deep, gridWidth, gridHeight, yOffset)
	drawLine(layers[4], logicalX - 1, 15, logicalX - 2, 22, palettes.void.shine, gridWidth, gridHeight, yOffset)
  end
  drawLine(layers[6], 18,18,25,17,palettes.void.shine,gridWidth,gridHeight,yOffset)
  drawLine(layers[6], 27,18,30,19,palettes.void.cyan,gridWidth,gridHeight,yOffset)
end

local function drawBodyTexture(layers)
  drawBodySegment(layers, 32, 32, 0, false)
  drawBodySegment(layers, 32, 32, 32, true)
end

local function drawTailSegment(layers, gridWidth, gridHeight, yOffset, alternate)
  local shape = {{3,22},{7,15},{14,11},{22,10},{30,15},{34,22},{30,29},{22,34},{14,33},{7,29}}
  local inner = {{6,22},{9,16},{15,13},{22,13},{28,17},{31,22},{28,27},{22,31},{15,30},{9,27}}
  fillPolygon(layers[1], shape, palettes.void.ink, gridWidth, gridHeight, yOffset)
  fillPolygon(layers[2], inner, palettes.void.base, gridWidth, gridHeight, yOffset)
  fillPolygon(layers[3], {{10,25},{17,27},{24,27},{29,24},{27,29},{22,32},{15,30}}, palettes.void.shadow, gridWidth, gridHeight, yOffset)
  drawLine(layers[4], 10,17,16,14,palettes.void.shine,gridWidth,gridHeight,yOffset)
  drawLine(layers[4], 17,14,23,14,palettes.void.light,gridWidth,gridHeight,yOffset)
  drawLine(layers[3], 17,17,17,28,palettes.void.deep,gridWidth,gridHeight,yOffset)
  drawLine(layers[3], 23,16,23,29,palettes.void.deep,gridWidth,gridHeight,yOffset)
  ellipse(layers[5], 21, 22, alternate and 5 or 4, 2, alternate and palettes.void.pink or palettes.void.cyan, gridWidth, gridHeight, yOffset)
  drawLine(layers[6], 28,21,31,21,palettes.void.cyan,gridWidth,gridHeight,yOffset)
end

local function drawTailTexture(layers)
  drawTailSegment(layers, 32, 32, 0, false)
  drawTailSegment(layers, 32, 32, 32, true)
end

local function exportAsset(name, width, height, outputName, draw)
  app.command.NewFile { width=width, height=height, colorMode=ColorMode.RGB }
  local sprite = app.activeSprite
  assert(sprite ~= nil, "Aseprite did not create a sprite for " .. name)
  local layers = {}
  for i, layerName in ipairs(names) do
	if i == 1 then layers[i] = sprite.layers[1] else layers[i] = sprite:newLayer() end
	layers[i].name = layerName
	layers[i].opacity = 255
  end
  local images = {}
  for i, layer in ipairs(layers) do
	images[i] = Image(width, height, ColorMode.RGB)
	sprite:newCel(layer, 1, images[i], Point(0, 0))
  end
  draw(images)
  app.command.SaveFileCopyAs { filename=npc .. "\\" .. outputName .. ".png" }
  app.command.SaveFileAs { filename=art .. "\\" .. name .. ".aseprite" }
end

exportAsset("VoidWormHead", 96, 96, "VoidWormHead", function(layers)
  drawHead(layers, 48, 48, palettes.void, false, false)
end)

exportAsset("VoidWormHeadP2", 96, 96, "VoidWormHeadP2", function(layers)
  drawHead(layers, 48, 48, palettes.void, true, false)
end)

exportAsset("VoidWormMinionHead", 72, 72, "VoidWormMinionHead", function(layers)
  drawHead(layers, 36, 36, palettes.brood, false, true)
end)

exportAsset("VoidWormHeadIcon", 40, 40, "VoidWormHeadIcon", function(layers)
  drawHead(layers, 20, 20, palettes.void, false, true)
end)

exportAsset("VoidWormHeadP2Icon", 40, 40, "VoidWormHeadP2Icon", function(layers)
  drawHead(layers, 20, 20, palettes.void, true, true)
end)

exportAsset("VoidWormBody", 64, 128, "VoidWormBody", drawBodyTexture)
exportAsset("VoidWormTail", 64, 128, "VoidWormTail", drawTailTexture)
