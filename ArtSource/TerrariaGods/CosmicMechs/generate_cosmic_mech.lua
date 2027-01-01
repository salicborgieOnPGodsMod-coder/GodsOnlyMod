local root = "C:/Users/DepEd/Documents/My Games/Terraria/tModLoader/ModSources/TerrariaGods"
local art = root .. "/ArtSource/CosmicMechs"
local textureRoot = root .. "/Content/NPCs/Bosses/CosmicMechsPNGs"

local palettes = {
  CosmicAres = {
	outline = Color { r=8, g=7, b=18, a=255 }, line = Color { r=20, g=18, b=41, a=255 },
	shadow = Color { r=34, g=31, b=66, a=255 }, mid = Color { r=54, g=51, b=99, a=255 },
	base = Color { r=82, g=80, b=138, a=255 }, edge = Color { r=139, g=142, b=199, a=255 },
	chrome = Color { r=216, g=226, b=255, a=255 }, aura = Color { r=59, g=13, b=84, a=255 },
	plasma = Color { r=126, g=34, b=206, a=255 }, accent = Color { r=236, g=72, b=153, a=255 },
	core = Color { r=253, g=224, b=71, a=255 }, hot = Color { r=255, g=255, b=255, a=255 }
  },
  CosmicArtemis = {
	outline = Color { r=8, g=7, b=18, a=255 }, line = Color { r=20, g=18, b=41, a=255 },
	shadow = Color { r=34, g=31, b=66, a=255 }, mid = Color { r=54, g=51, b=99, a=255 },
	base = Color { r=105, g=91, b=156, a=255 }, edge = Color { r=169, g=160, b=221, a=255 },
	chrome = Color { r=232, g=232, b=255, a=255 }, aura = Color { r=59, g=13, b=84, a=255 },
	plasma = Color { r=126, g=34, b=206, a=255 }, accent = Color { r=236, g=72, b=153, a=255 },
	core = Color { r=253, g=224, b=71, a=255 }, hot = Color { r=255, g=255, b=255, a=255 }
  },
  CosmicApollo = {
	outline = Color { r=8, g=7, b=18, a=255 }, line = Color { r=20, g=18, b=41, a=255 },
	shadow = Color { r=34, g=31, b=66, a=255 }, mid = Color { r=54, g=51, b=99, a=255 },
	base = Color { r=76, g=107, b=133, a=255 }, edge = Color { r=139, g=182, b=207, a=255 },
	chrome = Color { r=216, g=239, b=255, a=255 }, aura = Color { r=18, g=47, b=83, a=255 },
	plasma = Color { r=20, g=184, b=166, a=255 }, accent = Color { r=6, g=182, b=212, a=255 },
	core = Color { r=253, g=224, b=71, a=255 }, hot = Color { r=255, g=255, b=255, a=255 }
  }
}

local layerNames = { "Cosmic_Halo_Back", "Chassis_Outline", "Armor_Base", "Mechanical_Shadows", "Bevel_Highlights", "Cables_And_Details", "Cosmic_Core_Glow" }
local hover = { 0, -1, -2, -1, 1, 0 }
local spreadFrames = { 0, 1, 2, 1, -1, 0 }

local function cell(image, x, y, shade)
  local px, py = x * 2, y * 2
  if px >= 0 and py >= 0 and px + 1 < image.width and py + 1 < image.height then
	image:drawPixel(px, py, shade)
	image:drawPixel(px + 1, py, shade)
	image:drawPixel(px, py + 1, shade)
	image:drawPixel(px + 1, py + 1, shade)
  end
end

local function getImage(sprite, layer, frame)
  local cel = layer:cel(frame)
  if cel then return cel.image end
  local image = Image(220, 240, ColorMode.RGB)
  sprite:newCel(layer, frame, image, Point(0, 0))
  return image
end

local function polygon(image, points, shade, shift, dx)
  local minX, maxX, minY, maxY = 109, 0, 119, 0
  for _, p in ipairs(points) do
	local x, y = p[1] + dx, p[2] + shift
	minX, maxX, minY, maxY = math.min(minX, x), math.max(maxX, x), math.min(minY, y), math.max(maxY, y)
  end
  minX, maxX, minY, maxY = math.max(0, minX), math.min(109, maxX), math.max(0, minY), math.min(119, maxY)
  for y = minY, maxY do
	for x = minX, maxX do
	  local inside, j = false, #points
	  for i = 1, #points do
		local xi, yi = points[i][1] + dx, points[i][2] + shift
		local xj, yj = points[j][1] + dx, points[j][2] + shift
		if ((yi > y) ~= (yj > y)) and (x < (xj - xi) * (y - yi) / (yj - yi) + xi) then inside = not inside end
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

local function mirror(points, side, spread)
  local result = {}
  for i, p in ipairs(points) do
	result[i] = { side == "left" and p[1] - spread or 110 - p[1] + spread, p[2] }
  end
  return result
end

local function ring(image, cx, cy, rx, ry, shade, shift, phase)
  for y = math.max(0, cy - ry - 2), math.min(119, cy + ry + 2) do
	for x = math.max(0, cx - rx - 2), math.min(109, cx + rx + 2) do
	  local nx, ny = (x - cx) / rx, (y - cy - shift) / ry
	  local d = nx * nx + ny * ny
	  local a = math.atan(ny, nx)
	  local gap = (a + phase) % (math.pi * 2)
	  if math.abs(d - 1) < 0.075 and gap > 0.18 and gap < 6.05 then cell(image, x, y, shade) end
	end
  end
end

local function geometry(name, spread)
  local variant = name == "CosmicAres" and 1 or (name == "CosmicArtemis" and 2 or 3)
  local wing = variant == 2
	and {{51,39},{42,31},{33,24},{22,20},{28,30},{17,31},{25,39},{14,43},{25,48},{21,58},{34,54},{42,49}}
	or {{50,38},{43,31},{34,29},{26,25},{29,34},{21,36},{28,42},{19,46},{28,50},{25,57},{37,54},{44,49}}
  local leftWing, rightWing = mirror(wing, "left", spread), mirror(wing, "right", spread)
  local head = {{48,22},{43,27},{44,37},{49,41},{61,41},{66,37},{67,27},{62,22},{55,19}}
  local body = variant == 2
	and {{46,39},{39,44},{41,55},{46,63},{48,78},{52,84},{58,84},{62,78},{64,63},{69,55},{71,44},{64,39}}
	or {{44,39},{36,45},{37,57},{44,64},{45,82},{50,90},{60,90},{65,82},{66,64},{73,57},{74,45},{66,39}}
  local leftShoulder = variant == 2 and {{42,40},{34,39},{28,44},{30,56},{40,58},{47,52}} or {{43,40},{34,38},{27,43},{29,57},{41,61},{48,52}}
  local leftPod = variant == 2 and {{22,44},{14,42},{9,47},{10,61},{16,66},{25,61},{29,53}} or {{25,44},{16,41},{9,46},{8,61},{15,68},{26,65},{32,54}}
  local thruster = variant == 3 and {{45,82},{50,88},{49,105},{44,111},{39,106},{40,91}} or {{48,82},{53,89},{52,102},{47,109},{43,103},{44,90}}
  local shapes = {
	leftWing, rightWing,
	{{55,15},{49,21},{50,27},{55,23},{60,27},{61,21}},
	head,
	leftShoulder,
	mirror(leftShoulder, "right", 0),
	leftPod,
	mirror(leftPod, "right", 0),
	body,
	thruster,
	mirror(thruster, "right", 0)
  }
  return shapes, { leftWing, rightWing, head, body, leftShoulder, leftPod, thruster }, variant
end

local function drawLayer(image, name, frame, shift, spread, pass)
  local p = palettes[name]
  local shapes, details, variant = geometry(name, spread)
  local cx, cy = 55, 42
  if pass == 1 then
	ring(image, cx, cy, 38 + spread, 26, p.aura, shift, frame * 0.18)
	ring(image, cx, cy, 32 + spread, 21, p.shadow, shift, -frame * 0.14)
	polygon(image, {{34,87},{41,89},{38,105},{32,111},{29,106}}, p.aura, shift, 0)
	polygon(image, {{76,87},{69,89},{72,105},{78,111},{81,106}}, p.aura, shift, 0)
	for i = 0, 9 do
	  local x = 20 + (i * 13 + frame * 3) % 70
	  local y = 16 + (i * 11 + frame * 2) % 88
	  cell(image, x, y, i % 2 == 0 and p.plasma or p.accent)
	end
  elseif pass == 2 then
	for _, shape in ipairs(shapes) do polygon(image, shape, p.outline, shift, 0) end
	line(image, 49, 26 + shift, 53, 23 + shift, p.line)
	line(image, 61, 26 + shift, 57, 23 + shift, p.line)
	line(image, 48, 47 + shift, 53, 52 + shift, p.line)
	line(image, 62, 47 + shift, 57, 52 + shift, p.line)
	line(image, 50, 64 + shift, 53, 74 + shift, p.line)
	line(image, 60, 64 + shift, 57, 74 + shift, p.line)
  elseif pass == 3 then
	polygon(image, mirror({{50,39},{43,33},{34,32},{29,29},{33,38},{27,40},{34,45},{27,48},{35,51},{35,55},{43,52}}, "left", spread), p.base, shift, 0)
	polygon(image, mirror({{50,39},{43,33},{34,32},{29,29},{33,38},{27,40},{34,45},{27,48},{35,51},{35,55},{43,52}}, "right", spread), p.base, shift, 0)
	polygon(image, {{49,24},{46,28},{47,35},{51,38},{59,38},{63,35},{64,28},{61,24},{55,22}}, p.edge, shift, 0)
	polygon(image, {{45,42},{39,46},{40,56},{47,61},{49,78},{53,86},{57,86},{61,78},{63,61},{70,56},{71,46},{65,42},{58,47},{52,47}}, p.base, shift, 0)
	polygon(image, {{28,45},{18,44},{13,48},{13,60},{18,64},{27,60},{34,53}}, p.mid, shift, -spread)
	polygon(image, {{82,45},{92,44},{97,48},{97,60},{92,64},{83,60},{76,53}}, p.mid, shift, spread)
	if variant == 1 then
	  polygon(image, {{31,43},{37,42},{42,46},{41,54},{34,56},{30,52}}, p.edge, shift, 0)
	  polygon(image, {{79,43},{73,42},{68,46},{69,54},{76,56},{80,52}}, p.edge, shift, 0)
	elseif variant == 2 then
	  polygon(image, {{34,44},{40,44},{44,48},{41,55},{34,55}}, p.edge, shift, 0)
	  polygon(image, {{76,44},{70,44},{66,48},{69,55},{76,55}}, p.edge, shift, 0)
	else
	  polygon(image, {{32,45},{39,43},{45,49},{42,57},{33,56}}, p.edge, shift, 0)
	  polygon(image, {{78,45},{71,43},{65,49},{68,57},{77,56}}, p.edge, shift, 0)
	end
	polygon(image, {{49,82},{52,88},{51,101},{47,106},{44,101},{45,89}}, p.plasma, shift, 0)
	polygon(image, {{61,82},{58,88},{59,101},{63,106},{66,101},{65,89}}, p.plasma, shift, 0)
  elseif pass == 4 then
	polygon(image, {{47,29},{51,33},{51,38},{47,35}}, p.shadow, shift, 0)
	polygon(image, {{63,29},{59,33},{59,38},{63,35}}, p.shadow, shift, 0)
	polygon(image, {{42,48},{48,51},{49,59},{43,57}}, p.mid, shift, 0)
	polygon(image, {{68,48},{62,51},{61,59},{67,57}}, p.mid, shift, 0)
	polygon(image, {{51,57},{54,61},{53,75},{50,78}}, p.shadow, shift, 0)
	polygon(image, {{59,57},{56,61},{57,75},{60,78}}, p.shadow, shift, 0)
	polygon(image, {{47,88},{51,91},{49,102},{46,104}}, p.shadow, shift, 0)
	polygon(image, {{63,88},{59,91},{61,102},{64,104}}, p.shadow, shift, 0)
  elseif pass == 5 then
	line(image, 47, 28 + shift, 51, 24 + shift, p.chrome)
	line(image, 63, 28 + shift, 59, 24 + shift, p.chrome)
	line(image, 29 - spread, 47 + shift, 36 - spread, 45 + shift, p.edge)
	line(image, 81 + spread, 47 + shift, 74 + spread, 45 + shift, p.edge)
	line(image, 42, 42 + shift, 47, 44 + shift, p.chrome)
	line(image, 68, 42 + shift, 63, 44 + shift, p.chrome)
	line(image, 48, 66 + shift, 50, 74 + shift, p.edge)
	line(image, 62, 66 + shift, 60, 74 + shift, p.edge)
	line(image, 51, 84 + shift, 53, 88 + shift, p.chrome)
	line(image, 59, 84 + shift, 57, 88 + shift, p.chrome)
  elseif pass == 6 then
	line(image, 34, 52 + shift, 43, 57 + shift, p.line)
	line(image, 76, 52 + shift, 67, 57 + shift, p.line)
	line(image, 39, 61 + shift, 47, 65 + shift, p.chrome)
	line(image, 71, 61 + shift, 63, 65 + shift, p.chrome)
	line(image, 52, 48 + shift, 52, 57 + shift, p.line)
	line(image, 58, 48 + shift, 58, 57 + shift, p.line)
	for i = 0, 3 do
	  cell(image, 31 + i * 2, 50 + shift, p.chrome)
	  cell(image, 79 - i * 2, 50 + shift, p.chrome)
	end
	if variant == 1 then
	  line(image, 21 - spread, 49 + shift, 28 - spread, 49 + shift, p.line)
	  line(image, 82 + spread, 49 + shift, 89 + spread, 49 + shift, p.line)
	elseif variant == 2 then
	  line(image, 18 - spread, 53 + shift, 28 - spread, 51 + shift, p.line)
	  line(image, 92 + spread, 53 + shift, 82 + spread, 51 + shift, p.line)
	else
	  line(image, 19 - spread, 57 + shift, 29 - spread, 52 + shift, p.line)
	  line(image, 91 + spread, 57 + shift, 81 + spread, 52 + shift, p.line)
	end
  elseif pass == 7 then
	local pulse = frame == 3 and p.hot or p.core
	line(image, 50, 30 + shift, 53, 30 + shift, p.accent)
	line(image, 57, 30 + shift, 60, 30 + shift, p.accent)
	cell(image, 52, 30 + shift, p.hot)
	cell(image, 58, 30 + shift, p.hot)
	cell(image, 54, 46 + shift, p.plasma)
	cell(image, 55, 46 + shift, pulse)
	cell(image, 56, 46 + shift, p.hot)
	line(image, 54, 47 + shift, 55, 51 + shift, pulse)
	line(image, 56, 47 + shift, 55, 51 + shift, p.accent)
	cell(image, 53, 54 + shift, p.accent)
	cell(image, 56, 54 + shift, p.accent)
	cell(image, 49, 98 + shift, p.accent)
	cell(image, 50, 101 + shift, pulse)
	cell(image, 61, 98 + shift, p.accent)
	cell(image, 60, 101 + shift, pulse)
	cell(image, 15 - spread, 53 + shift, p.accent)
	cell(image, 94 + spread, 53 + shift, p.accent)
	cell(image, 32, 34 + shift, p.plasma)
	cell(image, 77, 34 + shift, p.plasma)
  end
end

local function createMech(name)
  app.command.NewFile { width=220, height=240, colorMode=ColorMode.RGB }
  local sprite = app.activeSprite
  assert(sprite ~= nil, "Aseprite did not create " .. name)
  local layers = { sprite.layers[1] }
  layers[1].name = layerNames[1]
  for i = 2, #layerNames do
	layers[i] = sprite:newLayer()
	layers[i].name = layerNames[i]
  end
  for frameIndex = 1, 6 do
	local frame = frameIndex == 1 and sprite.frames[1] or sprite:newEmptyFrame()
	frame.duration = 0.12
	local shift, spread = hover[frameIndex], spreadFrames[frameIndex]
	for pass = 1, 7 do
	  drawLayer(getImage(sprite, layers[pass], frame), name, frameIndex, shift, spread, pass)
	end
  end
  app.command.SaveFileAs { filename=art .. "/" .. name .. ".aseprite" }
end

for name in pairs(palettes) do createMech(name) end
