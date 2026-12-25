// A rotated or skewed resampling, the kernel evaluated per pixel (ImageSampler.SampleKernel and SampleBilinear).
// Texels outside the source are transparent (WrapMode.Clamp).
struct Params { sourceSize: vec2<i32>, size: vec2<u32>, step: vec2<f32>, scale: vec2<f32>, rest: vec2<f32> }

@group(0) @binding(0) var<uniform> p: Params;
@group(0) @binding(1) var<storage, read> source: array<u32>;
@group(0) @binding(2) var<storage, read> whole: array<vec2<i32>>;     // The first texel coordinate of every row,
@group(0) @binding(3) var<storage, read> fraction: array<vec2<f32>>;  // split to keep 24 bits for the fraction.
@group(0) @binding(4) var<storage, read_write> result: array<u32>;

$PACK
fn texel(x: i32, y: i32) -> u32 {
	if (x < 0 || y < 0 || x >= p.sourceSize.x || y >= p.sourceSize.y) { return 0u; }
	return source[u32(y * p.sourceSize.x + x)];
}

fn cubic(d: f32) -> f32 {
	let t = abs(d);
	if (t < 1.0) { return (1.5 * t - 2.5) * t * t + 1.0; }
	if (t < 2.0) { return ((-0.5 * t + 2.5) * t - 4.0) * t + 2.0; }
	return 0.0;
}

fn lerp8(a: vec4<u32>, b: vec4<u32>, f: u32) -> vec4<u32> {
	return (a * (256u - f) + b * f + 128u) >> vec4<u32>(8u);
}

fn bytes(c: u32) -> vec4<u32> {
	return vec4<u32>(c & 0xffu, (c >> 8u) & 0xffu, (c >> 16u) & 0xffu, c >> 24u);
}

@compute @workgroup_size(8, 8)
fn main(@builtin(global_invocation_id) id: vec3<u32>) {
	if (id.x >= p.size.x || id.y >= p.size.y) { return; }
	// The step in two parts: a multiple of 1/4096, whose products are exact, and the small rest.
	let coarse = f32(id.x) * p.step;
	let f = fraction[id.y] + fract(coarse) + f32(id.x) * p.rest;
	let base = whole[id.y] + vec2<i32>(floor(coarse)) + vec2<i32>(floor(f));
	let r = fract(f);
	let o = id.y * p.size.x + id.x;
	// The pixels whose centre lies in the image: the edges of an aliased fill of its parallelogram.
	if (any(base < vec2<i32>(0)) || any(base >= p.sourceSize)) {
		result[o] = 0u;
		return;
	}
	if ($BILINEAR) {
		let w = vec2<u32>(round(r * 256.0));
		let top = lerp8(bytes(texel(base.x, base.y)), bytes(texel(base.x + 1, base.y)), w.x);
		let bottom = lerp8(bytes(texel(base.x, base.y + 1)), bytes(texel(base.x + 1, base.y + 1)), w.x);
		let c = lerp8(top, bottom, w.y);
		result[o] = c.x | (c.y << 8u) | (c.z << 16u) | (c.w << 24u);
		return;
	}
	var wx: array<f32, $TAPS>;
	var total = vec2<f32>(0.0);
	var sum = vec4<f32>(0.0);
	for (var i = 0; i < $TAPS; i++) {
		wx[i] = cubic((f32(i - $REACH + 1) - r.x) / p.scale.x);
		total.x += wx[i];
	}
	for (var j = 0; j < $TAPS; j++) {
		let wy = cubic((f32(j - $REACH + 1) - r.y) / p.scale.y);
		total.y += wy;
		var row = vec4<f32>(0.0);
		for (var i = 0; i < $TAPS; i++) {
			row += unpack(texel(base.x + i - $REACH + 1, base.y + j - $REACH + 1)) * wx[i];
		}
		sum += row * wy;
	}
	result[o] = pack(sum / (total.x * total.y));
}
