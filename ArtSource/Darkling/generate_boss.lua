local root = "C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/GodsOnlyMod"
local output = root .. "/ArtSource/Darkling/Darkling.aseprite"

local color = {
  outline = Color { r=13, g=8, b=20, a=255 },
  line = Color { r=31, g=17, b=44, a=255 },
  shadow = Color { r=37, g=24, b=65, a=255 },
  midShadow = Color { r=76, g=48, b=104, a=255 },
  armor = Color { r=126, g=99, b=148, a=255 },
  bone = Color { r=195, g=183, b=190, a=255 },
  highlight = Color { r=246, g=221, b=198, a=255 },
  glow = Color { r=230, g=65, b=146, a=255 },
  glowBright = Color { r=255, g=158, b=207, a=255 },
  void = Color { r=89, g=45, b=152, a=255 },
  teal = Color { r=79, g=224, b=201, a=255 }
}

local shifts = { 0, -1, -2, -1, 1, 0 }
local spreads = { 0, 1, 2, 1, -1, 0 }

local function cell(image, x, y, shade)
  local px, py = x * 2, y * 2
  if px >= 0 and py >= 0 and px + 1 < image.width and py + 1 < image.height then
	image:drawPixel(px, py, shade)
	image:drawPixel(px + 1, py, shade)
	image:drawPixel(px, py + 1, shade)
	image:drawPixel(px + 1, py + 1, shade)
  end
end

local function frameImage(sprite, layer, frame)
  local cel = layer:cel(frame)
  if cel then return cel.image end
  local image = Image(160, 180, ColorMode.RGB)
  sprite:newCel(layer, frame, image, Point(0, 0))
  return image
end

local function polygon(image, points, shade, yOffset, xOffset)
  local minX, maxX, minY, maxY = 79, 0, 89, 0
  for _, point in ipairs(points) do
	local x = point[1] + xOffset
	local y = point[2] + yOffset
	minX, maxX = math.min(minX, x), math.max(maxX, x)
	minY, maxY = math.min(minY, y), math.max(maxY, y)
  end
  minX, maxX = math.max(0, minX), math.min(79, maxX)
  minY, maxY = math.max(0, minY), math.min(89, maxY)
  for y = minY, maxY do
	for x = minX, maxX do
	  local inside, j = false, #points
	  for i = 1, #points do
		local xi, yi = points[i][1] + xOffset, points[i][2] + yOffset
		local xj, yj = points[j][1] + xOffset, points[j][2] + yOffset
		if ((yi > y) ~= (yj > y)) and (x < (xj - xi) * (y - yi) / (yj - yi) + xi) then
		  inside = not inside
		end
		j = i
	  end
	  if inside then cell(image, x, y, shade) end
	end
  end
end

local function line(image, x1, y1, x2, y2, shade)
  local dx, dy = math.abs(x2 - x1), math.abs(y2 - y1)
  local sx, sy = x1 < x2 and 1 or -1, y1 < y2 and 1 or -1
  local err = dx - dy
  while true do
	cell(image, x1, y1, shade)
	if x1 == x2 and y1 == y2 then break end
	local twice = err * 2
	if twice > -dy then err, x1 = err - dy, x1 + sx end
	if twice < dx then err, y1 = err + dx, y1 + sy end
  end
end

local function ellipseRing(image, cx, cy, rx, ry, thickness, shade, yOffset, phase)
  for y = math.max(0, cy - ry - 2), math.min(89, cy + ry + 2) do
	for x = math.max(0, cx - rx - 2), math.min(79, cx + rx + 2) do
	  local nx, ny = (x - cx) / rx, (y - (cy + yOffset)) / ry
	  local distance = nx * nx + ny * ny
	  local angle = math.atan(ny, nx)
	  local gap = ((angle + phase) % (math.pi * 2))
	  if math.abs(distance - 1) < thickness and gap > 0.24 and gap < 5.85 then
		cell(image, x, y, shade)
	  end
	end
  end
end

local function transform(points, side, spread)
  local result = {}
  for i, point in ipairs(points) do
	local x = point[1]
	if side == "left" then x = x - spread elseif side == "right" then x = 80 - x + spread end
	result[i] = { x, point[2] }
  end
  return result
end

local function bodyShapes(spread)
  local leftWing = {
	{31,34},{24,27},{17,23},{10,17},{13,26},{6,28},{13,35},{5,38},
	{12,42},{7,49},{17,47},{14,55},{25,52},{33,46}
  }
  local rightWing = {
	{31,34},{24,27},{17,23},{10,17},{13,26},{6,28},{13,35},{5,38},
	{12,42},{7,49},{17,47},{14,55},{25,52},{33,46}
  }
  return {
	transform(leftWing, "left", spread),
	transform(rightWing, "right", spread),
	{{34,22},{28,15},{30,5},{35,12},{39,8},{40,20}},
	{{46,22},{52,15},{50,5},{45,12},{41,8},{40,20}},
	{{34,18},{31,22},{30,31},{33,38},{40,41},{47,38},{50,31},{49,22},{46,18},{40,16}},
	{{27,34},{34,31},{39,36},{37,43},{31,47},{24,43},{22,38}},
	{{53,34},{46,31},{41,36},{43,43},{49,47},{56,43},{58,38}},
	{{35,39},{29,43},{31,53},{35,60},{37,70},{40,74},{43,70},{45,60},{49,53},{51,43},{45,39}},
	{{28,43},{22,48},{20,58},{25,62},{31,58},{34,50}},
	{{52,43},{58,48},{60,58},{55,62},{49,58},{46,50}},
	{{31,58},{25,63},{24,72},{19,81},{27,77},{29,85},{35,78},{40,83},{45,78},{51,85},{53,77},{61,81},{56,72},{55,63},{49,58},{44,64},{40,68},{36,64}}
  }
end

local function drawAura(image, frame, shift, spread)
  local y = 22 + shift
  ellipseRing(image, 40, 22, 24 + spread, 15, 0.14, color.void, shift, frame * 0.23)
  ellipseRing(image, 40, 22, 28 + spread, 19, 0.09, color.shadow, shift, -frame * 0.18)
  polygon(image, {{12,38},{19,34},{23,39},{20,47},{13,51},{9,47}}, color.shadow, shift, -spread)
  polygon(image, {{68,38},{61,34},{57,39},{60,47},{67,51},{71,47}}, color.shadow, shift, spread)
  local sparks = {
	{15,20},{22,13},{31,9},{49,9},{58,13},{65,20},{11,31},{69,31},
	{17,55},{63,55},{28,72},{52,72},{36,10},{44,10}
  }
  for i, p in ipairs(sparks) do
	local x = p[1] + ((i + frame) % 3 - 1)
	local sy = p[2] + ((frame + i) % 2)
	cell(image, x, sy, i % 2 == 0 and color.void or color.glow)
  end
end

local function drawOutline(image, shift, spread)
  local shapes = bodyShapes(spread)
  for _, shape in ipairs(shapes) do polygon(image, shape, color.outline, shift, 0) end
  line(image, 32, 27 + shift, 37, 22 + shift, color.line)
  line(image, 48, 27 + shift, 43, 22 + shift, color.line)
  line(image, 31, 39 + shift, 38, 44 + shift, color.line)
  line(image, 49, 39 + shift, 42, 44 + shift, color.line)
  line(image, 33, 55 + shift, 38, 64 + shift, color.line)
  line(image, 47, 55 + shift, 42, 64 + shift, color.line)
end

local function drawBase(image, shift, spread)
  local leftWing = transform({{30,34},{24,29},{18,26},{13,22},{16,31},{12,34},{19,39},{13,42},{18,44},{18,49},{25,48},{29,44}}, "left", spread)
  local rightWing = transform({{30,34},{24,29},{18,26},{13,22},{16,31},{12,34},{19,39},{13,42},{18,44},{18,49},{25,48},{29,44}}, "right", spread)
  polygon(image, leftWing, color.armor, shift, 0)
  polygon(image, rightWing, color.armor, shift, 0)
  polygon(image, {{35,20},{33,23},{32,30},{35,35},{40,38},{45,35},{48,30},{47,23},{45,20},{40,18}}, color.bone, shift, 0)
  polygon(image, {{29,36},{35,34},{39,38},{38,43},{32,45},{26,42}}, color.armor, shift, 0)
  polygon(image, {{51,36},{45,34},{41,38},{42,43},{48,45},{54,42}}, color.armor, shift, 0)
  polygon(image, {{36,41},{32,45},{34,54},{37,61},{39,68},{40,71},{42,68},{43,61},{46,54},{48,45},{44,41}}, color.shadow, shift, 0)
  polygon(image, {{33,60},{29,63},{28,72},{25,78},{30,75},{32,81},{36,75},{40,79},{44,75},{48,81},{50,75},{55,78},{52,72},{51,63},{47,60},{43,65},{40,67},{37,65}}, color.armor, shift, 0)
  line(image, 20 - spread, 34 + shift, 27 - spread, 41 + shift, color.midShadow)
  line(image, 60 + spread, 34 + shift, 53 + spread, 41 + shift, color.midShadow)
end

local function drawShadows(image, shift)
  polygon(image, {{34,25},{37,28},{38,34},{35,33},{33,29}}, color.shadow, shift, 0)
  polygon(image, {{46,25},{43,28},{42,34},{45,33},{47,29}}, color.shadow, shift, 0)
  polygon(image, {{31,38},{36,40},{37,44},{33,43},{29,41}}, color.shadow, shift, 0)
  polygon(image, {{49,38},{44,40},{43,44},{47,43},{51,41}}, color.shadow, shift, 0)
  polygon(image, {{36,45},{39,48},{38,57},{36,61},{34,53}}, color.midShadow, shift, 0)
  polygon(image, {{44,45},{41,48},{42,57},{44,61},{46,53}}, color.midShadow, shift, 0)
  polygon(image, {{31,65},{35,69},{33,76},{30,79},{29,74}}, color.shadow, shift, 0)
  polygon(image, {{49,65},{45,69},{47,76},{50,79},{51,74}}, color.shadow, shift, 0)
  line(image, 40, 42 + shift, 40, 65 + shift, color.line)
end

local function drawClusters(image, frame, shift)
  local shade = frame % 2 == 0 and color.midShadow or color.shadow
  line(image, 25, 30 + shift, 29, 34 + shift, shade)
  line(image, 28, 33 + shift, 32, 36 + shift, color.armor)
  line(image, 55, 30 + shift, 51, 34 + shift, shade)
  line(image, 52, 33 + shift, 48, 36 + shift, color.armor)
  line(image, 34, 47 + shift, 37, 50 + shift, color.midShadow)
  line(image, 46, 47 + shift, 43, 50 + shift, color.midShadow)
  line(image, 35, 54 + shift, 38, 58 + shift, color.armor)
  line(image, 45, 54 + shift, 42, 58 + shift, color.armor)
  for i = 0, 3 do
	cell(image, 30 + i, 69 + shift + (i % 2), color.midShadow)
	cell(image, 49 - i, 69 + shift + (i % 2), color.midShadow)
  end
end

local function drawHighlights(image, shift, spread)
  line(image, 34, 22 + shift, 37, 19 + shift, color.highlight)
  line(image, 46, 22 + shift, 43, 19 + shift, color.highlight)
  line(image, 24 - spread, 31 + shift, 29 - spread, 36 + shift, color.highlight)
  line(image, 56 + spread, 31 + shift, 51 + spread, 36 + shift, color.highlight)
  line(image, 34, 39 + shift, 37, 41 + shift, color.highlight)
  line(image, 46, 39 + shift, 43, 41 + shift, color.highlight)
  line(image, 37, 46 + shift, 38, 51 + shift, color.bone)
  line(image, 43, 46 + shift, 42, 51 + shift, color.bone)
  line(image, 31, 63 + shift, 34, 61 + shift, color.highlight)
  line(image, 49, 63 + shift, 46, 61 + shift, color.highlight)
end

local function drawEmissive(image, frame, shift)
  local pulse = frame == 3 and color.glowBright or color.glow
  cell(image, 35, 28 + shift, pulse)
  cell(image, 36, 28 + shift, color.glowBright)
  cell(image, 43, 28 + shift, color.glowBright)
  cell(image, 44, 28 + shift, pulse)
  line(image, 39, 38 + shift, 40, 41 + shift, color.glowBright)
  line(image, 40, 41 + shift, 41, 44 + shift, pulse)
  line(image, 39, 46 + shift, 40, 49 + shift, color.glowBright)
  line(image, 40, 49 + shift, 41, 52 + shift, pulse)
  cell(image, 39, 56 + shift, color.teal)
  cell(image, 40, 56 + shift, color.glowBright)
  cell(image, 36, 35 + shift, color.glow)
  cell(image, 43, 35 + shift, color.glow)
  cell(image, 25, 38 + shift, color.teal)
  cell(image, 54, 38 + shift, color.teal)
  cell(image, 34, 17 + shift, color.glow)
  cell(image, 45, 17 + shift, color.glow)
  if frame == 2 or frame == 3 then
	cell(image, 30, 25 + shift, color.glowBright)
	cell(image, 49, 25 + shift, color.glowBright)
	cell(image, 28, 39 + shift, color.glow)
	cell(image, 51, 39 + shift, color.glow)
  end
end

app.command.NewFile { width=160, height=180, colorMode=ColorMode.RGB }
local sprite = app.activeSprite
assert(sprite ~= nil, "Aseprite did not create the Darkling sprite")
local layerNames = { "Aura_Back", "Outline", "Base_Fill", "Deep_Shadows", "Cluster_Shading", "Highlights", "Emissive_Glow" }
local layers = { sprite.layers[1] }
layers[1].name = layerNames[1]
for i = 2, #layerNames do
  layers[i] = sprite:newLayer()
  layers[i].name = layerNames[i]
end

for frameIndex = 1, 6 do
  local frame = frameIndex == 1 and sprite.frames[1] or sprite:newEmptyFrame()
  frame.duration = 0.12
  local shift = shifts[frameIndex]
  local spread = spreads[frameIndex]
  local passes = {
	function(image) drawAura(image, frameIndex, shift, spread) end,
	function(image) drawOutline(image, shift, spread) end,
	function(image) drawBase(image, shift, spread) end,
	function(image) drawShadows(image, shift) end,
	function(image) drawClusters(image, frameIndex, shift) end,
	function(image) drawHighlights(image, shift, spread) end,
	function(image) drawEmissive(image, frameIndex, shift) end
  }
  for layerIndex = 1, #layers do
	passes[layerIndex](frameImage(sprite, layers[layerIndex], frame))
  end
end

app.command.SaveFileAs { filename=output }
