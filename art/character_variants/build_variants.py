import bpy
import bmesh
import math
import os
import sys
import time
from mathutils import Vector

# ----------------------------------------------------------------------------
# RPG1 character concept variants: troll + 5 captain archetypes, 5 art styles.
# Every character is a skinned mesh (Armature modifier + vertex groups) with
# a 22-bone rig. Run:
#   blender -b --python art/character_variants/build_variants.py -- 1 2 3 4 5
# ----------------------------------------------------------------------------

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_DIR = os.path.join(ROOT, "art", "character_variants")
FONT_PATH = "C:/Windows/Fonts/arialbd.ttf"

TROLL = "troll"
KNIGHT = "knight"
DUELIST = "duelist"
RANGER = "ranger"
MAGE = "mage"
PRIEST = "priest"
SLOTS = [TROLL, KNIGHT, DUELIST, RANGER, MAGE, PRIEST]
LABELS = {
    TROLL: "ТРОЛЛЬ",
    KNIGHT: "РЫЦАРЬ",
    DUELIST: "ДУЭЛЯНТ",
    RANGER: "ЕГЕРЬ",
    MAGE: "МАГИСТР",
    PRIEST: "ЖРЕЦ-ЭКЗОРЦИСТ",
}


def srgb(hex_color):
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4))
    def lin(c):
        return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    return (lin(r), lin(g), lin(b), 1.0)


def mix_col(a, b, t):
    return tuple(a[i] * (1.0 - t) + b[i] * t for i in range(3)) + (1.0,)


# ----------------------------------------------------------------------------
# Styles
# ----------------------------------------------------------------------------

STYLES = {
    1: dict(
        id="story", num=1, title="ВАРИАНТ 1 / 5  ·  СКАЗОЧНАЯ РОСПИСЬ",
        smooth=True, ico=False, ico_sub=1, segments=18, limb_sides=10,
        bulk=1.02, shoulder=1.0, leg=1.0, head=1.05,
        mottle=0.30, rough=0.86, metal_rough=0.48, metal_metallic=0.45,
        facets=False, base_sides=24, base_style="round", outline=False,
        exposure=0.25,
        key_color=(1.0, 0.90, 0.78), fill_color=(0.62, 0.76, 0.95),
        rim1=(0.45, 0.85, 1.0), rim2=(1.0, 0.70, 0.42),
        mats=dict(
            troll_skin="#738f65", troll_skin_dark="#536b4f", troll_belly="#a3ab7a", moss="#4f7a43",
            leather="#6d4e33", leather_dark="#423125", wood="#705437", wood_dark="#4b3727",
            bone="#eadfc4", steel="#8d9aab", steel_dark="#566173", gold="#cfa650",
            knight_cloth="#93403d", knight_cloth_dark="#682b2c",
            duelist="#5e4631", duelist_dark="#3f2f22", duelist_accent="#d9a441",
            ranger="#425e42", ranger_dark="#2e4432", ranger_accent="#a8bf78",
            mage="#4c416d", mage_dark="#322b4b", mage_accent="#b99ce6",
            priest="#ddd3ba", priest_dark="#b3a88c", priest_accent="#d4ad57",
            ember="#ff9a4a", eye="#ffd27a", glow_cyan="#7fe6d2", glow_violet="#b790ff",
            glow_amber="#ffcb7a", glow_holy="#ffe6a4",
            base="#454b52", base_top="#5a626b", platform="#20272d", wall="#11181b", label="#f1e8d2",
        ),
    ),
    2: dict(
        id="woodcut", num=2, title="ВАРИАНТ 2 / 5  ·  ТЁМНАЯ ГРАВЮРА",
        smooth=False, ico=True, ico_sub=1, segments=8, limb_sides=6,
        bulk=0.86, shoulder=0.95, leg=1.06, head=0.98,
        mottle=0.0, rough=0.92, metal_rough=0.5, metal_metallic=0.35,
        facets=False, base_sides=8, base_style="oct", outline=False,
        exposure=0.45,
        key_color=(1.0, 0.84, 0.68), fill_color=(0.45, 0.55, 0.75),
        rim1=(1.0, 0.28, 0.20), rim2=(1.0, 0.72, 0.36),
        mats=dict(
            troll_skin="#423a33", troll_skin_dark="#26221f", troll_belly="#6f6657", moss="#8c8168",
            leather="#1c1b1d", leather_dark="#0f0e10", wood="#2d2622", wood_dark="#181412",
            bone="#e0d5bc", steel="#a49d90", steel_dark="#3f3b38", gold="#b78f41",
            knight_cloth="#7e2124", knight_cloth_dark="#471417",
            duelist="#211d24", duelist_dark="#0e0c10", duelist_accent="#b23e35",
            ranger="#2a2f29", ranger_dark="#151915", ranger_accent="#c9bda1",
            mage="#24212d", mage_dark="#111018", mage_accent="#c7a450",
            priest="#e3d9c1", priest_dark="#b3a98f", priest_accent="#8f2b2b",
            ember="#e26a3c", eye="#f2e6c8", glow_cyan="#e8ddc2", glow_violet="#caa552",
            glow_amber="#dcb45c", glow_holy="#f4ebd4",
            base="#1d1c20", base_top="#302d33", platform="#121116", wall="#09090c", label="#efe6d2",
        ),
    ),
    3: dict(
        id="minis", num=3, title="ВАРИАНТ 3 / 5  ·  РУЧНАЯ МИНИАТЮРА",
        smooth=True, ico=False, ico_sub=1, segments=24, limb_sides=14,
        bulk=1.16, shoulder=1.04, leg=0.84, head=1.22,
        mottle=0.34, rough=0.46, metal_rough=0.27, metal_metallic=0.68,
        facets=False, base_sides=32, base_style="mini", outline=False,
        exposure=0.15,
        key_color=(1.0, 0.88, 0.72), fill_color=(0.58, 0.68, 0.95),
        rim1=(1.0, 0.42, 0.30), rim2=(0.35, 0.82, 1.0),
        mats=dict(
            troll_skin="#7fa05a", troll_skin_dark="#56743f", troll_belly="#b9bd86", moss="#5f8f3c",
            leather="#7e4e29", leather_dark="#4a2c19", wood="#8a6134", wood_dark="#56391f",
            bone="#f5e9cc", steel="#8097bc", steel_dark="#4a5c7e", gold="#f0bf4e",
            knight_cloth="#2e5fae", knight_cloth_dark="#1d3c73",
            duelist="#983045", duelist_dark="#5e1c2e", duelist_accent="#f4bb4a",
            ranger="#3e7a42", ranger_dark="#264d2e", ranger_accent="#e3a84b",
            mage="#613da6", mage_dark="#392268", mage_accent="#f2ca5a",
            priest="#efe3c6", priest_dark="#bfb08d", priest_accent="#e0a93f",
            ember="#ff9d3f", eye="#ffd76a", glow_cyan="#6ff0e2", glow_violet="#cf8cff",
            glow_amber="#ffbf52", glow_holy="#ffe88a",
            base="#3a3330", base_top="#6e5a42", platform="#2a1f1a", wall="#15110f", label="#f7e9c9",
        ),
    ),
    4: dict(
        id="faceted", num=4, title="ВАРИАНТ 4 / 5  ·  ГРАНЁНЫЙ КАМЕНЬ",
        smooth=False, ico=True, ico_sub=1, segments=8, limb_sides=6,
        bulk=1.04, shoulder=1.02, leg=1.0, head=1.06,
        mottle=0.0, rough=0.54, metal_rough=0.38, metal_metallic=0.58,
        facets=True, base_sides=8, base_style="facet", outline=False,
        exposure=0.2,
        key_color=(1.0, 0.88, 0.74), fill_color=(0.42, 0.62, 0.95),
        rim1=(0.25, 0.86, 0.95), rim2=(1.0, 0.58, 0.25),
        mats=dict(
            troll_skin="#6d9160", troll_skin_dark="#415e46", troll_belly="#9bb37c", moss="#4f7d42",
            leather="#5c3f2b", leather_dark="#30231b", wood="#6f4e2f", wood_dark="#3f2c1c",
            bone="#eadfc2", steel="#829ab9", steel_dark="#3f4f66", gold="#dfaa44",
            knight_cloth="#3560a8", knight_cloth_dark="#223e70",
            duelist="#963b31", duelist_dark="#59221e", duelist_accent="#efb64a",
            ranger="#3e7249", ranger_dark="#244732", ranger_accent="#cddc6e",
            mage="#5d3fa4", mage_dark="#342263", mage_accent="#b989ff",
            priest="#e6d9bb", priest_dark="#b6a786", priest_accent="#e3b455",
            ember="#ff9c45", eye="#ffd45e", glow_cyan="#63f2e2", glow_violet="#b681ff",
            glow_amber="#ffb34a", glow_holy="#ffe28c",
            base="#2d3542", base_top="#46566b", platform="#1a202b", wall="#0c1119", label="#eef0e8",
        ),
    ),
    5: dict(
        id="comic", num=5, title="ВАРИАНТ 5 / 5  ·  ТЁМНЫЙ КОМИКС",
        smooth=True, ico=False, ico_sub=1, segments=18, limb_sides=10,
        bulk=1.08, shoulder=1.02, leg=0.96, head=1.13,
        mottle=0.0, rough=1.0, metal_rough=0.78, metal_metallic=0.08,
        facets=False, base_sides=24, base_style="round", outline=True,
        exposure=0.2,
        key_color=(1.0, 0.93, 0.82), fill_color=(0.55, 0.72, 1.0),
        rim1=(1.0, 0.35, 0.30), rim2=(0.30, 0.86, 0.95),
        mats=dict(
            troll_skin="#5f9050", troll_skin_dark="#385f3b", troll_belly="#a3b96e", moss="#3e7d3d",
            leather="#684026", leather_dark="#2b1c16", wood="#70462a", wood_dark="#422819",
            bone="#f2e7cc", steel="#748cae", steel_dark="#2f3f59", gold="#f2c24e",
            knight_cloth="#2d5fc4", knight_cloth_dark="#1c3a7a",
            duelist="#b53640", duelist_dark="#6b1d28", duelist_accent="#ffd15c",
            ranger="#2f7e4f", ranger_dark="#1b4a31", ranger_accent="#ffd35a",
            mage="#6c3fc0", mage_dark="#3d237a", mage_accent="#ffcf5a",
            priest="#f4ecd8", priest_dark="#c4b99c", priest_accent="#f3b83f",
            ember="#ff8f3c", eye="#ffe066", glow_cyan="#5bf2e6", glow_violet="#d486ff",
            glow_amber="#ffc04f", glow_holy="#ffe66e",
            base="#23252c", base_top="#3a3e49", platform="#15171c", wall="#090b10", label="#fbf2dc",
        ),
    ),
}

GLOW_KEYS = {"eye", "glow_cyan", "glow_violet", "glow_amber", "glow_holy", "ember"}
METAL_KEYS = {"steel", "steel_dark", "gold"}

# Fast clean preview renderer (Workbench), tuned per style.
WORKBENCH_STYLES = {
    "story": dict(studio="paint.sl", shadows=False, outline=False, outline_col=(0.02, 0.025, 0.03),
                  cavity=True, cav_ridge=1.0, cav_valley=1.2, curv_ridge=1.1, curv_valley=1.1, spec=True, bg="#0d1417"),
    "woodcut": dict(studio="studio.sl", shadows=False, outline=True, outline_col=(0.01, 0.008, 0.008),
                    cavity=True, cav_ridge=1.25, cav_valley=1.45, curv_ridge=1.3, curv_valley=1.4, spec=True, bg="#0d0c10"),
    "minis": dict(studio="studio.sl", shadows=False, outline=False, outline_col=(0.03, 0.02, 0.02),
                  cavity=True, cav_ridge=1.15, cav_valley=1.25, curv_ridge=1.1, curv_valley=1.15, spec=True, bg="#110d0b"),
    "faceted": dict(studio="outdoor.sl", shadows=False, outline=False, outline_col=(0.02, 0.03, 0.04),
                    cavity=True, cav_ridge=1.3, cav_valley=1.5, curv_ridge=1.2, curv_valley=1.35, spec=True, bg="#070b12"),
    "comic": dict(studio="basic.sl", shadows=False, outline=True, outline_col=(0.005, 0.005, 0.008),
                  cavity=True, cav_ridge=1.8, cav_valley=2.0, curv_ridge=1.8, curv_valley=1.9, spec=False, bg="#06070a"),
}


def make_material(name, hex_color, style, kind="normal"):
    col = srgb(hex_color)
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    out = nt.nodes.get("Material Output")
    if bsdf is None:
        bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
        nt.links.new(bsdf.outputs[0], out.inputs[0])

    def set_in(key, val):
        inp = bsdf.inputs.get(key)
        if inp is not None:
            inp.default_value = val

    if kind == "glow" or kind == "label":
        set_in("Base Color", col)
        rough, metal = 0.35, 0.0
        em = bsdf.inputs.get("Emission Color") or bsdf.inputs.get("Emission")
        if em is not None:
            em.default_value = col
        set_in("Emission Strength", 3.8 if kind == "glow" else 1.4)
    else:
        metal_keys = METAL_KEYS
        if kind == "metal":
            rough, metal = style["metal_rough"], style["metal_metallic"]
        else:
            rough, metal = style["rough"], 0.0
        set_in("Roughness", rough)
        set_in("Metallic", metal)
        mottle = style["mottle"] if kind in ("normal", "metal") else 0.0
        if mottle > 0.0:
            tex = nt.nodes.new("ShaderNodeTexNoise")
            tex.inputs["Scale"].default_value = 5.5
            tex.inputs["Detail"].default_value = 3.0
            tex.inputs["Roughness"].default_value = 0.55
            ramp = nt.nodes.new("ShaderNodeValToRGB")
            dark = mix_col(col, (0.015, 0.015, 0.02, 1.0), 0.42 * mottle)
            light = mix_col(col, (1.0, 0.96, 0.9, 1.0), 0.28 * mottle)
            ramp.color_ramp.elements[0].position = 0.32
            ramp.color_ramp.elements[0].color = dark
            ramp.color_ramp.elements[1].position = 0.72
            ramp.color_ramp.elements[1].color = light
            nt.links.new(tex.outputs["Fac"], ramp.inputs["Fac"])
            nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])
        else:
            set_in("Base Color", col)
    # viewport / Workbench display color
    vp_col = col
    if kind == "glow" or kind == "label":
        vp_col = mix_col(col, (1.0, 1.0, 1.0, 1.0), 0.18)
    mat.diffuse_color = vp_col
    mat.roughness = 0.65 if kind not in ("metal",) else 0.35
    mat.metallic = 0.0 if kind != "metal" else 0.65
    return mat


def build_materials(style):
    mats = {}
    label_hex = style["mats"]["label"]
    for key, hx in style["mats"].items():
        if key in GLOW_KEYS:
            kind = "glow"
        elif key == "label":
            kind = "label"
        elif key in METAL_KEYS:
            kind = "metal"
        elif key in ("platform", "wall", "base", "base_top"):
            kind = "flat"
        else:
            kind = "normal"
        mats[key] = make_material(f"{style['id']}_{key}", hx, style, kind)
    if style["id"] == "woodcut":
        # Workbench preview: lift the ink-black palette into readable dark values.
        for key, mat in mats.items():
            c = mat.diffuse_color
            if key in ("platform", "base", "base_top"):
                k = 1.6
            elif key == "wall":
                k = 1.0
            else:
                k = 1.35
            mat.diffuse_color = (min(1.0, c[0] * k), min(1.0, c[1] * k), min(1.0, c[2] * k), 1.0)
    return mats


# ----------------------------------------------------------------------------
# Geometry helpers
# ----------------------------------------------------------------------------

def mesh_from_data(name, verts, faces, recalc=True):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.validate(verbose=False)
    mesh.update()
    if recalc:
        bm = bmesh.new()
        bm.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(mesh)
        bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    return obj


def uv_sphere_data(seg, rings):
    seg = max(4, int(seg))
    rings = max(3, int(rings))
    verts = [(0.0, 0.0, 1.0)]
    for i in range(1, rings):
        theta = math.pi * i / rings
        z = math.cos(theta)
        r = math.sin(theta)
        for j in range(seg):
            phi = 2.0 * math.pi * j / seg
            verts.append((r * math.cos(phi), r * math.sin(phi), z))
    verts.append((0.0, 0.0, -1.0))
    bottom = len(verts) - 1
    faces = []
    first = 1
    for j in range(seg):
        faces.append((0, first + j, first + (j + 1) % seg))
    for i in range(rings - 2):
        a = 1 + i * seg
        b = 1 + (i + 1) * seg
        for j in range(seg):
            jn = (j + 1) % seg
            faces.append((a + j, b + j, b + jn, a + jn))
    last = 1 + (rings - 2) * seg
    for j in range(seg):
        faces.append((bottom, last + (j + 1) % seg, last + j))
    return verts, faces


def cone_data(verts, r1, r2, depth):
    verts = max(3, int(verts))
    z0 = -depth * 0.5
    z1 = depth * 0.5
    vs = []
    faces = []
    if r2 <= 1e-6 and r1 <= 1e-6:
        return [(0.0, 0.0, z0), (0.0, 0.0, z1), (0.001, 0.0, z1)], [(0, 1, 2)]
    if r2 <= 1e-6:
        top = 0
        vs.append((0.0, 0.0, z1))
        bs = 1
        for j in range(verts):
            phi = 2.0 * math.pi * j / verts
            vs.append((r1 * math.cos(phi), r1 * math.sin(phi), z0))
        for j in range(verts):
            faces.append((top, bs + j, bs + (j + 1) % verts))
        faces.append(tuple(bs + j for j in reversed(range(verts))))
        return vs, faces
    if r1 <= 1e-6:
        bs = 0
        vs.append((0.0, 0.0, z0))
        ts = 1
        for j in range(verts):
            phi = 2.0 * math.pi * j / verts
            vs.append((r2 * math.cos(phi), r2 * math.sin(phi), z1))
        for j in range(verts):
            faces.append((bs, ts + (j + 1) % verts, ts + j))
        faces.append(tuple(ts + j for j in range(verts)))
        return vs, faces
    bs = 0
    for j in range(verts):
        phi = 2.0 * math.pi * j / verts
        vs.append((r1 * math.cos(phi), r1 * math.sin(phi), z0))
    ts = verts
    for j in range(verts):
        phi = 2.0 * math.pi * j / verts
        vs.append((r2 * math.cos(phi), r2 * math.sin(phi), z1))
    for j in range(verts):
        jn = (j + 1) % verts
        faces.append((bs + j, bs + jn, ts + jn, ts + j))
    faces.append(tuple(bs + j for j in reversed(range(verts))))
    faces.append(tuple(ts + j for j in range(verts)))
    return vs, faces


def torus_data(major, minor, mseg, nseg):
    verts = []
    for i in range(mseg):
        u = 2.0 * math.pi * i / mseg
        cu, su = math.cos(u), math.sin(u)
        for j in range(nseg):
            v = 2.0 * math.pi * j / nseg
            rr = major + minor * math.cos(v)
            verts.append((rr * cu, rr * su, minor * math.sin(v)))
    faces = []
    for i in range(mseg):
        inext = (i + 1) % mseg
        for j in range(nseg):
            jnext = (j + 1) % nseg
            a = i * nseg + j
            b = inext * nseg + j
            c = inext * nseg + jnext
            d = i * nseg + jnext
            faces.append((a, b, c, d))
    return verts, faces


def box_data():
    v = [(-0.5, -0.5, -0.5), (0.5, -0.5, -0.5), (0.5, 0.5, -0.5), (-0.5, 0.5, -0.5),
         (-0.5, -0.5, 0.5), (0.5, -0.5, 0.5), (0.5, 0.5, 0.5), (-0.5, 0.5, 0.5)]
    f = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
    return v, f


def link_object(mesh_or_data, name):
    if isinstance(mesh_or_data, bpy.types.Object):
        obj = mesh_or_data
    else:
        obj = bpy.data.objects.new(name, mesh_or_data)
        bpy.context.collection.objects.link(obj)
    return obj


class Character:
    def __init__(self, key, style, mats):
        self.key = key
        self.style = style
        self.mats = mats
        self.parts = []
        self.arm = None
        self.mesh_obj = None
        self.name = key

    def set_armature(self, arm):
        self.arm = arm

    def register(self, obj, mat, bone):
        m = self.mats[mat] if isinstance(mat, str) else mat
        obj.data.materials.clear()
        obj.data.materials.append(m)
        vg = obj.vertex_groups.new(name=bone)
        vg.add(list(range(len(obj.data.vertices))), 1.0, "REPLACE")
        if self.style["smooth"]:
            for p in obj.data.polygons:
                p.use_smooth = True
        self.parts.append(obj)
        return obj

    # --- primitives ---
    def sphere(self, name, loc, scale, mat, bone, rot=(0, 0, 0), seg=None, rings=None):
        st = self.style
        if isinstance(scale, (int, float)):
            scale = (scale, scale, scale)
        largest = max(abs(scale[0]), abs(scale[1]), abs(scale[2]))
        tname = f"{self.name}_{name}"
        if st["ico"]:
            sub = 2 if largest >= 0.15 else 1
            bm = bmesh.new()
            bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1.0)
            mesh = bpy.data.meshes.new(tname)
            bm.to_mesh(mesh)
            bm.free()
            obj = bpy.data.objects.new(tname, mesh)
            bpy.context.collection.objects.link(obj)
        else:
            base = seg or st["segments"]
            if largest < 0.040:
                cap = 8
            elif largest < 0.075:
                cap = 10
            elif largest < 0.12:
                cap = 12
            elif largest < 0.20:
                cap = 16
            elif largest < 0.32:
                cap = 20
            else:
                cap = 24
            seg = min(base, cap)
            rings = rings or max(4, int(seg * 0.55) + 1)
            rings = min(rings, max(4, seg // 2 + 1))
            sv, sf = uv_sphere_data(seg, rings)
            obj = mesh_from_data(tname, sv, sf)
        obj.location = loc
        obj.scale = scale
        obj.rotation_euler = rot
        return self.register(obj, mat, bone)

    def cone(self, name, loc, r1, r2, depth, mat, bone, rot=(0, 0, 0), verts=None, scale=None):
        st = self.style
        verts = verts or st["limb_sides"]
        cv, cf = cone_data(verts, r1, r2, depth)
        obj = mesh_from_data(f"{self.name}_{name}", cv, cf)
        obj.location = loc
        obj.rotation_euler = rot
        if scale is not None:
            obj.scale = scale
        return self.register(obj, mat, bone)

    def box(self, name, loc, size, mat, bone, rot=(0, 0, 0)):
        bv, bf = box_data()
        obj = mesh_from_data(f"{self.name}_{name}", bv, bf)
        obj.location = loc
        obj.rotation_euler = rot
        obj.scale = size
        return self.register(obj, mat, bone)

    def cyl(self, name, loc, radius, depth, mat, bone, rot=(0, 0, 0), verts=None, scale=None):
        st = self.style
        verts = verts or st["limb_sides"]
        if st["smooth"]:
            if radius < 0.03:
                cap = 8
            elif radius < 0.06:
                cap = 12
            elif radius < 0.10:
                cap = 16
            elif radius < 0.16:
                cap = 18
            else:
                cap = 24
            verts = min(verts, cap)
        else:
            verts = min(verts, 10)
        cv, cf = cone_data(verts, radius, radius, depth)
        obj = mesh_from_data(f"{self.name}_{name}", cv, cf)
        obj.location = loc
        obj.rotation_euler = rot
        if scale is not None:
            obj.scale = scale
        return self.register(obj, mat, bone)

    def torus(self, name, loc, major, minor, mat, bone, rot=(0, 0, 0), scale=None, mseg=None, nseg=None):
        st = self.style
        if st["smooth"]:
            if major < 0.035:
                capm, capn = 8, 4
            elif major < 0.065:
                capm, capn = 12, 5
            elif major < 0.11:
                capm, capn = 14, 5
            elif major < 0.18:
                capm, capn = 18, 6
            else:
                capm, capn = 22, 6
            mseg = min(mseg or 24, capm)
            nseg = min(nseg or 7, capn)
        else:
            mseg = min(mseg or 10, 12)
            nseg = min(nseg or 5, 6)
        tv, tf = torus_data(major, minor, mseg, nseg)
        obj = mesh_from_data(f"{self.name}_{name}", tv, tf)
        obj.location = loc
        obj.rotation_euler = rot
        if scale is not None:
            obj.scale = scale
        return self.register(obj, mat, bone)

    def ring_between(self, name, p1, p2, t, radius, minor, mat, bone, mseg=None, nseg=None):
        """Torus around a limb segment at parameter t (0..1)."""
        p1 = Vector(p1)
        p2 = Vector(p2)
        d = p2 - p1
        if d.length < 1e-5:
            return None
        st = self.style
        if st["smooth"]:
            if radius < 0.035:
                capm, capn = 8, 4
            elif radius < 0.065:
                capm, capn = 12, 5
            elif radius < 0.11:
                capm, capn = 14, 5
            elif radius < 0.18:
                capm, capn = 18, 6
            else:
                capm, capn = 20, 6
            mseg = min(mseg or 20, capm)
            nseg = min(nseg or 7, capn)
        else:
            mseg = min(mseg or 8, 12)
            nseg = min(nseg or 5, 6)
        loc = p1 + d * t
        tv, tf = torus_data(radius, minor, mseg, nseg)
        obj = mesh_from_data(f"{self.name}_{name}", tv, tf)
        obj.location = loc
        obj.rotation_mode = "QUATERNION"
        obj.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
        return self.register(obj, mat, bone)

    def sphere_between(self, name, p1, p2, t, radius, mat, bone, squash=1.0):
        p1 = Vector(p1)
        p2 = Vector(p2)
        loc = p1 + (p2 - p1) * t
        return self.sphere(name, loc, (radius, radius, radius * squash), mat, bone)

    def cone_between(self, name, p1, p2, r1, r2, mat, bone, verts=None):
        p1 = Vector(p1)
        p2 = Vector(p2)
        d = p2 - p1
        length = d.length
        if length < 1e-5:
            return None
        verts = verts or self.style["limb_sides"]
        rmax = max(r1, r2)
        if self.style["smooth"]:
            if rmax < 0.025:
                cap = 6
            elif rmax < 0.045:
                cap = 8
            elif rmax < 0.080:
                cap = 10
            elif rmax < 0.13:
                cap = 12
            else:
                cap = 14
            verts = min(verts, cap)
        else:
            verts = min(verts, 8)
        cv, cf = cone_data(verts, r1, r2, length)
        obj = mesh_from_data(f"{self.name}_{name}", cv, cf)
        obj.location = (p1 + p2) * 0.5
        obj.rotation_mode = "QUATERNION"
        obj.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
        return self.register(obj, mat, bone)

    def limb(self, name, p1, p2, r1, r2, mat, bone, joints=None):
        self.cone_between(name, p1, p2, r1, r2, mat, bone)
        if joints is None:
            joints = self.style["smooth"]
        if joints:
            self.sphere(name + "_j1", p1, (r1, r1, r1), mat, bone)
            self.sphere(name + "_j2", p2, (r2, r2, r2), mat, bone)

    def slab(self, name, top, bottom, top_size, bottom_size, mat, bone):
        tw, td = top_size
        bw, bd = bottom_size
        t = Vector(top)
        b = Vector(bottom)
        verts = [
            (t.x - tw / 2, t.y - td / 2, t.z), (t.x + tw / 2, t.y - td / 2, t.z),
            (t.x + tw / 2, t.y + td / 2, t.z), (t.x - tw / 2, t.y + td / 2, t.z),
            (b.x - bw / 2, b.y - bd / 2, b.z), (b.x + bw / 2, b.y - bd / 2, b.z),
            (b.x + bw / 2, b.y + bd / 2, b.z), (b.x - bw / 2, b.y + bd / 2, b.z),
        ]
        faces = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
        mesh = bpy.data.meshes.new(f"{self.name}_{name}_mesh")
        mesh.from_pydata(verts, [], faces)
        mesh.update()
        bm = bmesh.new()
        bm.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(mesh)
        bm.free()
        obj = bpy.data.objects.new(f"{self.name}_{name}", mesh)
        bpy.context.collection.objects.link(obj)
        return self.register(obj, mat, bone)

    def join_and_bind(self, location, scale=1.0):
        mesh = bpy.data.meshes.new(f"MESH_{self.name}")
        anchor = bpy.data.objects.new(f"MESH_{self.name}", mesh)
        bpy.context.collection.objects.link(anchor)
        bpy.ops.object.select_all(action="DESELECT")
        for p in self.parts:
            p.select_set(True)
        anchor.select_set(True)
        bpy.context.view_layer.objects.active = anchor
        bpy.ops.object.join()
        anchor.name = f"MESH_{self.name}"
        anchor.data.name = f"MESH_{self.name}"
        # clean vertex groups (all bones are allowed, unused groups removed)
        used = set()
        for p in anchor.data.polygons:
            pass
        for v in anchor.data.vertices:
            for g in v.groups:
                if g.weight > 0.0:
                    used.add(g.group)
        # armature
        mod = anchor.modifiers.new("Armature", "ARMATURE")
        mod.object = self.arm
        anchor.parent = self.arm
        anchor.matrix_parent_inverse = self.arm.matrix_world.inverted()
        self.arm.location = location
        if abs(scale - 1.0) > 1e-5:
            self.arm.scale = (scale, scale, scale)
        self.mesh_obj = anchor
        return self.arm, anchor


def make_armature(name, bones):
    arm_data = bpy.data.armatures.new(f"{name}_arm")
    arm = bpy.data.objects.new(f"RIG_{name}", arm_data)
    bpy.context.collection.objects.link(arm)
    bpy.ops.object.select_all(action="DESELECT")
    arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="EDIT")
    ebs = arm_data.edit_bones
    for bname, (head, tail, parent) in bones.items():
        b = ebs.new(bname)
        b.head = Vector(head)
        b.tail = Vector(tail)
        b.use_connect = False
        if parent:
            b.parent = ebs[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    arm_data.display_type = "OCTAHEDRAL"
    return arm


def human_rig(style):
    L = style["leg"]
    shw = style["shoulder"]
    hs = style["head"]
    hip_z = 0.93 * L
    shoulder_z = hip_z + 0.55
    neck_z = shoulder_z + 0.11
    head_c = Vector((0.0, -0.015, neck_z + 0.18 * hs))
    j = dict(L=L, shw=shw, hs=hs, hip_z=hip_z, shoulder_z=shoulder_z, neck_z=neck_z, head_c=head_c)
    bones = {}
    bones["root"] = ((0, 0, 0), (0, 0, 0.14), None)
    bones["pelvis"] = ((0, 0, hip_z - 0.07), (0, 0, hip_z + 0.05), "root")
    bones["spine"] = ((0, 0, hip_z + 0.05), (0, 0, hip_z + 0.27), "pelvis")
    bones["chest"] = ((0, 0, hip_z + 0.27), (0, 0, shoulder_z + 0.02), "spine")
    bones["neck"] = ((0, 0, shoulder_z + 0.02), (0, 0, neck_z + 0.03), "chest")
    bones["head"] = ((0, 0, neck_z + 0.03), (0, 0, neck_z + 0.42 * hs), "neck")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = Vector((sx * 0.25 * shw, 0.0, shoulder_z - 0.04))
        elb = Vector((sx * 0.39 * shw, -0.015, hip_z + 0.25))
        hand = Vector((sx * 0.43 * shw, -0.10, hip_z - 0.03))
        j[f"sh_{side}"] = sh
        j[f"elb_{side}"] = elb
        j[f"hand_{side}"] = hand
        j[f"toe_{side}"] = Vector((sx * 0.135, -0.19, 0.05))
        bones[f"clavicle.{side}"] = ((sx * 0.055 * shw, 0.0, shoulder_z - 0.015), sh, "chest")
        bones[f"upper_arm.{side}"] = (sh, elb, f"clavicle.{side}")
        bones[f"forearm.{side}"] = (elb, hand, f"upper_arm.{side}")
        bones[f"hand.{side}"] = (hand, hand + Vector((0.0, -0.02, -0.10)), f"forearm.{side}")
        bones[f"weapon.{side}"] = (hand, hand + Vector((0.0, -0.02, 0.38)), f"hand.{side}")
        hipj = Vector((sx * 0.12 * shw, 0.0, hip_z - 0.03))
        knee = Vector((sx * 0.135, 0.0, 0.50 * L))
        ankle = Vector((sx * 0.135, 0.0, 0.10 * L))
        j[f"hip_{side}"] = hipj
        j[f"knee_{side}"] = knee
        j[f"ankle_{side}"] = ankle
        bones[f"thigh.{side}"] = (hipj, knee, "pelvis")
        bones[f"shin.{side}"] = (knee, ankle, f"thigh.{side}")
        bones[f"foot.{side}"] = (ankle, j[f"toe_{side}"], f"shin.{side}")
    j["bones"] = bones
    return j


def troll_rig():
    j = {}
    hip_z, shoulder_z, neck_z = 1.02, 1.63, 1.74
    head_c = Vector((0.0, -0.18, 1.93))
    j["hip_z"] = hip_z
    j["head_c"] = head_c
    bones = {}
    bones["root"] = ((0, 0, 0), (0, 0, 0.18), None)
    bones["pelvis"] = ((0, 0, 0.95), (0, 0, 1.10), "root")
    bones["spine"] = ((0, 0, 1.10), (0, 0.02, 1.40), "pelvis")
    bones["chest"] = ((0, 0.02, 1.40), (0, 0.0, 1.68), "spine")
    bones["neck"] = ((0, -0.02, 1.66), (0, -0.08, 1.82), "chest")
    bones["head"] = ((0, -0.08, 1.82), (0, -0.18, 2.20), "neck")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = Vector((sx * 0.50, 0.02, 1.60))
        elb = Vector((sx * 0.74, -0.12, 1.26))
        hand = Vector((sx * 0.70, -0.24, 0.80))
        hipj = Vector((sx * 0.21, 0.0, 1.00))
        knee = Vector((sx * 0.24, -0.02, 0.52))
        ankle = Vector((sx * 0.24, 0.0, 0.10))
        toe = Vector((sx * 0.24, -0.24, 0.05))
        j[f"sh_{side}"] = sh
        j[f"elb_{side}"] = elb
        j[f"hand_{side}"] = hand
        j[f"hip_{side}"] = hipj
        j[f"knee_{side}"] = knee
        j[f"ankle_{side}"] = ankle
        j[f"toe_{side}"] = toe
        bones[f"clavicle.{side}"] = ((sx * 0.14, 0.02, 1.62), sh, "chest")
        bones[f"upper_arm.{side}"] = (sh, elb, f"clavicle.{side}")
        bones[f"forearm.{side}"] = (elb, hand, f"upper_arm.{side}")
        bones[f"hand.{side}"] = (hand, hand + Vector((0.0, -0.04, -0.15)), f"forearm.{side}")
        bones[f"weapon.{side}"] = (hand, hand + Vector((0.0, -0.02, 0.45)), f"hand.{side}")
        bones[f"thigh.{side}"] = (hipj, knee, "pelvis")
        bones[f"shin.{side}"] = (knee, ankle, f"thigh.{side}")
        bones[f"foot.{side}"] = (ankle, toe, f"shin.{side}")
    j["bones"] = bones
    return j


# ----------------------------------------------------------------------------
# Common human parts
# ----------------------------------------------------------------------------

def vlerp(a, b, t):
    return Vector(a) * (1.0 - t) + Vector(b) * t


def add_hand(c, side, r, glove_mat="leather_dark", palm_mat=None, finger_mat=None, cuff_mat=None, scale=1.0, gauntlet_mat=None, trim_mat=None):
    """Detailed hand: palm, four two-segment fingers, thumb, wrist cuffs and optional gauntlet plates."""
    b = c.style["bulk"]
    sx = 1.0 if side == "L" else -1.0
    elb = r[f"elb_{side}"]
    hand = r[f"hand_{side}"]
    palm_mat = palm_mat or glove_mat
    finger_mat = finger_mat or glove_mat
    palm = hand + Vector((0.0, -0.012, -0.038))
    c.sphere(f"palm_{side}", palm, (0.058 * b * scale, 0.048 * b * scale, 0.076 * b * scale), palm_mat, f"hand.{side}")
    # knuckle ridge
    c.sphere(f"knuckles_{side}", palm + Vector((0.0, -0.018, -0.045 * b * scale)), (0.06 * b * scale, 0.036 * b * scale, 0.028 * b * scale), finger_mat, f"hand.{side}")
    if gauntlet_mat:
        c.sphere(f"gauntlet_back_{side}", palm + Vector((0.0, 0.022 * b, 0.018 * b)), (0.064 * b * scale, 0.05 * b * scale, 0.076 * b * scale), gauntlet_mat, f"hand.{side}")
        for i in range(3):
            c.sphere(f"gauntlet_rivet_{side}_{i}", palm + Vector(((i - 1) * 0.032 * b, 0.060 * b, 0.02 * b)), (0.011, 0.011, 0.011), trim_mat or "gold", f"hand.{side}")
        # articulated finger plates on the back
        for i, ox in enumerate((-0.036, -0.012, 0.012, 0.036)):
            c.sphere(f"gauntlet_knuckle_{side}_{i}", palm + Vector((ox * b * scale, 0.018 * b, -0.052 * b * scale)), (0.024 * b * scale, 0.033 * b * scale, 0.022 * b * scale), gauntlet_mat, f"hand.{side}")
    # four fingers: proximal + distal phalanx + tip
    for i, ox in enumerate((-0.036, -0.012, 0.012, 0.036)):
        ox *= b * scale
        base = palm + Vector((ox, -0.012, -0.062 * b * scale))
        mid = base + Vector((ox * 0.08, -0.030, -0.060 * b * scale))
        tip = mid + Vector((ox * 0.06, -0.022, -0.048 * b * scale))
        c.cone_between(f"finger_{side}_{i}_a", base, mid, 0.0195 * b * scale, 0.017 * b * scale, finger_mat, f"hand.{side}", verts=8 if c.style["smooth"] else 5)
        c.sphere(f"finger_{side}_{i}_knuckle", mid, (0.019 * b * scale, 0.019 * b * scale, 0.019 * b * scale), finger_mat, f"hand.{side}")
        c.cone_between(f"finger_{side}_{i}_b", mid, tip, 0.017 * b * scale, 0.0115 * b * scale, finger_mat, f"hand.{side}", verts=8 if c.style["smooth"] else 5)
        c.sphere(f"finger_{side}_{i}_tip", tip, (0.0135 * b * scale, 0.015 * b * scale, 0.018 * b * scale), finger_mat, f"hand.{side}")
    # thumb on the inner side of the hand
    tb = palm + Vector((-sx * 0.054 * b * scale, -0.010, -0.008 * b * scale))
    tm = tb + Vector((-sx * 0.030 * b * scale, -0.028, -0.030 * b * scale))
    tt = tm + Vector((-sx * 0.012 * b * scale, -0.018, -0.034 * b * scale))
    c.cone_between(f"thumb_{side}_a", tb, tm, 0.023 * b * scale, 0.019 * b * scale, finger_mat, f"hand.{side}", verts=8 if c.style["smooth"] else 5)
    c.cone_between(f"thumb_{side}_b", tm, tt, 0.019 * b * scale, 0.013 * b * scale, finger_mat, f"hand.{side}", verts=8 if c.style["smooth"] else 5)
    c.sphere(f"thumb_{side}_tip", tt, (0.015 * b * scale, 0.017 * b * scale, 0.019 * b * scale), finger_mat, f"hand.{side}")
    if cuff_mat:
        c.ring_between(f"wrist_cuff_{side}", elb, hand, 0.93, 0.063 * b * scale, 0.022 * b * scale, cuff_mat, f"forearm.{side}", mseg=18, nseg=6)
        c.ring_between(f"wrist_cuff2_{side}", elb, hand, 0.86, 0.068 * b * scale, 0.017 * b * scale, cuff_mat, f"forearm.{side}", mseg=18, nseg=6)


def human_legs(c, r, thigh_mat="leather", shin_mat="leather_dark", boot_mat="leather_dark", cuff_mat=None,
               joint_mat=None, knee_guard_mat=None, trim_mat=None, boot_shaft_mat=None, sole_mat=None, boot_bulk=1.0):
    b = c.style["bulk"]
    L = r["L"]
    joint_mat = joint_mat or shin_mat
    sole_mat = sole_mat or boot_mat
    for side in ("L", "R"):
        hip = r[f"hip_{side}"]
        knee = r[f"knee_{side}"]
        ankle = r[f"ankle_{side}"]
        sx = 1.0 if side == "L" else -1.0
        # thigh: hamstring silhouette + hip joint + strap/wrap
        c.cone_between(f"thigh_{side}", hip, knee, 0.112 * b, 0.089 * b, thigh_mat, f"thigh.{side}")
        c.sphere(f"hip_joint_{side}", hip + Vector((sx * 0.005, 0.0, 0.02)), (0.108 * b, 0.112 * b, 0.112 * b), thigh_mat, f"thigh.{side}")
        c.ring_between(f"thigh_strap_{side}", hip, knee, 0.58, 0.100 * b, 0.017 * b, trim_mat or joint_mat, f"thigh.{side}", mseg=18, nseg=6)
        c.box(f"thigh_buckle_{side}", (hip.x + (knee.x - hip.x) * 0.58, hip.y + (knee.y - hip.y) * 0.58 - 0.095 * b, hip.z + (knee.z - hip.z) * 0.58), (0.036, 0.022, 0.036), trim_mat or "gold", f"thigh.{side}")
        # knee joint (contrasting ball/leather) + guard
        c.sphere(f"knee_joint_{side}", knee, (0.088 * b, 0.088 * b, 0.092 * b), joint_mat, f"shin.{side}")
        if knee_guard_mat:
            c.sphere(f"knee_guard_{side}", knee + Vector((0.0, -0.065 * b, 0.008)), (0.088 * b, 0.066 * b, 0.102 * b), knee_guard_mat, f"shin.{side}")
            c.box(f"knee_keel_{side}", (knee.x, knee.y - 0.122 * b, knee.z + 0.005), (0.032, 0.026, 0.11), trim_mat or knee_guard_mat, f"shin.{side}")
        # shin base + boot shaft shell (layered, not a plain tube)
        c.cone_between(f"shin_{side}", knee, ankle, 0.079 * b, 0.063 * b, shin_mat, f"shin.{side}")
        sh_top = vlerp(knee, ankle, 0.17)
        sh_bot = vlerp(knee, ankle, 0.95)
        c.cone_between(f"boot_shaft_{side}", sh_top, sh_bot, 0.090 * b * boot_bulk, 0.070 * b * boot_bulk, boot_shaft_mat or boot_mat, f"shin.{side}")
        c.ring_between(f"boot_cuff_{side}", sh_top, sh_bot, 0.02, 0.094 * b * boot_bulk, 0.024 * b, cuff_mat or boot_mat, f"shin.{side}", mseg=20, nseg=7)
        c.ring_between(f"boot_strap_a_{side}", sh_top, sh_bot, 0.36, 0.084 * b * boot_bulk, 0.013 * b, trim_mat or cuff_mat or boot_mat, f"shin.{side}", mseg=18, nseg=6)
        c.ring_between(f"boot_strap_b_{side}", sh_top, sh_bot, 0.70, 0.076 * b * boot_bulk, 0.013 * b, trim_mat or cuff_mat or boot_mat, f"shin.{side}", mseg=18, nseg=6)
        c.box(f"boot_buckle_a_{side}", (sh_top.x + (sh_bot.x - sh_top.x) * 0.36, sh_top.y + (sh_bot.y - sh_top.y) * 0.36 - 0.083 * b * boot_bulk, sh_top.z + (sh_bot.z - sh_top.z) * 0.36), (0.034, 0.022, 0.032), trim_mat or "gold", f"shin.{side}")
        c.box(f"boot_buckle_b_{side}", (sh_top.x + (sh_bot.x - sh_top.x) * 0.70, sh_top.y + (sh_bot.y - sh_top.y) * 0.70 - 0.076 * b * boot_bulk, sh_top.z + (sh_bot.z - sh_top.z) * 0.70), (0.030, 0.020, 0.028), trim_mat or "gold", f"shin.{side}")
        # ankle joint + boot foot with sole, heel and toe cap
        c.sphere(f"ankle_joint_{side}", ankle, (0.070 * b, 0.072 * b, 0.068 * b), joint_mat, f"foot.{side}")
        c.sphere(f"boot_foot_{side}", (ankle.x, -0.078, 0.076), (0.088 * b * boot_bulk, 0.178 * b * boot_bulk, 0.071 * b), boot_mat, f"foot.{side}")
        c.box(f"boot_sole_{side}", (ankle.x, -0.068, 0.018), (0.174 * b * boot_bulk, 0.36 * b * boot_bulk, 0.034), sole_mat, f"foot.{side}")
        c.sphere(f"boot_toe_{side}", (ankle.x, -0.222 * b * boot_bulk, 0.070), (0.078 * b * boot_bulk, 0.075 * b * boot_bulk, 0.056 * b), knee_guard_mat or boot_mat, f"foot.{side}")
        c.box(f"boot_heel_{side}", (ankle.x, 0.050, 0.050), (0.145 * b * boot_bulk, 0.085, 0.085), sole_mat, f"foot.{side}")


def human_arms(c, r, upper_mat, fore_mat, hand_mat, shoulder_mat=None, shoulder_scale=1.0,
               joint_mat=None, cuff_mat=None, glove_mat=None, finger_mat=None, trim_mat=None,
               gauntlet_mat=None, bracer_mat=None, upper_trim_mat=None, hand_scale=1.0, bracer=True, folds=True):
    b = c.style["bulk"]
    joint_mat = joint_mat or glove_mat or "leather_dark"
    glove_mat = glove_mat or hand_mat
    for side in ("L", "R"):
        sx = 1.0 if side == "L" else -1.0
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # shoulder root on clavicle, upper arm, sleeve folds
        c.sphere(f"shoulder_base_{side}", sh + Vector((sx * 0.01, 0.0, 0.0)), (0.112 * b * shoulder_scale, 0.110 * b, 0.108 * b), shoulder_mat or upper_mat, f"clavicle.{side}")
        c.cone_between(f"upper_arm_{side}", sh, elb, 0.092 * b * shoulder_scale, 0.074 * b, upper_mat, f"upper_arm.{side}")
        c.ring_between(f"armhole_{side}", sh, elb, 0.10, 0.091 * b * shoulder_scale, 0.018 * b, upper_trim_mat or upper_mat, f"upper_arm.{side}", mseg=18, nseg=6)
        if folds:
            c.ring_between(f"sleeve_fold_a_{side}", sh, elb, 0.46, 0.084 * b, 0.015 * b, upper_mat, f"upper_arm.{side}", mseg=16, nseg=6)
            c.ring_between(f"sleeve_fold_b_{side}", sh, elb, 0.70, 0.079 * b, 0.013 * b, upper_mat, f"upper_arm.{side}", mseg=16, nseg=6)
        # elbow joint and pad/couter
        c.sphere(f"elbow_joint_{side}", elb, (0.074 * b, 0.076 * b, 0.076 * b), joint_mat, f"forearm.{side}")
        c.sphere(f"elbow_pad_{side}", elb + Vector((sx * 0.012, 0.016, 0.0)), (0.072 * b, 0.069 * b, 0.078 * b), upper_trim_mat or joint_mat, f"forearm.{side}")
        # forearm anatomy + bracer shell + trim rings + rivets
        c.cone_between(f"forearm_{side}", elb, hand, 0.074 * b, 0.053 * b, fore_mat, f"forearm.{side}")
        if bracer:
            c.cone_between(f"bracer_{side}", vlerp(elb, hand, 0.36), vlerp(elb, hand, 0.86), 0.079 * b, 0.064 * b, bracer_mat or fore_mat, f"forearm.{side}")
            c.ring_between(f"bracer_trim_a_{side}", elb, hand, 0.36, 0.080 * b, 0.015 * b, trim_mat or cuff_mat or fore_mat, f"forearm.{side}", mseg=18, nseg=6)
            c.ring_between(f"bracer_trim_b_{side}", elb, hand, 0.86, 0.065 * b, 0.013 * b, trim_mat or cuff_mat or fore_mat, f"forearm.{side}", mseg=18, nseg=6)
            # rivets on outer side of bracer
            for i, t in enumerate((0.50, 0.62, 0.74)):
                p = vlerp(elb, hand, t)
                c.sphere(f"bracer_rivet_{side}_{i}", (p.x + sx * 0.057 * b, p.y - 0.035 * b, p.z), (0.011, 0.011, 0.011), trim_mat or "gold", f"forearm.{side}")
        add_hand(c, side, r, glove_mat=glove_mat, palm_mat=glove_mat, finger_mat=finger_mat or glove_mat,
                 cuff_mat=cuff_mat, scale=hand_scale, gauntlet_mat=gauntlet_mat, trim_mat=trim_mat)


def add_neck(c, r, skin_mat="troll_skin", collar_mat=None, base_mat=None, gorget_mat=None, scale=1.0, wrap_rings=2):
    """Visible neck column with trapezius, collar/neckline folds and optional gorget rings."""
    b = c.style["bulk"]
    shw = r["shw"]
    sz = r["shoulder_z"]
    neck_z = r["neck_z"]
    # trapezius wedges from neck base to shoulders
    for sx in (1.0, -1.0):
        c.sphere(f"trapezius_{'L' if sx > 0 else 'R'}", (sx * 0.105 * shw * b, 0.022, sz + 0.005), (0.135 * b, 0.108 * b, 0.075 * b), base_mat or collar_mat or skin_mat, "chest")
    # sternum / throat notch base
    c.sphere("neck_base_ball", (0, -0.005, sz - 0.005), (0.090 * b * scale, 0.086 * b * scale, 0.075 * b), skin_mat, "chest")
    neck_bot = Vector((0, 0.0, sz - 0.005))
    neck_top = Vector((0, -0.012, neck_z + 0.070))
    c.cone_between("neck_column", neck_bot, neck_top, 0.074 * b * scale, 0.060 * b * scale, skin_mat, "neck", verts=16 if c.style["smooth"] else 8)
    c.sphere("neck_top_ball", neck_top, (0.064 * b * scale, 0.064 * b * scale, 0.058 * b), skin_mat, "neck")
    # subtle tendons
    for sx in (1.0, -1.0):
        c.cone_between(f"neck_tendon_{'L' if sx > 0 else 'R'}", (sx * 0.045 * b * scale, -0.048 * b * scale, sz + 0.035), (sx * 0.025 * b * scale, -0.052 * b * scale, neck_z + 0.08), 0.017 * b, 0.012 * b, skin_mat, "neck", verts=6 if c.style["smooth"] else 4)
    if collar_mat:
        c.ring_between("collar_roll", neck_bot, neck_top, 0.22, 0.094 * b * scale, 0.027 * b, collar_mat, "chest", mseg=22, nseg=7)
        for i in range(1, wrap_rings + 1):
            t = 0.22 + i * 0.20
            c.ring_between(f"collar_fold_{i}", neck_bot, neck_top, t, (0.090 - i * 0.006) * b * scale, 0.019 * b, collar_mat, "chest" if t < 0.5 else "neck", mseg=20, nseg=6)
    if gorget_mat:
        for i, t in enumerate((0.22, 0.48, 0.74)):
            c.ring_between(f"gorget_{i}", neck_bot, neck_top, t, (0.094 - i * 0.008) * b * scale, 0.024 * b, gorget_mat, "chest" if i == 0 else "neck", mseg=22, nseg=7)
        c.sphere("gorget_front_boss", (0, -0.087 * b, neck_bot.z + 0.045), (0.042, 0.026, 0.046), "gold", "chest")


def human_head(c, r, skin_mat="troll_skin", eye_mat="eye", eye_size=0.027, add_nose=True, add_ears=True, add_mouth=True, hair_mat="leather_dark"):
    hs = r["hs"]
    hc = r["head_c"]
    # cranium, jaw, chin, cheekbones: a face instead of a bare sphere
    c.sphere("head", hc, (0.130 * hs, 0.145 * hs, 0.170 * hs), skin_mat, "head")
    c.sphere("jaw", (hc.x, hc.y - 0.035 * hs, hc.z - 0.092 * hs), (0.102 * hs, 0.108 * hs, 0.078 * hs), skin_mat, "head")
    c.sphere("chin", (hc.x, hc.y - 0.095 * hs, hc.z - 0.135 * hs), (0.048 * hs, 0.044 * hs, 0.038 * hs), skin_mat, "head")
    if add_ears:
        for side, sx in (("L", 1.0), ("R", -1.0)):
            c.sphere(f"ear_{side}", (hc.x + sx * 0.126 * hs, hc.y - 0.002, hc.z + 0.005), (0.031 * hs, 0.024 * hs, 0.055 * hs), skin_mat, "head")
            c.sphere(f"ear_inner_{side}", (hc.x + sx * 0.136 * hs, hc.y - 0.018 * hs, hc.z + 0.005), (0.014 * hs, 0.013 * hs, 0.032 * hs), "leather_dark", "head")
    # brow ridge and nose bridge
    c.sphere("brow_ridge", (hc.x, hc.y - 0.118 * hs, hc.z + 0.062 * hs), (0.105 * hs, 0.050 * hs, 0.034 * hs), skin_mat, "head")
    if add_nose:
        c.box("nose_bridge", (hc.x, hc.y - 0.137 * hs, hc.z + 0.01 * hs), (0.026 * hs, 0.036, 0.072 * hs), skin_mat, "head")
        c.sphere("nose_tip", (hc.x, hc.y - 0.158 * hs, hc.z - 0.026 * hs), (0.031 * hs, 0.038 * hs, 0.035 * hs), skin_mat, "head")
        for sx in (1.0, -1.0):
            c.sphere(f"nostril_{sx}", (hc.x + sx * 0.022 * hs, hc.y - 0.158 * hs, hc.z - 0.048 * hs), (0.016 * hs, 0.018 * hs, 0.014 * hs), skin_mat, "head")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        # cheekbone
        c.sphere(f"cheek_{side}", (hc.x + sx * 0.074 * hs, hc.y - 0.104 * hs, hc.z - 0.038 * hs), (0.050 * hs, 0.046 * hs, 0.050 * hs), skin_mat, "head")
        # eye socket shadow + eyeball + brow
        c.sphere(f"eye_socket_{side}", (hc.x + sx * 0.048 * hs, hc.y - 0.129 * hs, hc.z + 0.025 * hs), (0.039 * hs, 0.024 * hs, 0.031 * hs), "leather_dark", "head")
        c.sphere(f"eye_{side}", (hc.x + sx * 0.048 * hs, hc.y - 0.142 * hs, hc.z + 0.025 * hs), (eye_size, eye_size * 0.72, eye_size), eye_mat, "head")
        c.sphere(f"pupil_{side}", (hc.x + sx * 0.048 * hs, hc.y - 0.155 * hs, hc.z + 0.025 * hs), (eye_size * 0.38, eye_size * 0.35, eye_size * 0.42), "leather_dark", "head")
        c.sphere(f"eyelid_{side}", (hc.x + sx * 0.048 * hs, hc.y - 0.132 * hs, hc.z + 0.055 * hs), (0.044 * hs, 0.028 * hs, 0.015 * hs), skin_mat, "head", rot=(0, 0, sx * 0.10))
        # eyebrow: thick inner end, thin outer end
        c.sphere(f"brow_in_{side}", (hc.x + sx * 0.030 * hs, hc.y - 0.150 * hs, hc.z + 0.076 * hs), (0.038 * hs, 0.017 * hs, 0.014 * hs), hair_mat, "head", rot=(0, 0, sx * 0.16))
        c.sphere(f"brow_out_{side}", (hc.x + sx * 0.080 * hs, hc.y - 0.135 * hs, hc.z + 0.088 * hs), (0.035 * hs, 0.015 * hs, 0.011 * hs), hair_mat, "head", rot=(0, 0, sx * 0.32))
    if add_mouth:
        # lips and mouth line
        c.sphere("upper_lip", (hc.x, hc.y - 0.143 * hs, hc.z - 0.082 * hs), (0.040 * hs, 0.020 * hs, 0.013 * hs), "leather_dark", "head")
        c.sphere("lower_lip", (hc.x, hc.y - 0.139 * hs, hc.z - 0.099 * hs), (0.035 * hs, 0.020 * hs, 0.014 * hs), "leather_dark", "head")


def add_humanoid_torso(c, r, under_mat, chest_mat=None, waist_mat=None, chest_scale=1.0):
    b = c.style["bulk"]
    shw = r["shw"]
    hz = r["hip_z"]
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.19 * shw * b, 0.125 * b, 0.135), waist_mat or under_mat, "pelvis")
    c.sphere("waist", (0, 0, hz + 0.16), (0.165 * shw * b, 0.112 * b, 0.18), under_mat, "spine")
    c.sphere("chest", (0, -0.005, hz + 0.36), (0.235 * shw * b * chest_scale, 0.145 * b * chest_scale, 0.22), chest_mat or under_mat, "chest")
    c.sphere("abdomen", (0, -0.02, hz + 0.04), (0.18 * shw * b, 0.12 * b, 0.13), under_mat, "spine")


def add_sun_disc(c, name, loc, radius, mat_outer="gold", mat_inner="glow_holy", bone="chest", Y_rot=True):
    rot = (math.pi / 2, 0, 0)
    c.cyl(name + "_disc", loc, radius, 0.035, mat_outer, bone, rot=rot, verts=12 if not c.style["smooth"] else 24)
    c.sphere(name + "_center", (loc[0], loc[1] - 0.03, loc[2]), (radius * 0.45, 0.03, radius * 0.45), mat_inner, bone)
    for i in range(8):
        a = i * math.pi / 4
        rr = radius * 1.25
        px = loc[0] + math.cos(a) * rr
        pz = loc[2] + math.sin(a) * rr
        c.box(f"{name}_ray{i}", (px, loc[1], pz), (radius * 0.24, 0.022, radius * 0.075), mat_outer, bone, rot=(0, -a, 0))


# ----------------------------------------------------------------------------
# TROLL
# ----------------------------------------------------------------------------

def build_troll(style, mats):
    r = troll_rig()
    c = Character("troll", style, mats)
    c.set_armature(make_armature("troll", r["bones"]))
    hc = r["head_c"]
    hz = r["hip_z"]

    # torso
    c.sphere("pelvis", (0, 0, 1.02), (0.40, 0.31, 0.28), "troll_skin_dark", "pelvis")
    c.sphere("belly", (0, -0.07, 1.27), (0.45, 0.37, 0.38), "troll_skin", "spine")
    c.sphere("belly_patch", (0, -0.29, 1.23), (0.33, 0.19, 0.27), "troll_belly", "spine")
    c.sphere("chest", (0, 0.01, 1.56), (0.55, 0.38, 0.34), "troll_skin", "chest")
    c.sphere("pec_L", (0.22, -0.24, 1.58), (0.24, 0.15, 0.19), "troll_skin", "chest")
    c.sphere("pec_R", (-0.22, -0.24, 1.58), (0.24, 0.15, 0.19), "troll_skin", "chest")
    c.sphere("hump", (0, 0.24, 1.73), (0.43, 0.28, 0.27), "troll_skin_dark", "chest")
    c.sphere("hump_ridge", (0, 0.36, 1.82), (0.24, 0.19, 0.15), "troll_skin_dark", "chest")
    # trapezius / clavicle masses and a thick visible neck
    c.sphere("trap_L", (0.27, 0.02, 1.66), (0.27, 0.25, 0.17), "troll_skin_dark", "clavicle.L")
    c.sphere("trap_R", (-0.27, 0.02, 1.66), (0.27, 0.25, 0.17), "troll_skin_dark", "clavicle.R")
    c.cone_between("neck_column", (0, -0.03, 1.63), (0, -0.13, 1.87), 0.245, 0.205, "troll_skin", "neck", verts=14 if style["smooth"] else 8)
    c.sphere("neck", (0, -0.05, 1.72), (0.255, 0.235, 0.175), "troll_skin", "neck")
    c.torus("neck_fold1", (0, -0.075, 1.69), 0.235, 0.035, "troll_skin_dark", "neck", rot=(0.25, 0, 0), scale=(1.0, 0.9, 1.0), mseg=20, nseg=6)
    c.torus("neck_fold2", (0, -0.095, 1.76), 0.215, 0.028, "troll_skin_dark", "neck", rot=(0.32, 0, 0), scale=(1.0, 0.9, 1.0), mseg=20, nseg=6)
    # legs: articulated hips, knees, shins and feet
    for side, sx in (("L", 1.0), ("R", -1.0)):
        hip = r[f"hip_{side}"]
        knee = r[f"knee_{side}"]
        ankle = r[f"ankle_{side}"]
        c.cone_between(f"thigh_{side}", hip, knee, 0.205, 0.16, "troll_skin", f"thigh.{side}", verts=16 if style["smooth"] else 8)
        c.sphere(f"hip_joint_{side}", hip + Vector((sx * 0.015, 0.0, 0.03)), (0.215, 0.205, 0.205), "troll_skin", f"thigh.{side}")
        c.ring_between(f"thigh_strap_{side}", hip, knee, 0.62, 0.178, 0.036, "leather", f"thigh.{side}", mseg=18, nseg=6)
        c.sphere(f"knee_joint_{side}", knee, (0.158, 0.162, 0.165), "troll_skin_dark", f"shin.{side}")
        c.sphere(f"kneecap_{side}", knee + Vector((0.0, -0.105, 0.012)), (0.125, 0.095, 0.13), "troll_belly", f"shin.{side}")
        c.cone_between(f"shin_{side}", knee, ankle, 0.155, 0.118, "troll_skin_dark", f"shin.{side}", verts=16 if style["smooth"] else 8)
        c.sphere(f"ankle_joint_{side}", ankle, (0.125, 0.13, 0.115), "troll_skin_dark", f"foot.{side}")
        c.sphere(f"foot_{side}", (sx * 0.25, -0.085, 0.082), (0.17, 0.27, 0.095), "troll_skin_dark", f"foot.{side}")
        c.box(f"foot_sole_{side}", (sx * 0.25, -0.09, 0.018), (0.31, 0.48, 0.035), "leather_dark", f"foot.{side}")
        for i, ox in enumerate((-0.10, 0.0, 0.10)):
            c.sphere(f"toe_{side}_{i}", (sx * 0.25 + ox, -0.33, 0.065), (0.055, 0.085, 0.055), "troll_skin", f"foot.{side}")
            c.cone(f"claw_{side}_{i}", (sx * 0.25 + ox, -0.42, 0.07), 0.04, 0.008, 0.12, "bone", f"foot.{side}", rot=(math.radians(78), 0, 0), verts=6)
        # layered wraps on the shin
        c.ring_between(f"shinwrap_{side}", knee, ankle, 0.46, 0.148, 0.034, "leather", f"shin.{side}", mseg=18, nseg=6)
        c.ring_between(f"shinwrap2_{side}", knee, ankle, 0.62, 0.140, 0.030, "leather_dark", f"shin.{side}", mseg=18, nseg=6)
        c.ring_between(f"shinwrap3_{side}", knee, ankle, 0.78, 0.132, 0.027, "leather", f"shin.{side}", mseg=18, nseg=6)
        c.ring_between(f"ankle_wrap_{side}", knee, ankle, 0.95, 0.125, 0.028, "leather_dark", f"shin.{side}", mseg=16, nseg=6)
    # arms: articulated shoulders, elbows, wrists, fingers
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        c.sphere(f"shoulder_{side}", sh + Vector((sx * 0.03, 0.0, 0.04)), (0.235, 0.225, 0.22), "troll_skin", f"upper_arm.{side}")
        c.cone_between(f"upper_arm_{side}", sh, elb, 0.17, 0.138, "troll_skin", f"upper_arm.{side}", verts=16 if style["smooth"] else 8)
        c.ring_between(f"armhole_{side}", sh, elb, 0.16, 0.175, 0.028, "troll_skin_dark", f"upper_arm.{side}", mseg=18, nseg=6)
        c.sphere(f"elbow_joint_{side}", elb, (0.148, 0.150, 0.148), "troll_skin_dark", f"forearm.{side}")
        c.sphere(f"elbow_pad_{side}", elb + Vector((sx * 0.035, 0.05, 0.0)), (0.125, 0.11, 0.14), "troll_belly", f"forearm.{side}")
        c.cone_between(f"forearm_{side}", elb, hand, 0.14, 0.108, "troll_skin_dark", f"forearm.{side}", verts=16 if style["smooth"] else 8)
        c.sphere(f"hand_{side}", hand, (0.135, 0.125, 0.15), "troll_skin", f"hand.{side}")
        # four fingers and a thumb
        for i, ox in enumerate((-0.078, -0.026, 0.026, 0.078)):
            c.sphere(f"finger_{side}_{i}_a", (hand.x + ox, hand.y - 0.075, hand.z - 0.085), (0.040, 0.052, 0.070), "troll_skin", f"hand.{side}")
            c.sphere(f"finger_{side}_{i}_b", (hand.x + ox, hand.y - 0.115, hand.z - 0.145), (0.034, 0.046, 0.060), "troll_skin", f"hand.{side}")
            c.cone(f"claw_finger_{side}_{i}", (hand.x + ox, hand.y - 0.12, hand.z - 0.205), 0.028, 0.004, 0.075, "bone", f"hand.{side}", rot=(math.radians(172), 0, 0), verts=6)
        c.sphere(f"thumb_{side}_a", (hand.x - sx * 0.115, hand.y - 0.065, hand.z - 0.04), (0.046, 0.068, 0.055), "troll_skin", f"hand.{side}")
        c.sphere(f"thumb_{side}_b", (hand.x - sx * 0.142, hand.y - 0.115, hand.z - 0.092), (0.038, 0.055, 0.050), "troll_skin", f"hand.{side}")
        # layered forearm wraps
        c.ring_between(f"armwrap_{side}", elb, hand, 0.46, 0.136, 0.033, "leather", f"forearm.{side}", mseg=18, nseg=6)
        c.ring_between(f"armwrap2_{side}", elb, hand, 0.60, 0.130, 0.030, "leather_dark", f"forearm.{side}", mseg=18, nseg=6)
        c.ring_between(f"armwrap3_{side}", elb, hand, 0.74, 0.124, 0.028, "leather", f"forearm.{side}", mseg=18, nseg=6)
        c.ring_between(f"wristwrap_{side}", elb, hand, 0.90, 0.118, 0.028, "leather_dark", f"forearm.{side}", mseg=16, nseg=6)
        # glowing rune strips on upper arm
        c.box(f"runearm_{side}", (sh.x * 0.72, -0.155, 1.48), (0.035, 0.03, 0.16), "glow_cyan", f"upper_arm.{side}", rot=(0, 0.3 * sx, 0.25))
        c.box(f"runearm2_{side}", (sh.x * 0.84, -0.13, 1.40), (0.03, 0.03, 0.10), "glow_cyan", f"upper_arm.{side}", rot=(0, -0.4 * sx, 0.2))
        c.sphere(f"shoulder_wart_{side}", sh + Vector((sx * 0.12, -0.13, 0.12)), (0.055, 0.05, 0.045), "troll_skin_dark", f"upper_arm.{side}")
    # arm band (left arm)
    shL = r["sh_L"]
    elbL = r["elb_L"]
    band_pos = shL * 0.55 + elbL * 0.45
    c.torus("armband", (band_pos.x, band_pos.y, band_pos.z), 0.158, 0.032, "gold", "upper_arm.L", scale=(1.0, 0.95, 1.0), mseg=14, nseg=6)

    # head
    c.sphere("head", hc, (0.29, 0.28, 0.25), "troll_skin", "head")
    c.sphere("jaw", (0, -0.30, hc.z - 0.10), (0.235, 0.195, 0.16), "troll_belly", "head")
    c.sphere("muzzle", (0, -0.385, hc.z + 0.015), (0.17, 0.12, 0.09), "troll_skin_dark", "head")
    c.sphere("nose", (0, -0.475, hc.z + 0.02), (0.095, 0.075, 0.07), "troll_skin_dark", "head")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"brow_{side}", (sx * 0.10, -0.39, hc.z + 0.095), (0.12, 0.075, 0.055), "troll_skin_dark", "head", rot=(0, sx * 0.25, 0))
        c.sphere(f"eye_socket_{side}", (sx * 0.10, -0.405, hc.z + 0.045), (0.062, 0.045, 0.052), "troll_skin_dark", "head")
        c.sphere(f"eye_{side}", (sx * 0.10, -0.432, hc.z + 0.045), (0.038, 0.03, 0.032), "eye", "head")
        c.sphere(f"pupil_{side}", (sx * 0.10, -0.458, hc.z + 0.045), (0.016, 0.014, 0.023), "leather_dark", "head")
        c.sphere(f"cheek_wart_{side}", (sx * 0.235, -0.36, hc.z - 0.045), (0.046, 0.036, 0.042), "troll_belly", "head")
        c.sphere(f"cheek_wart2_{side}", (sx * 0.195, -0.39, hc.z - 0.015), (0.024, 0.022, 0.026), "troll_skin_dark", "head")
        # tusks
        c.cone_between(f"tusk_{side}", (sx * 0.135, -0.44, hc.z - 0.115), (sx * 0.185, -0.50, hc.z + 0.10), 0.056, 0.012, "bone", "head", verts=8)
        c.cone_between(f"tooth_{side}", (sx * 0.06, -0.47, hc.z - 0.105), (sx * 0.068, -0.49, hc.z - 0.035), 0.032, 0.01, "bone", "head", verts=6)
        # ears
        c.cone_between(f"ear_{side}", (sx * 0.25, -0.14, hc.z + 0.02), (sx * 0.50, -0.08, hc.z + 0.15), 0.105, 0.012, "troll_skin", "head", verts=8)
        c.cone_between(f"ear_in_{side}", (sx * 0.29, -0.19, hc.z + 0.035), (sx * 0.45, -0.13, hc.z + 0.125), 0.052, 0.008, "troll_skin_dark", "head", verts=6)
    # nostril pits, lips, chin tuft, warts and a battle scar
    for sx in (1.0, -1.0):
        c.sphere(f"nostril_{sx}", (sx * 0.042, -0.535, hc.z + 0.015), (0.024, 0.016, 0.020), "leather_dark", "head")
    c.sphere("upper_lip", (0, -0.505, hc.z - 0.07), (0.13, 0.05, 0.045), "troll_skin_dark", "head")
    c.sphere("lower_lip", (0, -0.48, hc.z - 0.145), (0.125, 0.07, 0.055), "troll_belly", "head")
    c.sphere("chin_wattle1", (0, -0.455, hc.z - 0.21), (0.085, 0.065, 0.07), "troll_skin_dark", "head")
    c.sphere("chin_wattle2", (0, -0.44, hc.z - 0.27), (0.06, 0.05, 0.06), "troll_belly", "head")
    c.box("scar_brow", (0.16, -0.405, hc.z + 0.10), (0.04, 0.024, 0.19), "troll_skin_dark", "head", rot=(0.1, 0.55, 0.3))
    c.box("scar_cheek", (0.18, -0.39, hc.z + 0.005), (0.035, 0.022, 0.12), "troll_belly", "head", rot=(0.1, 0.5, 0.3))
    for i, (x, y, z, s) in enumerate(((-0.13, -0.445, hc.z + 0.20, 0.032), (0.07, -0.42, hc.z + 0.22, 0.026), (-0.045, -0.46, hc.z + 0.19, 0.022))):
        c.sphere(f"forehead_wart_{i}", (x, y, z), (s, s * 0.7, s), "troll_belly", "head")
    # septum ring
    c.torus("nose_ring", (0, -0.535, hc.z - 0.045), 0.062, 0.013, "gold", "head", rot=(math.pi / 2, 0, 0), mseg=14, nseg=6)
    # earring
    c.torus("earring", (0.40, -0.13, hc.z - 0.02), 0.045, 0.014, "gold", "head", rot=(math.pi / 2, 0, 0), mseg=12, nseg=6)
    c.torus("earring2", (0.36, -0.13, hc.z - 0.075), 0.028, 0.010, "gold", "head", rot=(math.pi / 2, 0, 0), mseg=10, nseg=5)
    # hair / moss tuft
    for i, (ox, oy, oz, sc) in enumerate(((-0.12, 0.02, 0.23, 0.11), (0.02, 0.06, 0.25, 0.13), (0.14, 0.03, 0.22, 0.10), (-0.03, 0.16, 0.18, 0.12))):
        c.sphere(f"tuft_{i}", (ox, -0.20 + oy, hc.z + oz), (sc, sc * 0.8, sc * 0.65), "moss", "head")
    # shoulder/back moss clumps
    for i, (x, y, z, sx, sy, sz) in enumerate(((-0.34, 0.26, 1.86, 0.16, 0.12, 0.09), (0.10, 0.32, 1.88, 0.20, 0.13, 0.10), (0.36, 0.22, 1.80, 0.14, 0.12, 0.08), (-0.58, 0.05, 1.78, 0.14, 0.13, 0.08))):
        c.sphere(f"moss_{i}", (x, y, z), (sx, sy, sz), "moss", "chest" if i < 3 else "upper_arm.L")
    # mushrooms on hump/shoulder
    shroom_specs = [(-0.22, 0.36, 1.95, 0.11), (0.26, 0.34, 1.93, 0.09), (-0.56, 0.11, 1.87, 0.085)]
    for i, (x, y, z, s) in enumerate(shroom_specs):
        bone = "chest" if i < 2 else "upper_arm.L"
        c.cyl(f"shroom_stem_{i}", (x, y, z + 0.05), 0.025, 0.12, "bone", bone)
        c.sphere(f"shroom_cap_{i}", (x, y, z + 0.12), (s, s, s * 0.55), "duelist_accent", bone)
        c.sphere(f"shroom_spot_{i}", (x - s * 0.3, y - s * 0.25, z + 0.155), (0.025, 0.02, 0.015), "bone", bone)
    # belt + layered loincloth with stitching
    c.torus("belt", (0, -0.01, 1.075), 0.41, 0.045, "leather_dark", "pelvis", scale=(1.0, 0.82, 1.0), mseg=22, nseg=8)
    c.torus("belt_top", (0, -0.01, 1.115), 0.405, 0.022, "leather", "pelvis", scale=(1.0, 0.82, 1.0), mseg=22, nseg=6)
    c.sphere("buckle", (0, -0.36, 1.075), (0.10, 0.05, 0.085), "gold", "pelvis")
    c.box("buckle_pin", (0, -0.40, 1.075), (0.055, 0.02, 0.02), "leather_dark", "pelvis")
    c.slab("loin_front", (0, -0.34, 1.03), (0, -0.36, 0.58), (0.46, 0.06), (0.52, 0.055), "leather", "pelvis")
    c.slab("loin_front_trim", (0, -0.365, 0.99), (0, -0.385, 0.63), (0.07, 0.035), (0.075, 0.035), "leather_dark", "pelvis")
    c.slab("loin_front_patch", (0.15, -0.37, 0.92), (0.16, -0.38, 0.70), (0.14, 0.03), (0.16, 0.03), "leather_dark", "pelvis")
    c.slab("loin_back", (0, 0.29, 1.03), (0, 0.31, 0.55), (0.46, 0.06), (0.50, 0.05), "leather", "pelvis")
    # fur trim on loincloth
    c.torus("loin_fur", (0, -0.35, 0.61), 0.24, 0.05, "moss", "pelvis", rot=(math.pi / 2, 0, 0), scale=(1.0, 0.35, 1.0), mseg=18, nseg=6)
    c.torus("loin_fur2", (0, -0.35, 0.56), 0.20, 0.045, "moss", "pelvis", rot=(math.pi / 2, 0, 0), scale=(1.0, 0.35, 1.0), mseg=18, nseg=6)
    # chest harness, belt pouch, bone trophies and scars
    c.cone_between("chest_strap", (-0.40, -0.25, 1.66), (0.36, -0.37, 1.15), 0.045, 0.040, "leather_dark", "spine", verts=10 if style["smooth"] else 6)
    c.cone_between("chest_strap2", (0.35, -0.29, 1.65), (-0.33, -0.36, 1.17), 0.034, 0.030, "leather", "spine", verts=10 if style["smooth"] else 6)
    c.sphere("harness_ring", (0.0, -0.405, 1.395), (0.075, 0.035, 0.075), "gold", "spine")
    c.torus("harness_ring_in", (0.0, -0.43, 1.395), 0.048, 0.014, "leather_dark", "spine", rot=(math.pi / 2, 0, 0), mseg=14, nseg=5)
    c.sphere("pouch", (0.34, -0.25, 0.93), (0.13, 0.085, 0.16), "leather", "pelvis")
    c.sphere("pouch_flap", (0.34, -0.31, 0.99), (0.135, 0.052, 0.075), "leather_dark", "pelvis")
    c.sphere("pouch_button", (0.34, -0.365, 0.955), (0.028, 0.018, 0.028), "gold", "pelvis")
    c.cone("hip_fang_a", (-0.35, -0.27, 0.91), 0.042, 0.008, 0.20, "bone", "pelvis", rot=(math.radians(190), 0, 0.15), verts=6)
    c.cone("hip_fang_b", (-0.30, -0.29, 0.94), 0.034, 0.006, 0.15, "bone", "pelvis", rot=(math.radians(185), 0, -0.1), verts=6)
    c.torus("hip_fang_ring", (-0.325, -0.30, 1.0), 0.038, 0.012, "gold", "pelvis", rot=(math.pi / 2, 0, 0), mseg=12, nseg=5)
    for i, (x, y, z, rz) in enumerate(((-0.20, -0.425, 1.36, 0.45), (-0.12, -0.44, 1.29, 0.45), (0.10, -0.43, 1.52, -0.25))):
        c.box(f"scar_body_{i}", (x, y, z), (0.032, 0.022, 0.14), "troll_skin_dark", "spine" if i < 2 else "chest", rot=(0, 0, rz))
    # tooth necklace
    c.torus("necklace", (0, -0.08, 1.69), 0.29, 0.028, "leather", "chest", rot=(math.radians(72), 0, 0), scale=(1.05, 0.9, 1.0), mseg=20, nseg=6)
    for i, ox in enumerate((-0.14, -0.045, 0.05, 0.145)):
        zbase = 1.57 - (0.04 if abs(ox) < 0.06 else 0.0)
        c.cone(f"neck_fang_{i}", (ox, -0.345 - (0.02 if i in (1, 2) else 0), zbase), 0.045, 0.01, 0.15, "bone", "chest", rot=(math.radians(185), 0, 0), verts=6)
    # glowing runes on hump / chest
    c.box("rune_back", (0.02, 0.52, 1.73), (0.42, 0.035, 0.055), "glow_cyan", "chest")
    c.box("rune_back2", (0.06, 0.50, 1.63), (0.045, 0.035, 0.18), "glow_cyan", "chest", rot=(0, 0.2, 0))
    c.box("rune_chest", (0.28, -0.365, 1.54), (0.035, 0.03, 0.16), "glow_cyan", "chest", rot=(0, 0.35, 0))
    # small rune stones embedded on shoulder
    for i, (x, y, z) in enumerate(((-0.55, -0.12, 1.73), (-0.67, -0.02, 1.62))):
        c.sphere(f"runestone_{i}", (x, y, z), (0.055, 0.04, 0.075), "glow_cyan", "upper_arm.L")

    # club in right hand (viewer left)
    hR = r["hand_R"]
    club_x = hR.x + 0.04
    club_y = hR.y - 0.03
    c.cyl("club_shaft", (club_x, club_y, 0.75), 0.06, 1.42, "wood", "weapon.R", verts=10 if style["smooth"] else 6, scale=(1.0, 1.0, 1.0))
    c.cyl("club_grip", (club_x, club_y, 0.82), 0.075, 0.26, "leather_dark", "weapon.R", verts=12 if style["smooth"] else 6)
    for i, gz in enumerate((0.70, 0.77, 0.84, 0.91, 0.98)):
        c.torus(f"club_grip_ring_{i}", (club_x, club_y, gz), 0.074, 0.016, "leather" if i % 2 == 0 else "leather_dark", "weapon.R", mseg=16, nseg=6)
    c.sphere("club_pommel", (club_x, club_y, 0.08), (0.085, 0.085, 0.075), "wood_dark", "weapon.R")
    c.sphere("club_head", (club_x, club_y, 1.54), (0.185, 0.185, 0.29), "wood_dark", "weapon.R")
    c.sphere("club_head_moss", (club_x - 0.05, club_y + 0.08, 1.65), (0.12, 0.10, 0.11), "moss", "weapon.R")
    # wood grain ribs and leather straps over the club head
    for i, (dx, dz, twist) in enumerate(((-0.12, -0.08, 0.35), (0.02, 0.02, -0.2), (0.11, -0.06, 0.25))):
        c.box(f"club_grain_{i}", (club_x + dx * 0.55, club_y - 0.175, 1.54 + dz), (0.032, 0.028, 0.34), "wood", "weapon.R", rot=(0, twist, 0))
    c.torus("club_head_strap", (club_x, club_y, 1.44), 0.19, 0.028, "leather", "weapon.R", mseg=18, nseg=6)
    c.torus("club_head_strap2", (club_x, club_y, 1.62), 0.195, 0.024, "leather_dark", "weapon.R", mseg=18, nseg=6)
    c.cone("club_charm", (club_x + 0.125, club_y - 0.045, 1.18), 0.035, 0.007, 0.17, "bone", "weapon.R", rot=(math.radians(195), 0, 0.25), verts=6)
    c.torus("club_charm_ring", (club_x + 0.09, club_y - 0.03, 1.26), 0.03, 0.011, "gold", "weapon.R", rot=(math.pi / 2, 0, 0), mseg=12, nseg=5)
    for i, (dx, dy, dz, rz) in enumerate(((-0.17, 0.0, 1.55, 0.0), (0.17, -0.02, 1.50, 0.0), (0.02, -0.17, 1.63, 0.0), (-0.03, 0.16, 1.58, 0.0), (0.02, -0.02, 1.83, 0.0))):
        c.cone(f"club_spike_{i}", (club_x + dx, club_y + dy, 1.54 + dz * 0.05 + 0.04), 0.055, 0.01, 0.17, "bone", "weapon.R",
               rot=(math.radians(90) if dy > 0.1 else (-math.radians(90) if dy < -0.1 else 0), 0, rz))
    c.cyl("club_band", (club_x, club_y, 1.36), 0.085, 0.07, "gold", "weapon.R", verts=12 if style["smooth"] else 6)
    c.box("club_rune", (club_x, club_y - 0.185, 1.56), (0.045, 0.03, 0.18), "glow_amber", "weapon.R")

    c.join_and_bind((0, 0, 0), 1.0)
    return c


# ----------------------------------------------------------------------------
# KNIGHT
# ----------------------------------------------------------------------------

def build_knight(style, mats):
    r = human_rig(style)
    c = Character("knight", style, mats)
    c.set_armature(make_armature("knight", r["bones"]))
    b = style["bulk"]
    shw = r["shw"]
    hz = r["hip_z"]
    hs = r["hs"]
    hc = r["head_c"]
    sz = r["shoulder_z"]
    sm = "gold"
    vseg = 16 if style["smooth"] else 8

    # Legs: articulated plate armor over dark padded joints.
    human_legs(c, r, thigh_mat="steel_dark", shin_mat="steel_dark", boot_mat="steel_dark", cuff_mat="steel",
               joint_mat="leather_dark", knee_guard_mat="steel", trim_mat=sm, boot_shaft_mat="steel",
               sole_mat="steel_dark", boot_bulk=1.05)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        hip = r[f"hip_{side}"]
        knee = r[f"knee_{side}"]
        ankle = r[f"ankle_{side}"]
        # cuisses (front thigh plates) with rolled edges and straps
        c.cone_between(f"cuisse_{side}", vlerp(hip, knee, 0.06), vlerp(hip, knee, 0.74), 0.120 * b, 0.095 * b, "steel", f"thigh.{side}", verts=vseg)
        c.ring_between(f"cuisse_top_{side}", hip, knee, 0.08, 0.121 * b, 0.019 * b, sm, f"thigh.{side}", mseg=20, nseg=6)
        c.ring_between(f"cuisse_bot_{side}", hip, knee, 0.73, 0.096 * b, 0.017 * b, "steel_dark", f"thigh.{side}", mseg=20, nseg=6)
        # poleyn wing and side rivet
        c.box(f"poleyn_wing_{side}", (knee.x + sx * 0.092 * b, knee.y - 0.006, knee.z + 0.008), (0.060, 0.050, 0.078), "steel", f"shin.{side}", rot=(0, 0, sx * 0.32))
        c.sphere(f"poleyn_rivet_{side}", (knee.x + sx * 0.065 * b, knee.y - 0.075 * b, knee.z + 0.045), (0.016, 0.014, 0.016), sm, f"shin.{side}")
        # greave ridge + ankle cuff + sabaton lames
        mid_sh = vlerp(knee, ankle, 0.55)
        c.box(f"greave_ridge_{side}", (mid_sh.x, mid_sh.y - 0.083 * b, mid_sh.z), (0.036, 0.028, 0.30), "steel", f"shin.{side}")
        c.ring_between(f"ankle_cuff_{side}", vlerp(knee, ankle, 0.92), ankle, 0.30, 0.075 * b, 0.022 * b, "steel", f"foot.{side}", mseg=18, nseg=6)
        c.box(f"sabaton_plate_{side}", (ankle.x, -0.10 * b, 0.112), (0.135 * b, 0.10, 0.045), "steel", f"foot.{side}", rot=(0.12, 0, 0))
        c.sphere(f"sabaton_rivet_{side}", (ankle.x, -0.165 * b, 0.115), (0.025, 0.022, 0.022), sm, f"foot.{side}")

    # Torso: dark under-armor, steel cuirass, plackart, fauld lames.
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.20 * shw * b, 0.135 * b, 0.14), "steel_dark", "pelvis")
    c.sphere("abdomen_pad", (0, 0, hz + 0.12), (0.175 * shw * b, 0.128 * b, 0.16), "leather_dark", "spine")
    c.sphere("fauld_top", (0, 0, hz + 0.07), (0.225 * shw * b, 0.15 * b, 0.095), "steel", "pelvis")
    c.sphere("waist", (0, 0, hz + 0.19), (0.19 * shw * b, 0.132 * b, 0.17), "steel_dark", "spine")
    c.ring_between("fauld_lame_a", (0, 0, hz + 0.02), (0, 0, hz + 0.21), 0.22, 0.222 * shw * b, 0.026 * b, "steel", "spine", mseg=24, nseg=7)
    c.ring_between("fauld_lame_b", (0, 0, hz + 0.02), (0, 0, hz + 0.21), 0.58, 0.207 * shw * b, 0.024 * b, "steel_dark", "spine", mseg=24, nseg=7)
    c.sphere("chest", (0, -0.012, hz + 0.37), (0.252 * shw * b, 0.162 * b, 0.235), "steel", "chest")
    c.sphere("breast_plate", (0, -0.082, hz + 0.40), (0.198 * shw * b, 0.128 * b, 0.185), "steel", "chest")
    c.sphere("plackart", (0, -0.075, hz + 0.24), (0.168 * shw * b, 0.108 * b, 0.125), "steel_dark", "spine")
    c.box("breast_keel", (0, -0.203 * b, hz + 0.39), (0.036, 0.028, 0.26), "steel", "chest")
    c.ring_between("breast_trim_top", (0, -0.07, hz + 0.43), (0, -0.07, hz + 0.51), 0.5, 0.228 * shw * b, 0.022 * b, sm, "chest", mseg=24, nseg=6)
    # rivets on breastplate
    for i, (ox, oz) in enumerate(((-0.155, 0.46), (0.155, 0.46), (-0.135, 0.30), (0.135, 0.30), (-0.17, 0.385), (0.17, 0.385))):
        c.sphere(f"breast_rivet_{i}", (ox * shw * b, -0.196 * b, hz + oz), (0.016, 0.014, 0.016), sm, "chest")
    # belt, pouch and sheathed dagger on the left hip
    c.torus("belt", (0, 0, hz + 0.13), 0.225 * shw * b, 0.037, "leather_dark", "pelvis", scale=(1.0, 0.76, 1.0), mseg=22, nseg=7)
    c.sphere("buckle", (0, -0.158 * b, hz + 0.13), (0.065, 0.036, 0.060), sm, "pelvis")
    c.box("buckle_gem", (0, -0.19 * b, hz + 0.13), (0.028, 0.02, 0.028), "knight_cloth", "pelvis", rot=(0, 0.78, 0))
    c.sphere("belt_pouch", (-0.20 * shw * b, -0.105 * b, hz + 0.04), (0.095, 0.075, 0.115), "leather", "pelvis")
    c.sphere("belt_pouch_flap", (-0.20 * shw * b, -0.155 * b, hz + 0.085), (0.10, 0.045, 0.052), "leather_dark", "pelvis")
    c.sphere("belt_pouch_stud", (-0.20 * shw * b, -0.19 * b, hz + 0.055), (0.022, 0.018, 0.022), sm, "pelvis")
    c.cone_between("dagger_sheath", (0.22 * shw * b, -0.06, hz + 0.06), (0.27 * shw * b, -0.04, hz - 0.33), 0.038, 0.024, "leather_dark", "pelvis", verts=8 if style["smooth"] else 6)
    c.sphere("dagger_sheath_tip", (0.27 * shw * b, -0.04, hz - 0.34), (0.038, 0.038, 0.05), sm, "pelvis")
    c.box("dagger_hilt", (0.22 * shw * b, -0.06, hz + 0.12), (0.095, 0.04, 0.035), sm, "pelvis")
    c.cyl("dagger_grip", (0.22 * shw * b, -0.06, hz + 0.18), 0.024, 0.11, "leather_dark", "pelvis")
    c.sphere("dagger_pommel", (0.22 * shw * b, -0.06, hz + 0.245), (0.036, 0.036, 0.036), sm, "pelvis")

    # Layered tassets (hip plates) and decorated tabard.
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.slab(f"tasset_front_{side}", (sx * 0.115 * shw * b, -0.155 * b, hz + 0.09), (sx * 0.16 * shw * b, -0.175 * b, hz - 0.24), (0.16, 0.045), (0.19, 0.05), "steel", "pelvis")
        c.slab(f"tasset_front_trim_{side}", (sx * 0.115 * shw * b, -0.185 * b, hz + 0.06), (sx * 0.16 * shw * b, -0.205 * b, hz - 0.24), (0.035, 0.022), (0.042, 0.022), sm, "pelvis")
        c.sphere(f"tasset_rivet_{side}", (sx * 0.125 * shw * b, -0.195 * b, hz - 0.08), (0.022, 0.018, 0.022), sm, "pelvis")
        c.slab(f"tasset_side_{side}", (sx * 0.245 * shw * b, -0.02, hz + 0.07), (sx * 0.31 * shw * b, -0.01, hz - 0.20), (0.045, 0.17), (0.05, 0.21), "steel_dark", "pelvis")
    c.slab("tabard_backing", (0, -0.172 * b, hz + 0.29), (0, -0.19 * b, hz - 0.39), (0.235, 0.025), (0.275, 0.028), sm, "pelvis")
    c.slab("tabard", (0, -0.188 * b, hz + 0.28), (0, -0.205 * b, hz - 0.38), (0.20, 0.03), (0.24, 0.035), "knight_cloth", "pelvis")
    c.slab("tabard_fold", (0.05, -0.212 * b, hz + 0.24), (0.07, -0.225 * b, hz - 0.37), (0.028, 0.024), (0.035, 0.024), "knight_cloth_dark", "pelvis")
    c.slab("tabard_fold2", (-0.055, -0.212 * b, hz + 0.24), (-0.075, -0.225 * b, hz - 0.37), (0.024, 0.024), (0.03, 0.024), "knight_cloth_dark", "pelvis")
    # heraldic sun in a diamond on the tabard
    c.sphere("tabard_emblem", (0, -0.232 * b, hz + 0.05), (0.073, 0.022, 0.073), sm, "pelvis")
    c.box("tabard_emblem_diamond", (0, -0.25 * b, hz + 0.05), (0.05, 0.02, 0.05), "knight_cloth_dark", "pelvis", rot=(0, 0.78, 0))
    c.sphere("chest_emblem", (0, -0.21 * b, hz + 0.42), (0.072, 0.03, 0.085), sm, "chest")
    c.sphere("chest_emblem_core", (0, -0.232 * b, hz + 0.42), (0.040, 0.028, 0.050), "knight_cloth_dark", "chest")

    # Back cape with folds, lining, and shoulder clasps.
    c.slab("cape", (0, 0.158 * b, sz + 0.015), (0, 0.235 * b, hz - 0.47), (0.52 * b, 0.045), (0.74 * b, 0.055), "knight_cloth_dark", "chest")
    c.slab("cape_lining", (0, 0.185 * b, sz - 0.02), (0, 0.26 * b, hz - 0.47), (0.44 * b, 0.03), (0.64 * b, 0.035), "knight_cloth", "chest")
    for i, ox in enumerate((-0.18, -0.06, 0.06, 0.18)):
        c.slab(f"cape_fold_{i}", (ox * b, 0.205 * b, sz - 0.04), (ox * 1.45 * b, 0.285 * b, hz - 0.48), (0.06, 0.028), (0.085, 0.028), "knight_cloth_dark" if i % 2 == 0 else "knight_cloth", "chest")
    c.slab("cape_hem", (0, 0.272 * b, hz - 0.455), (0, 0.278 * b, hz - 0.49), (0.68 * b, 0.02), (0.74 * b, 0.02), sm, "chest")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"cape_clasp_{side}", (sx * 0.185 * shw * b, -0.145 * b, sz - 0.01), (0.055, 0.04, 0.055), sm, "chest")
        c.sphere(f"cape_clasp_gem_{side}", (sx * 0.185 * shw * b, -0.175 * b, sz - 0.01), (0.025, 0.022, 0.025), "knight_cloth", "chest")

    # Visible neck / gorget / mail aventail.
    add_neck(c, r, skin_mat="steel_dark", base_mat="leather_dark", gorget_mat="steel", scale=1.06)
    c.sphere("aventail", (0, 0.075 * hs, r["neck_z"] - 0.015), (0.155 * hs, 0.135 * hs, 0.135 * hs), "steel_dark", "neck")
    c.sphere("aventail_front", (0, -0.055 * hs, r["neck_z"] - 0.045), (0.125 * hs, 0.075 * hs, 0.09 * hs), "steel_dark", "neck")

    # Arms: articulated harness with layered pauldrons, besagews, couters, vambraces, gauntlets.
    human_arms(c, r, "steel", "steel_dark", "steel_dark", shoulder_mat="steel_dark", shoulder_scale=1.04,
               joint_mat="leather_dark", cuff_mat="steel", glove_mat="steel_dark", finger_mat="steel_dark",
               trim_mat=sm, gauntlet_mat="steel", bracer_mat="steel", upper_trim_mat="steel", hand_scale=1.05)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # layered shoulder plates
        c.sphere(f"pauldron_lower_{side}", sh + Vector((sx * 0.075, 0.0, 0.005)), (0.158 * b, 0.150 * b, 0.090 * b), "steel_dark", f"upper_arm.{side}")
        c.torus(f"pauldron_lower_rim_{side}", (sh.x + sx * 0.075, sh.y, sh.z - 0.015), 0.145 * b, 0.018 * b, "steel", f"upper_arm.{side}", scale=(1.0, 0.95, 1.0), mseg=20, nseg=6)
        c.sphere(f"pauldron_dome_{side}", sh + Vector((sx * 0.025, 0.0, 0.060)), (0.172 * b, 0.162 * b, 0.102 * b), "steel", f"upper_arm.{side}")
        c.torus(f"pauldron_rim_{side}", (sh.x + sx * 0.025, sh.y, sh.z + 0.060), 0.156 * b, 0.022 * b, sm, f"upper_arm.{side}", scale=(1.0, 0.95, 1.0), mseg=22, nseg=6)
        c.sphere(f"pauldron_boss_{side}", sh + Vector((sx * 0.185, -0.02, 0.075)), (0.050, 0.047, 0.050), sm, f"upper_arm.{side}")
        c.box(f"pauldron_ridge_{side}", (sh.x + sx * 0.03, 0.0, sh.z + 0.155), (0.04, 0.23 * b, 0.035), sm, f"upper_arm.{side}", rot=(0, 0, sx * 0.18))
        # haute-piece (upright neck guard on the shoulder)
        c.box(f"haute_piece_{side}", (sh.x - sx * 0.055, 0.025, sh.z + 0.135), (0.045, 0.17 * b, 0.16), "steel", f"clavicle.{side}", rot=(0.0, -sx * 0.24, 0.0))
        c.box(f"haute_piece_trim_{side}", (sh.x - sx * 0.072, 0.018, sh.z + 0.208), (0.036, 0.18 * b, 0.028), sm, f"clavicle.{side}", rot=(0.0, -sx * 0.24, 0.0))
        # pauldron rivets
        for i, (dx, dy, dz) in enumerate(((0.03, -0.145, 0.075), (0.10, -0.125, 0.095), (0.14, -0.07, 0.13))):
            c.sphere(f"pauldron_rivet_{side}_{i}", (sh.x + sx * dx, sh.y + dy * b, sh.z + dz), (0.015, 0.014, 0.015), sm, f"upper_arm.{side}")
        # besagew (armpit rondel)
        c.cyl(f"besagew_{side}", (sh.x + sx * 0.095 * b, sh.y - 0.095 * b, sh.z - 0.125), 0.070 * b, 0.034, "steel", f"upper_arm.{side}", rot=(math.pi / 2, 0, 0), verts=vseg)
        c.sphere(f"besagew_boss_{side}", (sh.x + sx * 0.095 * b, sh.y - 0.125 * b, sh.z - 0.125), (0.028, 0.022, 0.028), sm, f"upper_arm.{side}")
        # elbow fan / couter wing and rivet
        c.box(f"couter_wing_{side}", (elb.x + sx * 0.078 * b, elb.y + 0.035 * b, elb.z + 0.005), (0.065 * b, 0.095 * b, 0.085 * b), "steel", f"forearm.{side}", rot=(0.2, sx * 0.2, 0.15))
        c.sphere(f"couter_rivet_{side}", (elb.x + sx * 0.03 * b, elb.y - 0.072 * b, elb.z + 0.02), (0.022, 0.02, 0.022), sm, f"forearm.{side}")
        # vambrace ridge plate + wrist guard
        mid = vlerp(elb, hand, 0.60)
        c.box(f"vambrace_ridge_{side}", (mid.x + sx * 0.012, mid.y - 0.074 * b, mid.z), (0.034, 0.03, 0.20), "steel", f"forearm.{side}", rot=(0.0, 0.15, 0.08 * sx))
        c.sphere(f"gauntlet_rivet_{side}", (hand.x, hand.y - 0.07 * b, hand.z - 0.03), (0.022, 0.018, 0.022), sm, f"hand.{side}")

    # Helmet: layered brow, visor, bevor, cheek plates, comb, plume, rivets.
    c.sphere("helm", hc, (0.152 * hs, 0.170 * hs, 0.185 * hs), "steel", "head")
    c.sphere("helm_brow", (0, hc.y - 0.128 * hs, hc.z + 0.085 * hs), (0.153 * hs, 0.078 * hs, 0.055 * hs), "steel", "head")
    c.torus("helm_brow_trim", (0, hc.y - 0.015 * hs, hc.z + 0.062 * hs), 0.148 * hs, 0.022, sm, "head", scale=(1.0, 1.06, 1.0), mseg=24 if style["smooth"] else 10, nseg=6, rot=(0.16, 0, 0))
    c.cyl("helm_rim", (0, hc.y, hc.z - 0.105 * hs), 0.160 * hs, 0.055, "steel_dark", "head", verts=24 if style["smooth"] else 8)
    c.box("visor_slit", (hc.x, hc.y - 0.160 * hs, hc.z + 0.02 * hs), (0.198 * hs, 0.034, 0.040), "leather_dark", "head")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"eye_{side}", (hc.x + sx * 0.050 * hs, hc.y - 0.180 * hs, hc.z + 0.02 * hs), (0.022, 0.015, 0.017), "glow_amber", "head")
        c.sphere(f"cheek_plate_{side}", (hc.x + sx * 0.098 * hs, hc.y - 0.085 * hs, hc.z - 0.060 * hs), (0.072 * hs, 0.100 * hs, 0.092 * hs), "steel_dark", "head")
        c.sphere(f"cheek_rivet_{side}", (hc.x + sx * 0.105 * hs, hc.y - 0.165 * hs, hc.z - 0.040 * hs), (0.015, 0.013, 0.015), sm, "head")
    c.sphere("bevor", (0, hc.y - 0.085 * hs, hc.z - 0.105 * hs), (0.112 * hs, 0.105 * hs, 0.060 * hs), "steel", "head")
    c.box("bevor_ridge", (0, hc.y - 0.180 * hs, hc.z - 0.105 * hs), (0.030, 0.030, 0.072), sm, "head")
    c.box("helm_ridge", (hc.x, hc.y, hc.z + 0.185 * hs), (0.035, 0.265 * hs, 0.055), "steel_dark", "head")
    for i, oz in enumerate((-0.060, -0.080, -0.100)):
        c.box(f"breath_{i}", (hc.x - 0.072 * hs, hc.y - 0.150 * hs, hc.z + oz * hs), (0.020, 0.022, 0.013), "leather_dark", "head")
        c.box(f"breath2_{i}", (hc.x + 0.072 * hs, hc.y - 0.150 * hs, hc.z + oz * hs), (0.020, 0.022, 0.013), "leather_dark", "head")
    for i, (ox, oz) in enumerate(((-0.11, 0.13), (0.11, 0.13), (-0.13, 0.04), (0.13, 0.04))):
        c.sphere(f"helm_rivet_{i}", (ox * hs, hc.y - 0.135 * hs, hc.z + oz * hs), (0.016, 0.014, 0.016), sm, "head")
    # layered plume: overlapping feather lobes
    for i in range(7):
        t = i / 6.0
        pz = hc.z + 0.225 * hs + math.sin(t * math.pi) * 0.11
        py = hc.y + 0.17 * hs - t * 0.36 * hs
        sc = 0.088 - 0.035 * abs(t - 0.45)
        c.sphere(f"plume_{i}", (hc.x, py, pz), (0.068, sc * 1.75, sc), "knight_cloth", "head")
        c.sphere(f"plume_hi_{i}", (hc.x - 0.012, py - 0.01, pz + 0.022), (0.038, sc * 1.35, sc * 0.55), "knight_cloth_dark", "head")

    # Shield on left forearm: layered steel rim, enamel face, heraldic chevron, rivets.
    elbowL = r["elb_L"]
    handL = r["hand_L"]
    shield_c = Vector((handL.x + 0.11, handL.y - 0.23, elbowL.z + 0.06))
    rot_y = (math.pi / 2, 0, 0)
    sverts = 8 if not style["smooth"] else 28
    c.cyl("shield_base", shield_c, 0.255, 0.06, "steel_dark", "forearm.L", rot=rot_y, verts=sverts, scale=(1.0, 1.16, 1.0))
    c.cyl("shield_face", (shield_c.x, shield_c.y - 0.038, shield_c.z), 0.215, 0.04, "knight_cloth", "forearm.L", rot=rot_y, verts=sverts, scale=(1.0, 1.16, 1.0))
    c.cyl("shield_inner", (shield_c.x, shield_c.y - 0.060, shield_c.z), 0.170, 0.032, "knight_cloth_dark", "forearm.L", rot=rot_y, verts=sverts, scale=(1.0, 1.16, 1.0))
    c.torus("shield_rim", (shield_c.x, shield_c.y - 0.02, shield_c.z), 0.245, 0.026, sm, "forearm.L", rot=rot_y, scale=(1.0, 1.16, 1.0), mseg=28 if style["smooth"] else 10, nseg=6)
    c.box("shield_chevron_l", (shield_c.x - 0.070, shield_c.y - 0.086, shield_c.z + 0.02), (0.045, 0.028, 0.27), sm, "forearm.L", rot=(0, -0.50, 0))
    c.box("shield_chevron_r", (shield_c.x + 0.070, shield_c.y - 0.086, shield_c.z + 0.02), (0.045, 0.028, 0.27), sm, "forearm.L", rot=(0, 0.50, 0))
    c.sphere("shield_boss", (shield_c.x, shield_c.y - 0.095, shield_c.z), (0.078, 0.048, 0.078), sm, "forearm.L")
    for i, (ox, oz) in enumerate(((-0.145, 0.13), (0.145, 0.13), (-0.145, -0.13), (0.145, -0.13), (0.0, 0.205), (0.0, -0.205))):
        c.sphere(f"shield_rivet_{i}", (shield_c.x + ox, shield_c.y - 0.085, shield_c.z + oz), (0.018, 0.014, 0.018), sm, "forearm.L")

    # Sword in the right hand: fullered blade, winged crossguard, wrapped grip, gem pommel.
    handR = r["hand_R"]
    sx0 = handR.x - 0.03
    sy0 = handR.y - 0.03
    base_z = handR.z + 0.02
    c.cyl("sword_grip", (sx0, sy0, base_z + 0.08), 0.028, 0.25, "leather_dark", "weapon.R", verts=12 if style["smooth"] else 6)
    for i, gz in enumerate((-0.035, 0.005, 0.045, 0.085, 0.125, 0.165)):
        c.torus(f"sword_grip_wrap_{i}", (sx0, sy0, base_z + gz + 0.02), 0.031, 0.009, "leather", "weapon.R", mseg=14, nseg=5)
    c.sphere("sword_pommel", (sx0, sy0, base_z - 0.072), (0.050, 0.050, 0.050), sm, "weapon.R")
    c.sphere("sword_pommel_gem", (sx0, sy0 - 0.036, base_z - 0.072), (0.024, 0.024, 0.024), "knight_cloth", "weapon.R")
    c.box("sword_guard", (sx0, sy0, base_z + 0.215), (0.27, 0.045, 0.042), sm, "weapon.R")
    for side, sgn in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"sword_quillon_{side}", (sx0 + sgn * 0.145, sy0, base_z + 0.222), (0.034, 0.034, 0.045), sm, "weapon.R")
        c.cone(f"sword_quillon_tip_{side}", (sx0 + sgn * 0.165, sy0, base_z + 0.252), 0.026, 0.004, 0.07, sm, "weapon.R", rot=(0, sgn * 0.5, 0), verts=6)
    c.sphere("sword_guard_gem", (sx0, sy0 - 0.032, base_z + 0.215), (0.028, 0.022, 0.028), "knight_cloth", "weapon.R")
    c.slab("sword_blade", (sx0, sy0, base_z + 0.86), (sx0, sy0, base_z + 0.23), (0.008, 0.020), (0.032, 0.092), "steel", "weapon.R")
    c.slab("sword_blade_edge", (sx0, sy0, base_z + 0.80), (sx0, sy0, base_z + 0.25), (0.012, 0.012), (0.028, 0.055), "steel_dark", "weapon.R")
    c.slab("sword_fuller", (sx0, sy0 - 0.018, base_z + 0.78), (sx0, sy0 - 0.018, base_z + 0.25), (0.005, 0.014), (0.009, 0.028), "steel_dark", "weapon.R")

    c.join_and_bind((0, 0, 0), 1.0)
    return c
# ----------------------------------------------------------------------------
# DUELIST
# ----------------------------------------------------------------------------

def build_duelist(style, mats):
    r = human_rig(style)
    c = Character("duelist", style, mats)
    c.set_armature(make_armature("duelist", r["bones"]))
    b = style["bulk"] * 0.95
    shw = r["shw"]
    hz = r["hip_z"]
    hs = r["hs"]
    hc = r["head_c"]
    sz = r["shoulder_z"]
    acc = "duelist_accent"
    vseg = 16 if style["smooth"] else 8

    # Legs: slim trousers, padded knees, cuffed cavalier boots with buckles.
    human_legs(c, r, thigh_mat="duelist_dark", shin_mat="duelist_dark", boot_mat="leather_dark", cuff_mat="leather",
               joint_mat="leather_dark", knee_guard_mat="leather", trim_mat=acc, boot_shaft_mat="leather_dark",
               sole_mat="leather_dark", boot_bulk=1.0)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        hip = r[f"hip_{side}"]
        knee = r[f"knee_{side}"]
        # trouser side stripe, knee buckle and boot top fold-over cuff
        c.box(f"trouser_stripe_{side}", (hip.x + sx * 0.098 * b, hip.y - 0.01, (hip.z + knee.z) * 0.5), (0.022, 0.032, (hip.z - knee.z) * 0.74), acc, f"thigh.{side}", rot=(0, 0.04 * sx, 0))
        c.sphere(f"knee_buckle_{side}", (knee.x, knee.y - 0.135 * b, knee.z + 0.02), (0.036, 0.020, 0.048), "gold", f"shin.{side}")
        top = vlerp(knee, r[f"ankle_{side}"], 0.17)
        c.torus(f"boot_fold_{side}", (top.x, top.y, top.z - 0.015), 0.098 * b, 0.028 * b, "leather", f"shin.{side}", scale=(1.0, 0.95, 1.0), mseg=18, nseg=6)
        c.sphere(f"boot_spur_{side}", (r[f"ankle_{side}"].x, 0.115, 0.085), (0.045, 0.035, 0.035), "gold", f"foot.{side}")

    # Torso: dark waistcoat, white shirt with ruffles, layered collar, sash.
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.18 * shw * b, 0.118 * b, 0.13), "duelist_dark", "pelvis")
    c.sphere("waist", (0, 0, hz + 0.16), (0.156 * shw * b, 0.105 * b, 0.18), "leather_dark", "spine")
    c.sphere("chest", (0, -0.006, hz + 0.36), (0.218 * shw * b, 0.136 * b, 0.216), "duelist", "chest")
    c.sphere("shirt", (0, -0.088 * b, hz + 0.36), (0.105 * shw * b, 0.082 * b, 0.16), "bone", "chest")
    # waistcoat buttons
    for i in range(4):
        c.sphere(f"waistcoat_button_{i}", (0, -0.168 * b, hz + 0.29 - i * 0.062), (0.017, 0.014, 0.017), "gold", "spine" if i > 1 else "chest")
    # lapels: accent-edged panels framing the shirt
    for sx in (1.0, -1.0):
        c.slab(f"lapel_{sx}", (sx * 0.095 * shw * b, -0.128 * b, hz + 0.47), (sx * 0.035 * shw * b, -0.155 * b, hz + 0.19), (0.07, 0.035), (0.045, 0.03), "duelist_dark", "chest")
        c.slab(f"lapel_trim_{sx}", (sx * 0.132 * shw * b, -0.138 * b, hz + 0.46), (sx * 0.072 * shw * b, -0.162 * b, hz + 0.19), (0.018, 0.028), (0.014, 0.025), acc, "chest")
        c.sphere(f"lapel_pin_{sx}", (sx * 0.105 * shw * b, -0.16 * b, hz + 0.40), (0.024, 0.018, 0.024), "gold", "chest")
    # shirt ruffles down the placket
    for i in range(4):
        c.sphere(f"ruffle_{i}", (0, -0.142 * b, hz + 0.36 - i * 0.052), (0.046, 0.034, 0.030), "bone", "spine" if i > 1 else "chest")
    # sash / waist wrap and coat belt
    c.torus("sash", (0, 0, hz + 0.135), 0.182 * shw * b, 0.043, acc, "pelvis", scale=(1.0, 0.76, 1.0), mseg=22, nseg=7, rot=(0.06, 0.0, 0.0))
    c.torus("belt_over_sash", (0, 0, hz + 0.105), 0.19 * shw * b, 0.026, "leather_dark", "pelvis", scale=(1.0, 0.77, 1.0), mseg=22, nseg=6)
    c.sphere("sash_buckle", (0.035, -0.145 * b, hz + 0.125), (0.060, 0.038, 0.072), "gold", "pelvis")
    c.sphere("sash_buckle_gem", (0.035, -0.18 * b, hz + 0.125), (0.028, 0.020, 0.034), "duelist", "pelvis")
    c.slab("sash_tail", (-0.09 * shw * b, -0.135 * b, hz + 0.10), (-0.15 * shw * b, -0.165 * b, hz - 0.30), (0.085, 0.035), (0.10, 0.035), acc, "pelvis")
    c.slab("sash_tail2", (-0.04 * shw * b, -0.14 * b, hz + 0.09), (-0.07 * shw * b, -0.17 * b, hz - 0.24), (0.065, 0.032), (0.075, 0.032), "duelist_dark", "pelvis")

    # Long coat: layered skirt panels, pleated back tail, lining and gold trim.
    c.slab("coat_back", (0, 0.125 * b, hz + 0.15), (0, 0.23 * b, hz - 0.56), (0.34 * b, 0.045), (0.58 * b, 0.06), "duelist", "pelvis")
    c.slab("coat_back_lining", (0, 0.148 * b, hz + 0.10), (0, 0.255 * b, hz - 0.55), (0.24 * b, 0.03), (0.42 * b, 0.04), "duelist_dark", "pelvis")
    for i, ox in enumerate((-0.16, -0.05, 0.06, 0.17)):
        c.slab(f"coat_pleat_{i}", (ox * shw * b, 0.165 * b, hz + 0.11), (ox * 1.75 * b, 0.275 * b, hz - 0.56), (0.055, 0.028), (0.075, 0.03), "duelist" if i % 2 == 0 else "duelist_dark", "pelvis")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.slab(f"coat_tail_{side}", (sx * 0.155 * shw * b, 0.025, hz + 0.13), (sx * 0.31 * shw * b, 0.10, hz - 0.44), (0.155 * b, 0.05), (0.25 * b, 0.058), "duelist", "pelvis")
        c.slab(f"coat_tail_trim_{side}", (sx * 0.22 * shw * b, 0.07, hz + 0.02), (sx * 0.38 * shw * b, 0.12, hz - 0.44), (0.032, 0.03), (0.045, 0.03), acc, "pelvis")
        c.slab(f"coat_front_{side}", (sx * 0.122 * shw * b, -0.112 * b, hz + 0.13), (sx * 0.205 * shw * b, -0.15 * b, hz - 0.35), (0.11 * b, 0.035), (0.155 * b, 0.04), "duelist", "pelvis")
        c.slab(f"coat_front_trim_{side}", (sx * 0.175 * shw * b, -0.132 * b, hz + 0.08), (sx * 0.265 * shw * b, -0.17 * b, hz - 0.35), (0.028, 0.03), (0.038, 0.03), acc, "pelvis")
        c.sphere(f"coat_button_top_{side}", (sx * 0.128 * shw * b, -0.158 * b, hz + 0.19), (0.026, 0.018, 0.026), "gold", "pelvis")
        c.sphere(f"coat_button_bot_{side}", (sx * 0.145 * shw * b, -0.166 * b, hz + 0.08), (0.022, 0.016, 0.022), "gold", "pelvis")
    # belt accessories: pouch, scroll case, small flask
    c.sphere("hip_pouch", (0.20 * shw * b, -0.07, hz + 0.01), (0.075, 0.065, 0.105), "leather", "pelvis")
    c.sphere("hip_pouch_flap", (0.20 * shw * b, -0.118 * b, hz + 0.055), (0.082, 0.035, 0.048), "leather_dark", "pelvis")
    c.sphere("hip_pouch_button", (0.20 * shw * b, -0.148 * b, hz + 0.03), (0.022, 0.018, 0.022), "gold", "pelvis")
    c.cyl("scroll_case", (-0.19 * shw * b, 0.02, hz - 0.02), 0.038, 0.27, "leather", "pelvis", rot=(0.08, 0.12, 0.0), verts=12 if style["smooth"] else 6)
    c.ring_between("scroll_case_band1", (-0.19 * shw * b, 0.02, hz + 0.10), (-0.19 * shw * b, 0.02, hz - 0.14), 0.25, 0.040, 0.010, acc, "pelvis", mseg=14, nseg=5)
    c.ring_between("scroll_case_band2", (-0.19 * shw * b, 0.02, hz + 0.10), (-0.19 * shw * b, 0.02, hz - 0.14), 0.70, 0.040, 0.010, acc, "pelvis", mseg=14, nseg=5)

    # Visible neck, cravat ruffles and ribbon: no mannequin gap.
    add_neck(c, r, skin_mat="troll_skin", base_mat="duelist", scale=0.98)
    for i, (ox, oz, sw) in enumerate(((0.0, 0.03, 0.0), (-0.024, 0.012, 0.10), (0.024, 0.012, -0.10), (0.0, -0.018, 0.0), (-0.018, -0.04, 0.08), (0.018, -0.04, -0.08))):
        c.sphere(f"cravat_ruffle_{i}", (ox * b, -0.092 * b - abs(ox) * 0.25, sz + oz), (0.078 * b, 0.052 * b, 0.042 * b), "bone", "chest", rot=(0, 0, sw))
    c.torus("cravat_ribbon", (0, -0.085 * b, sz + 0.018), 0.072 * b, 0.024 * b, acc, "chest", scale=(1.0, 0.65, 1.0), rot=(0.25, 0, 0), mseg=18, nseg=6)
    c.sphere("cravat_pin", (0, -0.135 * b, sz + 0.018), (0.036, 0.026, 0.036), "gold", "chest")
    c.sphere("cravat_pin_gem", (0, -0.162 * b, sz + 0.018), (0.018, 0.014, 0.018), "duelist", "chest")
    for sx in (1.0, -1.0):
        c.slab(f"cravat_tail_{sx}", (sx * 0.025 * b, -0.135 * b, sz - 0.01), (sx * 0.075 * b, -0.16 * b, sz - 0.21), (0.07, 0.03), (0.085, 0.03), "bone", "chest")

    # High upturned collar framing the neck and jaw.
    for sx in (1.0, -1.0):
        c.box(f"collar_flap_{sx}", (sx * 0.115 * b, 0.035, sz + 0.155), (0.085, 0.09, 0.22), "duelist", "chest", rot=(-0.30, 0.0, sx * 0.28))
        c.box(f"collar_flap_trim_{sx}", (sx * 0.145 * b, 0.005, sz + 0.205), (0.068, 0.078, 0.026), acc, "chest", rot=(-0.30, 0.0, sx * 0.28))
        c.box(f"collar_lapel_{sx}", (sx * 0.075 * b, -0.105 * b, sz + 0.100), (0.075, 0.045, 0.16), "duelist_dark", "chest", rot=(-0.38, 0.0, sx * 0.25))

    # Arms with puffed sleeves, elbow folds, cuffed gloves.
    human_arms(c, r, "duelist", "leather", "leather_dark", shoulder_mat="duelist_dark", shoulder_scale=0.98,
               joint_mat="leather_dark", cuff_mat=acc, glove_mat="leather_dark", finger_mat="leather_dark",
               trim_mat=acc, bracer_mat="leather", upper_trim_mat="duelist_dark", hand_scale=0.98)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # puffed upper sleeve bulge and cuff ruffles
        mid_up = vlerp(sh, elb, 0.45)
        c.sphere(f"sleeve_puff_{side}", mid_up + Vector((sx * 0.012, 0.0, 0.0)), (0.105 * b, 0.100 * b, 0.135 * b), "duelist", f"upper_arm.{side}")
        for i, t in enumerate((0.50, 0.62, 0.74)):
            c.ring_between(f"sleeve_cut_{side}_{i}", sh, elb, t, (0.102 - i * 0.004) * b, 0.015 * b, "duelist_dark" if i == 1 else "duelist", f"upper_arm.{side}", mseg=18, nseg=6)
        for i, t in enumerate((0.30, 0.42, 0.54)):
            c.ring_between(f"cuff_ruffle_{side}_{i}", elb, hand, t, (0.088 - i * 0.004) * b, 0.021 * b, "bone" if i == 1 else acc, f"forearm.{side}", mseg=18, nseg=6)
        # epaulette: dome + fringe + button
        c.sphere(f"epaulette_{side}", sh + Vector((sx * 0.04, 0.0, 0.055)), (0.132 * b, 0.125 * b, 0.072 * b), acc, f"upper_arm.{side}")
        c.torus(f"epaulette_trim_{side}", (sh.x + sx * 0.04, sh.y, sh.z + 0.042), 0.118 * b, 0.017 * b, "gold", f"upper_arm.{side}", scale=(1.0, 0.95, 1.0), mseg=18, nseg=6)
        c.sphere(f"epaulette_button_{side}", sh + Vector((sx * 0.155, -0.02, 0.06)), (0.032, 0.029, 0.032), "gold", f"upper_arm.{side}")
        for i in range(4):
            fx = sh.x + sx * (0.03 + i * 0.032) * b
            c.cone(f"epaulette_fringe_{side}_{i}", (fx, -0.012, sh.z + 0.005), 0.014, 0.008, 0.075, acc, f"upper_arm.{side}", rot=(math.pi, 0, 0), verts=6)

    # Asymmetric half-cape from the left shoulder with layered folds and trim.
    shL = r["sh_L"]
    c.slab("half_cape", (shL.x + 0.02, 0.085, sz - 0.005), (shL.x + 0.11, 0.225, hz - 0.36), (0.26, 0.035), (0.47, 0.048), "duelist_dark", "chest")
    c.slab("half_cape_inner", (shL.x + 0.015, 0.062, sz - 0.02), (shL.x + 0.085, 0.20, hz - 0.35), (0.17, 0.03), (0.33, 0.035), "duelist", "chest")
    c.slab("half_cape_trim", (shL.x + 0.09, 0.10, sz - 0.04), (shL.x + 0.205, 0.245, hz - 0.36), (0.035, 0.03), (0.05, 0.03), acc, "chest")
    for i, ox in enumerate((0.05, 0.13, 0.21)):
        c.slab(f"half_cape_fold_{i}", (shL.x + ox, 0.105, sz - 0.06), (shL.x + ox * 1.8, 0.255, hz - 0.34), (0.04, 0.024), (0.055, 0.026), "duelist_dark" if i != 1 else "duelist", "chest")
    c.sphere("half_cape_brooch", (shL.x + 0.015, -0.13, sz - 0.005), (0.055, 0.035, 0.055), "gold", "chest")
    c.sphere("half_cape_brooch_gem", (shL.x + 0.015, -0.163, sz - 0.005), (0.028, 0.024, 0.028), acc, "chest")

    # Head and expressive duelist face (open lower face, domino mask, moustache, goatee).
    human_head(c, r, skin_mat="troll_skin", eye_mat="eye", eye_size=0.026, add_mouth=False, hair_mat="leather_dark")
    # domino mask across the eyes + trim
    c.sphere("domino_mask", (0, hc.y - 0.148 * hs, hc.z + 0.024 * hs), (0.118 * hs, 0.036 * hs, 0.050 * hs), "leather_dark", "head")
    c.box("domino_mask_bridge", (0, hc.y - 0.180 * hs, hc.z + 0.022 * hs), (0.045 * hs, 0.028, 0.028), "leather_dark", "head")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"mask_eye_{side}", (hc.x + sx * 0.050 * hs, hc.y - 0.172 * hs, hc.z + 0.025 * hs), (0.030, 0.018, 0.020), "bone", "head")
        c.sphere(f"mask_pupil_{side}", (hc.x + sx * 0.050 * hs, hc.y - 0.186 * hs, hc.z + 0.024 * hs), (0.013, 0.012, 0.013), "leather_dark", "head")
        c.box(f"mask_trim_{side}", (hc.x + sx * 0.055 * hs, hc.y - 0.172 * hs, hc.z + 0.058 * hs), (0.085 * hs, 0.016, 0.010), acc, "head", rot=(0, 0, sx * 0.12))
        # curled moustache: tapered cones curling upward at tips
        c.cone_between(f"moustache_a_{side}", (sx * 0.012 * hs, hc.y - 0.155 * hs, hc.z - 0.070 * hs), (sx * 0.072 * hs, hc.y - 0.158 * hs, hc.z - 0.074 * hs), 0.018 * hs, 0.014 * hs, "leather_dark", "head", verts=6)
        c.cone_between(f"moustache_b_{side}", (sx * 0.072 * hs, hc.y - 0.158 * hs, hc.z - 0.074 * hs), (sx * 0.110 * hs, hc.y - 0.150 * hs, hc.z - 0.052 * hs), 0.014 * hs, 0.005 * hs, "leather_dark", "head", verts=6)
    # mouth with a smirk, lower lip, pointed goatee
    c.box("mouth_line", (0.006, hc.y - 0.143 * hs, hc.z - 0.096 * hs), (0.050 * hs, 0.018, 0.010), "leather_dark", "head", rot=(0, 0.10, 0))
    c.sphere("lower_lip", (0, hc.y - 0.139 * hs, hc.z - 0.110 * hs), (0.034 * hs, 0.020, 0.014), "leather_dark", "head")
    c.cone("goatee", (0, hc.y - 0.118 * hs, hc.z - 0.195 * hs), 0.052 * hs, 0.008, 0.16 * hs, "leather_dark", "head", rot=(math.radians(172), 0, 0), verts=8 if style["smooth"] else 6)
    c.cone("goatee_side_l", (0.045 * hs, hc.y - 0.105 * hs, hc.z - 0.155 * hs), 0.030 * hs, 0.006, 0.10 * hs, "leather_dark", "head", rot=(math.radians(170), 0, 0.18), verts=6)
    c.cone("goatee_side_r", (-0.045 * hs, hc.y - 0.105 * hs, hc.z - 0.155 * hs), 0.030 * hs, 0.006, 0.10 * hs, "leather_dark", "head", rot=(math.radians(170), 0, -0.18), verts=6)
    # hair curls at the temples/back and a thin scar on one cheek
    for i, (ox, oy, oz, sc) in enumerate(((0.12, 0.02, 0.04, 0.06), (-0.12, 0.02, 0.04, 0.06), (0.125, 0.05, -0.03, 0.055), (-0.125, 0.05, -0.03, 0.055), (0.06, 0.12, 0.06, 0.075), (-0.06, 0.12, 0.06, 0.075), (0.0, 0.14, 0.0, 0.08))):
        c.sphere(f"hair_curl_{i}", (ox * hs, hc.y + oy * hs, hc.z + oz * hs), (sc * hs, sc * hs * 0.9, sc * hs * 1.15), "leather_dark", "head")
    c.box("cheek_scar", (0.086 * hs, hc.y - 0.12 * hs, hc.z - 0.04 * hs), (0.012, 0.016, 0.065 * hs), "duelist_accent", "head", rot=(0, 0.32, 0))
    c.torus("earring", (0.135 * hs, hc.y - 0.01 * hs, hc.z - 0.055 * hs), 0.028 * hs, 0.009 * hs, "gold", "head", rot=(math.pi / 2, 0, 0), mseg=14, nseg=5)

    # Wide-brimmed duelist hat: layered brim, pinched crown, hat band, feathers and brooch.
    hat_z = hc.z + 0.172 * hs
    brim_r = 0.345 * hs
    c.cyl("hat_brim_lower", (0, hc.y - 0.015, hat_z - 0.010), brim_r * 0.98, 0.032, "leather_dark", "head", verts=32 if style["smooth"] else 10, scale=(1.0, 1.04, 1.0), rot=(0.045, 0.02, 0.0))
    c.cyl("hat_brim_upper", (0, hc.y - 0.015, hat_z + 0.012), brim_r, 0.030, "duelist", "head", verts=32 if style["smooth"] else 10, scale=(1.0, 1.04, 1.0), rot=(-0.03, 0.0, 0.0))
    c.torus("hat_brim_trim", (0, hc.y - 0.015, hat_z + 0.012), brim_r * 0.97, 0.022, acc, "head", scale=(1.0, 1.04, 1.0), rot=(-0.03, 0.0, 0.0), mseg=34 if style["smooth"] else 12, nseg=6)
    c.torus("hat_brim_stitch", (0, hc.y - 0.015, hat_z + 0.028), brim_r * 0.76, 0.010, "gold", "head", scale=(1.0, 1.04, 1.0), rot=(-0.03, 0.0, 0.0), mseg=30 if style["smooth"] else 10, nseg=5)
    # crown: base ring + tall tapered cone + pinched top lobes
    c.cyl("hat_crown_base", (0, hc.y - 0.01, hat_z + 0.075), 0.185 * hs, 0.10, "duelist", "head", verts=24 if style["smooth"] else 8)
    c.cone("hat_crown", (0, hc.y - 0.01, hat_z + 0.185), 0.178 * hs, 0.128 * hs, 0.22, "duelist", "head", verts=24 if style["smooth"] else 8)
    c.torus("hat_crown_crease", (0, hc.y - 0.01, hat_z + 0.235), 0.118 * hs, 0.026, "duelist_dark", "head", mseg=22 if style["smooth"] else 8, nseg=6)
    c.torus("hat_band", (0, hc.y - 0.01, hat_z + 0.055), 0.187 * hs, 0.026, acc, "head", mseg=26 if style["smooth"] else 8, nseg=6)
    c.box("hat_band_buckle", (0, hc.y - 0.196 * hs, hat_z + 0.052), (0.062 * hs, 0.03, 0.056 * hs), "gold", "head")
    c.sphere("hat_band_gem", (0, hc.y - 0.215 * hs, hat_z + 0.052), (0.024 * hs, 0.018, 0.026 * hs), "duelist", "head")
    # tall feathers: quills + vanes in two colours
    feather_specs = [(0.255, 0.02, 0.45, 0.062, 0.33, acc, 0.38), (0.215, 0.035, 0.41, 0.048, 0.28, "bone", 0.48), (0.165, 0.05, 0.36, 0.038, 0.22, "duelist_dark", 0.58)]
    for i, (fx, fy, fz, fw, fl, mat, rz) in enumerate(feather_specs):
        top = Vector((fx * hs, hc.y + fy * hs, hat_z + fz * hs))
        bot = Vector(((fx - fl * 0.42 * math.sin(rz)) * hs, hc.y + (fy + 0.02) * hs, hat_z + (fz - fl * 0.62) * hs))
        c.cone_between(f"feather_quill_{i}", bot, top, 0.012 * hs, 0.006 * hs, "bone", "head", verts=5)
        c.slab(f"feather_vane_{i}", top, bot + (top - bot) * 0.15, (fw * hs, 0.035 * hs), (fw * 0.35 * hs, 0.025 * hs), mat, "head")
        c.slab(f"feather_vane_b_{i}", top - Vector((0.03 * hs, 0.0, 0.045 * hs)), bot + (top - bot) * 0.22, (fw * 0.55 * hs, 0.03), (fw * 0.25 * hs, 0.02), mat, "head")
    c.sphere("hat_brooch", (0.155 * hs, hc.y - 0.145 * hs, hat_z + 0.08), (0.048, 0.036, 0.048), "gold", "head")
    c.sphere("hat_brooch_gem", (0.155 * hs, hc.y - 0.175 * hs, hat_z + 0.08), (0.024, 0.020, 0.024), acc, "head")

    # Rapier in the right hand, swept hilt, knuckle bow and gem pommel.
    handR = r["hand_R"]
    p0 = Vector((handR.x - 0.02, handR.y - 0.04, handR.z - 0.02))
    p1 = Vector((handR.x - 0.40, handR.y - 0.11, handR.z + 1.02))
    c.cone_between("rapier_blade", p0 + Vector((0, 0, 0.14)), p1, 0.023, 0.007, "steel", "weapon.R", verts=10 if style["smooth"] else 5)
    c.cone_between("rapier_blade_tip", p1 - (p1 - (p0 + Vector((0, 0, 0.14)))) * 0.06, p1 + Vector((-0.02, -0.004, 0.07)), 0.012, 0.002, "steel", "weapon.R", verts=6)
    c.cone_between("rapier_blade_back", p0 + Vector((0, 0, 0.15)), p1 - Vector((0.06, 0.015, 0.14)), 0.012, 0.008, "steel_dark", "weapon.R", verts=6)
    c.cyl("rapier_grip", (p0.x, p0.y, p0.z + 0.04), 0.026, 0.17, "leather_dark", "weapon.R")
    for i, gz in enumerate((-0.02, 0.015, 0.05, 0.085, 0.12)):
        c.torus(f"rapier_grip_wrap_{i}", (p0.x, p0.y, p0.z + gz), 0.028, 0.008, acc, "weapon.R", mseg=12, nseg=5)
    c.sphere("rapier_pommel", (p0.x, p0.y, p0.z - 0.070), (0.048, 0.048, 0.048), "gold", "weapon.R")
    c.sphere("rapier_pommel_gem", (p0.x, p0.y - 0.038, p0.z - 0.070), (0.024, 0.022, 0.024), acc, "weapon.R")
    c.torus("rapier_guard", (p0.x, p0.y, p0.z + 0.135), 0.088, 0.022, acc, "weapon.R", rot=(math.radians(68), 0, 0), mseg=18, nseg=6)
    c.torus("rapier_cup", (p0.x, p0.y, p0.z + 0.130), 0.060, 0.036, "gold", "weapon.R", mseg=18, nseg=6)
    c.box("rapier_quillon", (p0.x, p0.y, p0.z + 0.142), (0.21, 0.038, 0.03), "gold", "weapon.R")
    for side, sgn in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"rapier_quillon_ball_{side}", (p0.x + sgn * 0.115, p0.y, p0.z + 0.142), (0.032, 0.032, 0.032), "gold", "weapon.R")
    # knuckle bow: curved multi-segment guard from crossguard to pommel
    bow_pts = [Vector((p0.x + 0.02, p0.y - 0.105, p0.z + 0.14)), Vector((p0.x + 0.05, p0.y - 0.145, p0.z + 0.05)), Vector((p0.x + 0.05, p0.y - 0.135, p0.z - 0.045)), Vector((p0.x + 0.025, p0.y - 0.055, p0.z - 0.075))]
    for i in range(len(bow_pts) - 1):
        c.cone_between(f"rapier_bow_{i}", bow_pts[i], bow_pts[i + 1], 0.017, 0.017, "gold", "weapon.R", verts=7 if style["smooth"] else 5)
    # side ring of the swept hilt
    c.torus("rapier_side_ring", (p0.x - 0.095, p0.y - 0.035, p0.z + 0.13), 0.058, 0.017, acc, "weapon.R", rot=(math.radians(90), 0.0, 0.35), mseg=16, nseg=5)

    # Parrying dagger in the left hand: blade down, crescent guard, wrapped grip.
    handL = r["hand_L"]
    d0 = Vector((handL.x + 0.02, handL.y - 0.04, handL.z + 0.04))
    d1 = Vector((handL.x + 0.15, handL.y - 0.09, handL.z - 0.45))
    c.cone_between("dagger_blade", d0, d1, 0.036, 0.008, "steel", "weapon.L", verts=10 if style["smooth"] else 5)
    c.cone_between("dagger_full", d0 + (d1 - d0) * 0.1, d1 - (d1 - d0) * 0.08, 0.010, 0.005, "steel_dark", "weapon.L", verts=6)
    c.box("dagger_guard", (d0.x, d0.y, d0.z + 0.03), (0.16, 0.045, 0.035), acc, "weapon.L")
    c.torus("dagger_guard_ring", (d0.x + 0.085, d0.y, d0.z + 0.03), 0.045, 0.015, "gold", "weapon.L", rot=(math.radians(90), 0, 0.2), mseg=14, nseg=5)
    c.cyl("dagger_grip", (d0.x, d0.y, d0.z + 0.105), 0.025, 0.125, "leather_dark", "weapon.L")
    for i, gz in enumerate((0.075, 0.105, 0.135)):
        c.torus(f"dagger_grip_wrap_{i}", (d0.x, d0.y, d0.z + gz), 0.027, 0.007, acc, "weapon.L", mseg=12, nseg=5)
    c.sphere("dagger_pommel", (d0.x, d0.y, d0.z + 0.185), (0.039, 0.039, 0.039), "gold", "weapon.L")
    c.sphere("dagger_pommel_gem", (d0.x, d0.y - 0.030, d0.z + 0.185), (0.018, 0.016, 0.018), acc, "weapon.L")

    c.join_and_bind((0, 0, 0), 1.0)
    return c
# ----------------------------------------------------------------------------
# RANGER
# ----------------------------------------------------------------------------

def build_ranger(style, mats):
    r = human_rig(style)
    c = Character("ranger", style, mats)
    c.set_armature(make_armature("ranger", r["bones"]))
    b = style["bulk"]
    shw = r["shw"]
    hz = r["hip_z"]
    hs = r["hs"]
    hc = r["head_c"]
    sz = r["shoulder_z"]
    acc = "ranger_accent"
    vseg = 16 if style["smooth"] else 8

    # Legs: trail trousers, leather knee pads, laced boots with cuffs.
    human_legs(c, r, thigh_mat="ranger_dark", shin_mat="leather", boot_mat="leather_dark", cuff_mat="ranger",
               joint_mat="leather_dark", knee_guard_mat="leather", trim_mat=acc, boot_shaft_mat="leather",
               sole_mat="leather_dark", boot_bulk=1.02)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        hip = r[f"hip_{side}"]
        knee = r[f"knee_{side}"]
        ankle = r[f"ankle_{side}"]
        # thigh wrap and stitched knee pad straps
        c.ring_between(f"thigh_wrap_a_{side}", hip, knee, 0.36, 0.106 * b, 0.024 * b, "leather", f"thigh.{side}", mseg=18, nseg=6)
        c.ring_between(f"thigh_wrap_b_{side}", hip, knee, 0.70, 0.095 * b, 0.018 * b, "ranger", f"thigh.{side}", mseg=18, nseg=6)
        c.box(f"thigh_wrap_tail_{side}", (hip.x + sx * 0.095 * b, hip.y - 0.03, hip.z - 0.07), (0.035, 0.028, 0.16), "leather", f"thigh.{side}", rot=(0.1, 0.18 * sx, 0.08))
        c.torus(f"knee_strap_{side}", (knee.x, knee.y, knee.z), 0.089 * b, 0.018 * b, "leather_dark", f"shin.{side}", rot=(math.pi / 2, 0, 0), scale=(1.0, 0.82, 1.0), mseg=18, nseg=5)
        c.sphere(f"knee_stud_{side}", (knee.x, knee.y - 0.12 * b, knee.z + 0.02), (0.028, 0.02, 0.03), acc, f"shin.{side}")
        # boot laces: criss-cross thin cones across the shin
        top = vlerp(knee, ankle, 0.22)
        bot = vlerp(knee, ankle, 0.86)
        for i in range(4):
            t = 0.14 + i * 0.22
            p_l = Vector((top.x + 0.045 * b, top.y, top.z)) * (1 - t) + Vector((bot.x + 0.045 * b, bot.y, bot.z)) * t
            p_r = Vector((top.x - 0.045 * b, top.y, top.z)) * (1 - t) + Vector((bot.x - 0.045 * b, bot.y, bot.z)) * t
            p_l.y -= 0.085 * b
            p_r.y -= 0.085 * b
            c.cone_between(f"lace_a_{side}_{i}", p_l, p_r + Vector((0, -0.004, -0.035)), 0.008, 0.008, "bone", f"shin.{side}", verts=5)
            c.cone_between(f"lace_b_{side}_{i}", p_r, p_l + Vector((0, -0.004, -0.035)), 0.008, 0.008, "bone", f"shin.{side}", verts=5)
        c.box(f"boot_tongue_{side}", (top.x + (bot.x - top.x) * 0.35, top.y - 0.084 * b, top.z + (bot.z - top.z) * 0.35), (0.07 * b, 0.025, 0.20), "leather", f"shin.{side}")
        c.sphere(f"boot_toe_cap_{side}", (ankle.x, -0.245 * b, 0.068), (0.079 * b, 0.070 * b, 0.055 * b), acc, f"foot.{side}")

    # Torso: tunic, reinforced leather cuirass, bandolier and belt kit.
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.195 * shw * b, 0.13 * b, 0.135), "leather_dark", "pelvis")
    c.sphere("waist", (0, 0, hz + 0.16), (0.17 * shw * b, 0.118 * b, 0.18), "ranger_dark", "spine")
    c.sphere("chest", (0, -0.006, hz + 0.36), (0.238 * shw * b, 0.15 * b, 0.22), "leather", "chest")
    c.sphere("cuirass_front", (0, -0.080 * b, hz + 0.37), (0.17 * shw * b, 0.105 * b, 0.19), "leather", "chest")
    c.sphere("tunic_bib", (0, -0.12 * b, hz + 0.40), (0.075 * shw * b, 0.06 * b, 0.13), "ranger", "chest")
    # leather scales/lames on the cuirass flanks
    for sx in (1.0, -1.0):
        for i, oz in enumerate((0.46, 0.39, 0.32)):
            c.sphere(f"cuirass_lame_{sx}_{i}", (sx * 0.165 * shw * b, -0.105 * b, hz + oz), (0.072 * b, 0.04 * b, 0.055), "leather_dark" if i % 2 == 0 else "leather", "chest")
    # bandolier with buckles and three small pouches
    c.cone_between("bandolier_top", (-0.165 * shw * b, -0.12 * b, sz - 0.015), (0.155 * shw * b, -0.145 * b, hz + 0.12), 0.038, 0.036, "leather_dark", "chest", verts=10 if style["smooth"] else 6)
    for i, t in enumerate((0.24, 0.50, 0.76)):
        p = vlerp(Vector((-0.165 * shw * b, -0.12 * b, sz - 0.015)), Vector((0.155 * shw * b, -0.145 * b, hz + 0.12)), t)
        c.sphere(f"bandolier_pouch_{i}", (p.x, p.y - 0.035, p.z), (0.055, 0.04, 0.065), "leather", "chest")
        c.sphere(f"bandolier_pouch_flap_{i}", (p.x, p.y - 0.068, p.z + 0.028), (0.058, 0.025, 0.035), "leather_dark", "chest")
        c.sphere(f"bandolier_pouch_stud_{i}", (p.x, p.y - 0.09, p.z + 0.005), (0.016, 0.013, 0.016), acc, "chest")
    c.sphere("bandolier_ring", (-0.02, -0.155 * b, hz + 0.37), (0.045, 0.03, 0.045), "gold", "chest")
    c.ring_between("bandolier_ring_in", (-0.02, -0.16, hz + 0.39), (-0.02, -0.16, hz + 0.35), 0.5, 0.026, 0.009, "leather_dark", "chest", mseg=12, nseg=5)
    # belt, buckle, pouches, coil of rope, hunting horn and knife
    c.torus("belt", (0, 0, hz + 0.12), 0.205 * shw * b, 0.041, "leather_dark", "pelvis", scale=(1.0, 0.76, 1.0), mseg=24, nseg=7)
    c.torus("belt_second", (0, 0, hz + 0.085), 0.212 * shw * b, 0.024, "leather", "pelvis", scale=(1.0, 0.76, 1.0), rot=(0.05, 0.06, 0.0), mseg=24, nseg=6)
    c.sphere("buckle", (0.01, -0.164 * b, hz + 0.12), (0.062, 0.038, 0.062), "gold", "pelvis")
    c.box("buckle_slot", (0.01, -0.19 * b, hz + 0.12), (0.028, 0.02, 0.028), "leather_dark", "pelvis", rot=(0, 0.78, 0))
    c.sphere("hip_pouch", (0.20 * shw * b, -0.06, hz + 0.02), (0.085, 0.075, 0.12), "leather", "pelvis")
    c.sphere("hip_pouch_flap", (0.20 * shw * b, -0.118 * b, hz + 0.075), (0.09, 0.035, 0.052), "leather_dark", "pelvis")
    c.sphere("hip_pouch_button", (0.20 * shw * b, -0.154 * b, hz + 0.045), (0.023, 0.018, 0.023), acc, "pelvis")
    # coiled rope on right hip (three tori)
    for i in range(3):
        c.torus(f"rope_coil_{i}", (-0.205 * shw * b, -0.03 + i * 0.022, hz + 0.025 - i * 0.02), 0.076 * b, 0.016, "bone", "pelvis", rot=(math.radians(78), 0.2, 0.15 + i * 0.06), scale=(1.0, 1.2, 1.0), mseg=16, nseg=5)
    c.torus("rope_tie", (-0.245 * shw * b, -0.02, hz + 0.01), 0.022, 0.010, "leather_dark", "pelvis", rot=(math.radians(10), 0, 0), mseg=10, nseg=5)
    # hunting horn
    horn_base = Vector((0.145 * shw * b, -0.126 * b, hz + 0.03))
    horn_mid = Vector((0.23 * shw * b, -0.16 * b, hz - 0.10))
    horn_tip = Vector((0.18 * shw * b, -0.19 * b, hz - 0.22))
    c.cone_between("horn_a", horn_base, horn_mid, 0.028, 0.038, "bone", "pelvis", verts=10 if style["smooth"] else 6)
    c.cone_between("horn_b", horn_mid, horn_tip, 0.038, 0.075, "bone", "pelvis", verts=10 if style["smooth"] else 6)
    c.torus("horn_mouth", horn_tip, 0.075, 0.014, "gold", "pelvis", rot=(0.6, 0.2, 0.0), mseg=16, nseg=6)
    c.torus("horn_band", horn_mid, 0.042, 0.014, "leather_dark", "pelvis", rot=(0.35, 0.9, 0.3), mseg=14, nseg=5)
    c.torus("horn_strap", (0.17 * shw * b, -0.10, hz + 0.065), 0.035, 0.010, "leather", "pelvis", rot=(math.pi / 2, 0, 0), mseg=12, nseg=5)
    # knife sheath on the back of the belt
    c.cone_between("knife_sheath", (-0.08 * shw * b, 0.125 * b, hz + 0.07), (-0.02 * shw * b, 0.17 * b, hz - 0.25), 0.038, 0.02, "leather_dark", "pelvis", verts=8 if style["smooth"] else 6)
    c.box("knife_guard", (-0.08 * shw * b, 0.125 * b, hz + 0.10), (0.085, 0.036, 0.03), "gold", "pelvis", rot=(0.15, -0.2, 0))
    c.cyl("knife_grip", (-0.085 * shw * b, 0.12 * b, hz + 0.165), 0.027, 0.11, "leather", "pelvis", rot=(0.15, -0.2, 0), verts=10 if style["smooth"] else 6)
    c.sphere("knife_pommel", (-0.093 * shw * b, 0.118 * b, hz + 0.23), (0.036, 0.036, 0.036), acc, "pelvis")

    # Tunic skirt with split front, layered hem and trim.
    c.slab("tunic_front_L", (0.085 * shw * b, -0.125 * b, hz + 0.12), (0.13 * shw * b, -0.16 * b, hz - 0.25), (0.15, 0.04), (0.18, 0.045), "ranger", "pelvis")
    c.slab("tunic_front_R", (-0.085 * shw * b, -0.125 * b, hz + 0.12), (-0.13 * shw * b, -0.16 * b, hz - 0.25), (0.15, 0.04), (0.18, 0.045), "ranger", "pelvis")
    c.slab("tunic_back", (0, 0.125 * b, hz + 0.12), (0, 0.165 * b, hz - 0.29), (0.30 * b, 0.04), (0.40 * b, 0.045), "ranger_dark", "pelvis")
    for sx in (1.0, -1.0):
        c.slab(f"tunic_trim_{sx}", (sx * 0.155 * shw * b, -0.14 * b, hz + 0.07), (sx * 0.225 * shw * b, -0.18 * b, hz - 0.25), (0.028, 0.03), (0.036, 0.03), acc, "pelvis")
    c.torus("tunic_hem_stitch", (0, -0.02, hz - 0.245), 0.205 * b, 0.018, acc, "pelvis", rot=(math.pi / 2, 0, 0), scale=(1.0, 0.5, 1.0), mseg=20, nseg=5)

    # Cloak: layered back, folds, edge trim, clasp.
    c.slab("cloak", (0, 0.16 * b, sz + 0.05), (0, 0.27 * b, hz - 0.63), (0.56 * b, 0.055), (0.88 * b, 0.07), "ranger", "chest")
    c.slab("cloak_inner", (0, 0.14 * b, sz + 0.02), (0, 0.245 * b, hz - 0.61), (0.42 * b, 0.04), (0.70 * b, 0.05), "ranger_dark", "chest")
    for i, ox in enumerate((-0.30, -0.16, 0.0, 0.16, 0.30)):
        c.slab(f"cloak_fold_{i}", (ox * 0.72 * b, 0.18 * b, sz + 0.01), (ox * 1.25 * b, 0.285 * b, hz - 0.62), (0.055 * b, 0.026), (0.078 * b, 0.028), "ranger" if i % 2 == 0 else "ranger_dark", "chest")
    for sx in (1.0, -1.0):
        c.slab(f"cloak_edge_{sx}", (sx * 0.245 * b, 0.145 * b, sz + 0.02), (sx * 0.41 * b, 0.235 * b, hz - 0.62), (0.06, 0.032), (0.078, 0.032), acc, "chest")
    c.slab("cloak_hem", (0, 0.30 * b, hz - 0.60), (0, 0.308 * b, hz - 0.64), (0.78 * b, 0.025), (0.86 * b, 0.025), "ranger_dark", "chest")
    # ragged lower edge: small hanging strips
    for i, ox in enumerate((-0.32, -0.20, -0.08, 0.07, 0.19, 0.31)):
        c.slab(f"cloak_tatter_{i}", (ox * b, 0.30 * b, hz - 0.61), (ox * 1.08 * b + 0.02, 0.31 * b, hz - (0.72 if i % 2 == 0 else 0.68)), (0.085, 0.03), (0.03, 0.02), "ranger_dark" if i % 2 == 0 else "ranger", "chest")
    c.sphere("cloak_clasp", (0, -0.148 * b, sz + 0.015), (0.06, 0.035, 0.06), "gold", "chest")
    c.sphere("cloak_clasp_gem", (0, -0.18 * b, sz + 0.015), (0.03, 0.026, 0.03), acc, "chest")

    # Visible neck wrapped in a scarf/cowl.
    add_neck(c, r, skin_mat="troll_skin", base_mat="ranger", collar_mat="ranger_dark", scale=1.0, wrap_rings=2)
    c.torus("scarf_outer", (0, -0.02, sz + 0.085), 0.105 * b, 0.036, acc, "neck", rot=(0.16, 0.0, 0.05), scale=(1.0, 0.86, 1.0), mseg=22, nseg=7)
    c.torus("scarf_outer2", (0, -0.03, sz + 0.125), 0.092 * b, 0.026, "ranger_dark", "neck", rot=(0.2, 0.0, -0.08), scale=(1.0, 0.88, 1.0), mseg=20, nseg=6)
    c.slab("scarf_tail_a", (0.085 * b, -0.095 * b, sz + 0.105), (0.145 * b, -0.13 * b, sz - 0.26), (0.095, 0.035), (0.07, 0.03), acc, "chest")
    c.slab("scarf_tail_b", (0.115 * b, -0.075 * b, sz + 0.095), (0.185 * b, -0.10 * b, sz - 0.19), (0.075, 0.03), (0.055, 0.028), "ranger_dark", "chest")

    # Arms: rolled sleeves, elbow patches, strapped bracers, gloved hands.
    human_arms(c, r, "ranger", "leather", "leather_dark", shoulder_mat="leather", shoulder_scale=1.02,
               joint_mat="leather_dark", cuff_mat=acc, glove_mat="leather_dark", finger_mat="leather_dark",
               trim_mat=acc, bracer_mat="leather", upper_trim_mat="ranger_dark", hand_scale=1.0)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # rolled sleeve band above the elbow and elbow patch
        c.ring_between(f"rolled_sleeve_{side}", sh, elb, 0.80, 0.092 * b, 0.030 * b, "ranger_dark", f"upper_arm.{side}", mseg=20, nseg=7)
        c.ring_between(f"rolled_sleeve_hi_{side}", sh, elb, 0.90, 0.083 * b, 0.018 * b, "ranger", f"upper_arm.{side}", mseg=18, nseg=6)
        c.sphere(f"elbow_patch_{side}", elb + Vector((sx * 0.02, 0.002, 0.0)), (0.074 * b, 0.071 * b, 0.080 * b), "leather", f"forearm.{side}")
        # bracer lacing: three accent straps + side buckle
        for i, t in enumerate((0.44, 0.58, 0.72)):
            c.ring_between(f"bracer_lace_{side}_{i}", elb, hand, t, (0.082 - i * 0.002) * b, 0.012 * b, acc if i == 1 else "leather_dark", f"forearm.{side}", mseg=18, nseg=6)
        c.sphere(f"bracer_buckle_{side}", (vlerp(elb, hand, 0.58).x + sx * 0.070 * b, vlerp(elb, hand, 0.58).y - 0.035 * b, vlerp(elb, hand, 0.58).z), (0.028, 0.02, 0.03), "gold", f"forearm.{side}")
        # leaf-shaped shoulder badge
        c.slab(f"leaf_badge_{side}", (sh.x + sx * 0.055, sh.y - 0.132 * b, sh.z + 0.045), (sh.x + sx * 0.095, sh.y - 0.125 * b, sh.z - 0.015), (0.04, 0.03), (0.012, 0.02), acc, f"upper_arm.{side}")

    # Layered fur/feather mantle over the shoulders.
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        c.sphere(f"mantle_base_{side}", sh + Vector((sx * 0.03, 0.02, 0.035)), (0.155 * b, 0.145 * b, 0.10 * b), "ranger_dark", f"clavicle.{side}")
        fur_specs = [(-0.065, 0.08, 0.105, 0.088, 0.082, 0.062, acc), (0.015, 0.055, 0.145, 0.094, 0.088, 0.068, "bone"), (0.095, 0.015, 0.115, 0.086, 0.080, 0.060, acc), (0.135, 0.065, 0.060, 0.075, 0.07, 0.055, "ranger_dark"), (-0.085, 0.025, 0.06, 0.078, 0.072, 0.052, "bone")]
        for j, (fx, fy, fz, sxx, syy, szz, fm) in enumerate(fur_specs):
            c.sphere(f"fur_{side}_{j}", (sh.x + sx * fx * b, sh.y + fy * b, sh.z + fz), (sxx * b, syy * b, szz * b), fm, f"clavicle.{side}" if j < 3 else f"upper_arm.{side}")
        c.cone(f"fur_tuft_{side}", (sh.x + sx * 0.16 * b, sh.y + 0.01, sh.z + 0.12), 0.06 * b, 0.008, 0.21 * b, "bone", f"upper_arm.{side}", rot=(0, sx * 0.55, 0), verts=6)
        c.cone(f"fur_tuft2_{side}", (sh.x + sx * 0.105 * b, sh.y + 0.02, sh.z + 0.145), 0.045 * b, 0.006, 0.17 * b, acc, f"clavicle.{side}", rot=(0, sx * 0.35, 0), verts=6)

    # Head: expressive face inside the hood, scarf over mouth, war paint.
    human_head(c, r, skin_mat="troll_skin", eye_mat="eye", eye_size=0.024, add_mouth=False, add_ears=False, hair_mat="leather_dark")
    # hood enveloping the cranium
    c.sphere("hood_back", (0, hc.y + 0.062 * hs, hc.z + 0.035 * hs), (0.195 * hs, 0.205 * hs, 0.238 * hs), "ranger", "head")
    c.sphere("hood_side_L", (0.145 * hs, hc.y + 0.01 * hs, hc.z - 0.015 * hs), (0.072 * hs, 0.16 * hs, 0.19 * hs), "ranger", "head")
    c.sphere("hood_side_R", (-0.145 * hs, hc.y + 0.01 * hs, hc.z - 0.015 * hs), (0.072 * hs, 0.16 * hs, 0.19 * hs), "ranger", "head")
    c.cone("hood_peak", (0, hc.y + 0.205 * hs, hc.z + 0.205 * hs), 0.13 * hs, 0.012, 0.31 * hs, "ranger", "head", rot=(math.radians(-52), 0, 0), verts=14 if style["smooth"] else 6)
    c.cone("hood_peak_fold", (0, hc.y + 0.16 * hs, hc.z + 0.17 * hs), 0.09 * hs, 0.018, 0.21 * hs, "ranger_dark", "head", rot=(math.radians(-58), 0.25, 0), verts=10 if style["smooth"] else 5)
    c.torus("hood_rim", (0, hc.y - 0.082 * hs, hc.z + 0.005 * hs), 0.150 * hs, 0.037 * hs, "ranger_dark", "head", rot=(math.pi / 2, 0, 0), scale=(1.0, 1.09, 1.0), mseg=24 if style["smooth"] else 8, nseg=6)
    c.torus("hood_rim_trim", (0, hc.y - 0.100 * hs, hc.z + 0.005 * hs), 0.135 * hs, 0.015 * hs, acc, "head", rot=(math.pi / 2, 0, 0), scale=(1.0, 1.10, 1.0), mseg=22 if style["smooth"] else 8, nseg=5)
    # lower-face scarf with knot and cheek folds
    c.sphere("face_scarf", (0, hc.y - 0.098 * hs, hc.z - 0.090 * hs), (0.118 * hs, 0.102 * hs, 0.078 * hs), "ranger_dark", "head")
    c.box("face_scarf_fold", (0, hc.y - 0.170 * hs, hc.z - 0.075 * hs), (0.135 * hs, 0.03, 0.018), acc, "head", rot=(0, 0.04, 0))
    c.sphere("face_scarf_knot", (0.112 * hs, hc.y - 0.075 * hs, hc.z - 0.085 * hs), (0.05, 0.05, 0.045), acc, "head")
    # war paint stripes on cheeks and brow
    for sx in (1.0, -1.0):
        c.box(f"war_paint_cheek_{sx}", (sx * 0.084 * hs, hc.y - 0.126 * hs, hc.z - 0.022 * hs), (0.018 * hs, 0.016, 0.065 * hs), acc, "head", rot=(0, sx * 0.32, 0))
        c.box(f"war_paint_brow_{sx}", (sx * 0.060 * hs, hc.y - 0.146 * hs, hc.z + 0.075 * hs), (0.042 * hs, 0.015, 0.012), acc, "head", rot=(0, 0, -sx * 0.22))
    # hair tuft peeking from the hood and a hood feather with a bead
    c.sphere("hood_hair_tuft", (0.055 * hs, hc.y - 0.112 * hs, hc.z + 0.115 * hs), (0.055 * hs, 0.045 * hs, 0.055 * hs), "leather_dark", "head")
    c.slab("hood_feather", (0.175 * hs, hc.y + 0.02 * hs, hc.z + 0.19 * hs), (0.245 * hs, hc.y + 0.06 * hs, hc.z + 0.32 * hs), (0.025, 0.02), (0.065, 0.03), acc, "head")
    c.slab("hood_feather_b", (0.188 * hs, hc.y + 0.025 * hs, hc.z + 0.17 * hs), (0.28 * hs, hc.y + 0.075 * hs, hc.z + 0.27 * hs), (0.02, 0.02), (0.05, 0.026), "bone", "head")
    c.sphere("hood_feather_bead", (0.19 * hs, hc.y + 0.015 * hs, hc.z + 0.165 * hs), (0.025, 0.025, 0.025), "gold", "head")
    c.sphere("hood_brooch", (0.13 * hs, hc.y - 0.105 * hs, hc.z + 0.11 * hs), (0.042, 0.03, 0.05), "gold", "head")
    c.sphere("hood_brooch_gem", (0.13 * hs, hc.y - 0.135 * hs, hc.z + 0.11 * hs), (0.021, 0.02, 0.026), acc, "head")

    # Recurve bow in the left hand with wrapped grip, string, rest and charms.
    handL = r["hand_L"]
    bx = handL.x + 0.115
    by = handL.y - 0.13
    pts = []
    n = 9
    for i in range(n):
        t = i / (n - 1)
        z = 0.24 + t * 1.58
        curve = math.sin(t * math.pi) * 0.175
        recurve = -0.095 * (max(0.0, t - 0.78) / 0.22) ** 1.7 - 0.095 * (max(0.0, 0.22 - t) / 0.22) ** 1.7
        x = bx + 0.02 + curve + recurve
        y = by - 0.035 * math.sin(t * math.pi) - 0.02
        pts.append(Vector((x, y, z)))
    for i in range(n - 1):
        tmid = (i + 0.5) / (n - 1)
        rr = 0.034 - 0.012 * abs(tmid - 0.5) * 2
        c.cone_between(f"bow_limb_{i}", pts[i], pts[i + 1], rr, rr * 0.93, "wood", "weapon.L", verts=10 if style["smooth"] else 6)
    # riser / grip with leather wrapping and accent bands
    c.sphere("bow_grip", (pts[4].x, pts[4].y, pts[4].z), (0.048, 0.045, 0.155), "leather_dark", "weapon.L")
    for i, oz in enumerate((-0.10, -0.05, 0.0, 0.05, 0.10)):
        c.torus(f"bow_grip_wrap_{i}", (pts[4].x, pts[4].y, pts[4].z + oz), 0.05, 0.010, acc if i in (1, 3) else "leather", "weapon.L", mseg=14, nseg=5)
    c.box("bow_rest", (pts[5].x - 0.035, pts[5].y - 0.02, pts[5].z - 0.085), (0.075, 0.03, 0.026), "gold", "weapon.L", rot=(0, -0.18, 0))
    for i, idx in enumerate((0, n - 1)):
        c.sphere(f"bow_nock_{i}", pts[idx], (0.035, 0.033, 0.045), acc, "weapon.L")
        c.ring_between(f"bow_tip_wrap_{i}", pts[idx], pts[4], 0.06 if idx == 0 else 0.94, 0.037, 0.012, "leather_dark", "weapon.L", mseg=14, nseg=5)
    c.cone_between("bow_string", (pts[0].x - 0.015, pts[0].y - 0.004, pts[0].z), (pts[-1].x - 0.015, pts[-1].y - 0.004, pts[-1].z), 0.007, 0.007, "bone", "weapon.L", verts=5)
    # tassel and fang charm hanging from the upper limb
    c.cone_between("bow_charm_cord", (pts[6].x - 0.015, pts[6].y - 0.03, pts[6].z + 0.02), (pts[6].x - 0.03, pts[6].y - 0.05, pts[6].z - 0.16), 0.009, 0.008, acc, "weapon.L", verts=5)
    c.cone("bow_charm_fang", (pts[6].x - 0.03, pts[6].y - 0.052, pts[6].z - 0.215), 0.024, 0.005, 0.11, "bone", "weapon.L", rot=(math.radians(185), 0, 0), verts=6)

    # Quiver on the back with four fletched arrows, rim bands and strap.
    qx, qy, qz = 0.185, 0.205, hz + 0.36
    qrot = (math.radians(14), math.radians(24), 0.0)
    c.cyl("quiver", (qx, qy, qz), 0.095, 0.58, "leather", "chest", rot=qrot, verts=16 if style["smooth"] else 6)
    c.cyl("quiver_inner", (qx + 0.03, qy + 0.012, qz + 0.025), 0.075, 0.57, "leather_dark", "chest", rot=qrot, verts=14 if style["smooth"] else 6)
    c.torus("quiver_top", (qx + 0.118, qy + 0.04, qz + 0.275), 0.098, 0.022, acc, "chest", rot=qrot, mseg=18 if style["smooth"] else 8, nseg=6)
    c.torus("quiver_bottom", (qx - 0.105, qy - 0.035, qz - 0.26), 0.093, 0.024, "leather_dark", "chest", rot=qrot, mseg=18 if style["smooth"] else 8, nseg=6)
    c.torus("quiver_mid", (qx + 0.005, qy + 0.005, qz + 0.02), 0.094, 0.016, "gold", "chest", rot=qrot, mseg=16 if style["smooth"] else 8, nseg=5)
    c.cone_between("quiver_strap_top", (qx + 0.06, qy - 0.02, qz + 0.21), (-0.17, 0.13, sz - 0.02), 0.026, 0.024, "leather_dark", "chest", verts=8 if style["smooth"] else 5)
    c.cone_between("quiver_strap_bot", (qx - 0.05, qy - 0.01, qz - 0.19), (-0.18, 0.14, hz + 0.25), 0.022, 0.020, "leather_dark", "chest", verts=8 if style["smooth"] else 5)
    for i in range(4):
        ox = (i - 1.5) * 0.042
        base = Vector((qx + 0.135 + ox, qy + 0.045, qz + 0.275))
        tip = base + Vector((0.075, 0.03, 0.24))
        c.cone_between(f"arrow_{i}", base, tip, 0.011, 0.011, "wood_dark", "chest", verts=5)
        c.sphere(f"arrow_nock_{i}", tip + Vector((0.004, 0.002, 0.015)), (0.022, 0.020, 0.028), "leather_dark", "chest")
        c.slab(f"fletch_a_{i}", tip + Vector((0.0, 0.0, 0.045)), tip - Vector((0.02, 0.005, 0.085)), (0.062, 0.032), (0.028, 0.022), "bone" if i % 2 == 0 else acc, "chest", )
        c.slab(f"fletch_b_{i}", tip + Vector((0.015, 0.015, 0.02)), tip - Vector((0.03, 0.01, 0.10)), (0.048, 0.026), (0.020, 0.018), acc if i % 2 == 0 else "ranger_dark", "chest")

    c.join_and_bind((0, 0, 0), 1.0)
    return c
# ----------------------------------------------------------------------------
# MAGE
# ----------------------------------------------------------------------------

def build_mage(style, mats):
    r = human_rig(style)
    c = Character("mage", style, mats)
    c.set_armature(make_armature("mage", r["bones"]))
    b = style["bulk"]
    shw = r["shw"]
    hz = r["hip_z"]
    hs = r["hs"]
    hc = r["head_c"]
    sz = r["shoulder_z"]
    acc = "mage_accent"
    vseg = 18 if style["smooth"] else 8

    # Long layered robe: inner skirt, split over-robe panels, folds, embroidered hem.
    c.cone("robe_inner", (0, 0.005, 0.47), 0.245 * b, 0.405 * b, 0.86, "mage_dark", "pelvis", verts=26 if style["smooth"] else 8)
    c.torus("robe_inner_hem", (0, 0.005, 0.055), 0.405 * b, 0.024, acc, "pelvis", mseg=30 if style["smooth"] else 10, nseg=6)
    c.torus("robe_hem", (0, 0.0, 0.085), 0.425 * b, 0.034, "mage", "pelvis", mseg=30 if style["smooth"] else 10, nseg=7)
    c.torus("robe_hem_trim", (0, 0.002, 0.125), 0.396 * b, 0.020, acc, "pelvis", mseg=30 if style["smooth"] else 10, nseg=6)
    c.torus("robe_mid_trim", (0, 0.0, 0.47), 0.305 * b, 0.022, "gold", "pelvis", mseg=28 if style["smooth"] else 10, nseg=6)
    # over-robe front panels (open down the middle with rune borders)
    for sx in (1.0, -1.0):
        c.slab(f"over_robe_{sx}", (sx * 0.135 * shw * b, -0.125 * b, hz + 0.10), (sx * 0.235 * b, -0.185 * b, 0.115), (0.19 * b, 0.04), (0.27 * b, 0.045), "mage", "pelvis")
        c.slab(f"over_robe_trim_{sx}", (sx * 0.045 * b, -0.155 * b, hz + 0.08), (sx * 0.095 * b, -0.215 * b, 0.115), (0.036, 0.03), (0.048, 0.03), acc, "pelvis")
        c.slab(f"over_robe_fold_{sx}", (sx * 0.20 * b, -0.12 * b, hz + 0.07), (sx * 0.34 * b, -0.14 * b, 0.16), (0.055, 0.03), (0.075, 0.03), "mage_dark", "pelvis")
        for i, oz in enumerate((0.34, 0.25, 0.17)):
            c.box(f"robe_sigil_{sx}_{i}", (sx * (0.115 + i * 0.022) * b, -0.186 * b - i * 0.01, oz), (0.06, 0.022, 0.022), acc, "pelvis", rot=(0.0, 0.78 * i if sx > 0 else -0.78 * i, 0.0))
    # back robe train + folds
    c.slab("robe_train", (0, 0.14 * b, hz + 0.10), (0, 0.29 * b, 0.09), (0.28 * b, 0.045), (0.51 * b, 0.05), "mage_dark", "pelvis")
    for i, ox in enumerate((-0.16, -0.05, 0.06, 0.17)):
        c.slab(f"train_fold_{i}", (ox * shw * b, 0.16 * b, hz + 0.04), (ox * 1.75 * b, 0.30 * b, 0.11), (0.05, 0.025), (0.072, 0.026), "mage" if i % 2 == 0 else "mage_dark", "pelvis")
    c.slab("train_trim", (0, 0.30 * b, 0.09), (0, 0.307 * b, 0.055), (0.45 * b, 0.025), (0.51 * b, 0.025), acc, "pelvis")

    # Torso: layered vestment, embroidered front panel, rune belt and cincture.
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.20 * shw * b, 0.13 * b, 0.14), "mage_dark", "pelvis")
    c.sphere("waist", (0, 0, hz + 0.16), (0.17 * shw * b, 0.118 * b, 0.18), "mage", "spine")
    c.sphere("chest", (0, -0.005, hz + 0.36), (0.235 * shw * b, 0.148 * b, 0.22), "mage", "chest")
    c.sphere("chest_overvest", (0, -0.055 * b, hz + 0.36), (0.185 * shw * b, 0.115 * b, 0.205), "mage_dark", "chest")
    for sx in (1.0, -1.0):
        c.slab(f"chest_lapel_{sx}", (sx * 0.095 * shw * b, -0.11 * b, hz + 0.47), (sx * 0.045 * shw * b, -0.155 * b, hz + 0.21), (0.075, 0.035), (0.055, 0.03), "mage", "chest")
        c.slab(f"chest_lapel_trim_{sx}", (sx * 0.138 * shw * b, -0.115 * b, hz + 0.46), (sx * 0.085 * shw * b, -0.162 * b, hz + 0.21), (0.02, 0.028), (0.016, 0.026), acc, "chest")
        c.sphere(f"chest_clasp_{sx}", (sx * 0.085 * shw * b, -0.168 * b, hz + 0.455), (0.042, 0.028, 0.042), "gold", "chest")
        c.sphere(f"chest_clasp_gem_{sx}", (sx * 0.085 * shw * b, -0.195 * b, hz + 0.455), (0.02, 0.018, 0.02), "glow_violet", "chest")
    c.slab("front_stole", (0, -0.155 * b, hz + 0.30), (0, -0.205 * b, hz - 0.12), (0.095, 0.035), (0.115, 0.035), "mage_dark", "spine")
    c.slab("front_stole_trim", (0, -0.175 * b, hz + 0.29), (0, -0.225 * b, hz - 0.12), (0.036, 0.028), (0.042, 0.028), acc, "spine")
    for i, oz in enumerate((0.42, 0.32, 0.22, 0.00, -0.09)):
        c.sphere(f"stole_rune_{i}", (0, -0.188 * b - (0.02 if oz < 0.2 else 0.0), hz + oz), (0.035, 0.02, 0.045), "glow_cyan" if i % 2 == 0 else "glow_violet", "spine" if oz < 0.2 else "chest")
    c.torus("front_stole_emblem", (0, -0.195 * b, hz + 0.355), 0.062, 0.016, "gold", "chest", rot=(math.pi / 2, 0, 0), mseg=22 if style["smooth"] else 8, nseg=6)
    c.sphere("front_stole_gem", (0, -0.222 * b, hz + 0.355), (0.038, 0.024, 0.052), "glow_violet", "chest")
    # braided cincture with knot, tassels and charms
    c.torus("cincture", (0, 0, hz + 0.14), 0.191 * shw * b, 0.032, "gold", "pelvis", scale=(1.0, 0.78, 1.0), mseg=24 if style["smooth"] else 10, nseg=7)
    c.torus("cincture_rope", (0, 0, hz + 0.14), 0.191 * shw * b, 0.016, "leather_dark", "pelvis", scale=(1.0, 0.78, 1.0), mseg=24 if style["smooth"] else 10, nseg=5, rot=(0.0, 0.0, 0.04))
    c.sphere("cincture_knot", (0.055, -0.152 * b, hz + 0.125), (0.056, 0.043, 0.06), "gold", "pelvis")
    c.sphere("cincture_knot_gem", (0.055, -0.18 * b, hz + 0.125), (0.03, 0.024, 0.033), "glow_violet", "pelvis")
    c.slab("cincture_tail_a", (0.055, -0.145 * b, hz + 0.09), (0.095, -0.185 * b, hz - 0.31), (0.052, 0.03), (0.068, 0.03), acc, "pelvis")
    c.slab("cincture_tail_b", (0.02, -0.15 * b, hz + 0.095), (-0.03, -0.195 * b, hz - 0.27), (0.045, 0.03), (0.058, 0.03), "mage_dark", "pelvis")
    for i, (ox, oz) in enumerate(((0.095, -0.31), (-0.03, -0.27))):
        c.cone(f"cincture_tassel_{i}", (ox, -0.185 * b, hz + oz - 0.04), 0.03, 0.014, 0.095, "gold", "pelvis", verts=8 if style["smooth"] else 5)
    # scroll cases, vial and key ring on the belt
    c.cyl("scroll_case_a", (-0.185 * shw * b, 0.01, hz - 0.02), 0.04, 0.30, "leather", "pelvis", rot=(0.15, 0.22, 0.3), verts=12 if style["smooth"] else 6)
    c.torus("scroll_case_band_a", (-0.195 * shw * b, 0.02, hz + 0.04), 0.04, 0.011, acc, "pelvis", rot=(0.15, 0.22, 0.3), mseg=14, nseg=5)
    c.torus("scroll_case_band_b", (-0.20 * shw * b, 0.03, hz - 0.10), 0.04, 0.011, acc, "pelvis", rot=(0.15, 0.22, 0.3), mseg=14, nseg=5)
    c.cyl("scroll_case_b", (-0.135 * shw * b, 0.08 * b, hz - 0.03), 0.034, 0.25, "leather_dark", "pelvis", rot=(-0.1, 0.38, 0.5), verts=12 if style["smooth"] else 6)
    c.torus("scroll_case_b_open", (-0.12 * shw * b, 0.085 * b, hz + 0.10), 0.034, 0.012, "gold", "pelvis", rot=(-0.1, 0.38, 0.5), mseg=14, nseg=5)
    c.sphere("vial_body", (-0.21 * shw * b, -0.055, hz + 0.03), (0.038, 0.036, 0.06), "glow_cyan", "pelvis")
    c.cyl("vial_neck", (-0.21 * shw * b, -0.055, hz + 0.105), 0.018, 0.055, "bone", "pelvis", verts=8 if style["smooth"] else 5)
    c.sphere("vial_cork", (-0.21 * shw * b, -0.055, hz + 0.14), (0.022, 0.022, 0.022), "leather_dark", "pelvis")
    c.torus("key_ring", (0.185 * shw * b, 0.045, hz + 0.06), 0.045, 0.011, "gold", "pelvis", rot=(math.pi / 2, 0, 0.3), mseg=14, nseg=5)
    for i, ox in enumerate((0.0, 0.03, -0.028)):
        c.cone_between(f"key_{i}", (0.185 * shw * b + ox, 0.05, hz + 0.045), (0.19 * shw * b + ox * 1.4, 0.06, hz - 0.11 - abs(ox)), 0.010, 0.008, "gold", "pelvis", verts=5)
        c.box(f"key_bit_{i}", (0.19 * shw * b + ox * 1.4 + 0.02, 0.06, hz - 0.095 - abs(ox)), (0.028, 0.018, 0.025), "gold", "pelvis")
    c.sphere("scroll_charm", (0.195 * shw * b, -0.03, hz - 0.11), (0.03, 0.026, 0.05), "glow_violet", "pelvis")

    # Visible neck column and layered cowl/gorget under the hood.
    add_neck(c, r, skin_mat="leather_dark", base_mat="mage_dark", gorget_mat=None, scale=1.0)
    c.torus("cowl_ring_a", (0, -0.01, sz + 0.035), 0.125 * b, 0.042, "mage", "chest", scale=(1.0, 0.84, 1.0), mseg=24 if style["smooth"] else 8, nseg=7)
    c.torus("cowl_ring_b", (0, -0.02, sz + 0.085), 0.112 * b, 0.030, "mage_dark", "neck", scale=(1.0, 0.86, 1.0), mseg=22 if style["smooth"] else 8, nseg=6)
    c.torus("cowl_trim", (0, -0.02, sz + 0.115), 0.102 * b, 0.015, acc, "neck", scale=(1.0, 0.86, 1.0), mseg=22 if style["smooth"] else 8, nseg=5)

    # Shoulder mantle: layered capelet, trims, rune orbs and hanging charms.
    c.cone("mantle", (0, 0.01, sz - 0.005), 0.42 * b, 0.22 * b, 0.20, "mage_dark", "chest", verts=28 if style["smooth"] else 8)
    c.cone("mantle_top", (0, 0.005, sz + 0.055), 0.31 * b, 0.20 * b, 0.12, "mage", "chest", verts=24 if style["smooth"] else 8)
    c.torus("mantle_trim", (0, 0.01, sz - 0.105), 0.414 * b, 0.025, acc, "chest", mseg=30 if style["smooth"] else 10, nseg=6)
    c.torus("mantle_trim_top", (0, 0.005, sz + 0.005), 0.322 * b, 0.016, "gold", "chest", mseg=26 if style["smooth"] else 8, nseg=6)
    for i, (ox, oz, mat, rr) in enumerate(((0.27, -0.06, "glow_violet", 0.038), (-0.27, -0.06, "glow_cyan", 0.038), (0.13, -0.135, "gold", 0.026), (-0.13, -0.135, "gold", 0.026))):
        c.sphere(f"mantle_orb_{i}", (ox * b, -0.105 * b, sz + oz), (rr, rr, rr), mat, "chest")
    for sx in (1.0, -1.0):
        c.torus(f"mantle_clasp_{sx}", (sx * 0.10 * b, -0.155 * b, sz - 0.02), 0.045, 0.015, "gold", "chest", rot=(math.pi / 2, 0, 0), mseg=16, nseg=6)
        c.sphere(f"mantle_clasp_gem_{sx}", (sx * 0.10 * b, -0.175 * b, sz - 0.02), (0.026, 0.02, 0.03), "glow_violet" if sx > 0 else "glow_cyan", "chest")
        c.slab(f"mantle_tassel_{sx}", (sx * 0.22 * b, -0.08 * b, sz - 0.12), (sx * 0.25 * b, -0.09 * b, sz - 0.30), (0.035, 0.028), (0.028, 0.026), acc, "chest")
        c.cone(f"mantle_tassel_end_{sx}", (sx * 0.25 * b, -0.09 * b, sz - 0.33), 0.028, 0.008, 0.075, "gold", "chest", verts=8 if style["smooth"] else 5)

    # Arms: under-sleeves, folded elbows, bell cuffs with lining, thin fingers.
    human_arms(c, r, "mage", "mage", "bone", shoulder_mat="mage_dark", shoulder_scale=0.98,
               joint_mat="mage_dark", cuff_mat=None, glove_mat="bone", finger_mat="bone",
               trim_mat=acc, bracer=False, upper_trim_mat="mage_dark", hand_scale=0.95)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # bloused upper sleeve at the elbow
        c.sphere(f"sleeve_blouse_{side}", vlerp(sh, elb, 0.72) + Vector((sx * 0.01, 0.01, 0.0)), (0.091 * b, 0.088 * b, 0.105 * b), "mage", f"upper_arm.{side}")
        for i, t in enumerate((0.78, 0.90, 0.98)):
            c.ring_between(f"sleeve_fold_{side}_{i}", sh, elb, t, (0.090 - i * 0.003) * b, 0.017 * b, "mage_dark" if i == 1 else acc, f"upper_arm.{side}", mseg=18, nseg=6)
        # bell cuff shell from lower forearm to slightly past the wrist
        top = vlerp(elb, hand, 0.32)
        bot = vlerp(elb, hand, 1.05) + Vector((0, 0, -0.03))
        c.cone_between(f"bell_sleeve_{side}", top, bot, 0.086 * b, 0.175 * b, "mage", f"forearm.{side}", verts=18 if style["smooth"] else 8)
        c.cone_between(f"bell_lining_{side}", vlerp(top, bot, 0.82), bot + Vector((-sx * 0.01, -0.005, 0.012)), 0.142 * b, 0.178 * b, "mage_dark", f"forearm.{side}", verts=18 if style["smooth"] else 8)
        c.ring_between(f"bell_trim_{side}", top, bot, 0.96, 0.178 * b, 0.024 * b, acc, f"forearm.{side}", mseg=22 if style["smooth"] else 8, nseg=6)
        c.ring_between(f"bell_band_{side}", top, bot, 0.50, 0.125 * b, 0.018 * b, "gold", f"forearm.{side}", mseg=20 if style["smooth"] else 8, nseg=5)
        # rune embroidery on the sleeve front
        c.box(f"bell_rune_{side}", (vlerp(top, bot, 0.55).x + sx * 0.06 * b, vlerp(top, bot, 0.55).y - 0.11 * b, vlerp(top, bot, 0.55).z), (0.028, 0.022, 0.095), acc, f"forearm.{side}", rot=(0.0, 0.2 * sx, 0.35 * sx))
        c.sphere(f"bell_rune_gem_{side}", (vlerp(top, bot, 0.55).x + sx * 0.085 * b, vlerp(top, bot, 0.55).y - 0.105 * b, vlerp(top, bot, 0.55).z + 0.065), (0.026, 0.022, 0.03), "glow_violet" if sx > 0 else "glow_cyan", f"forearm.{side}")

    # Head: layered hood, void face with glowing eyes, ornate circlet, multi-strand beard.
    c.sphere("hood_back", (0, hc.y + 0.055 * hs, hc.z + 0.035 * hs), (0.205 * hs, 0.22 * hs, 0.25 * hs), "mage", "head")
    c.sphere("hood_side_L", (0.155 * hs, hc.y + 0.015 * hs, hc.z - 0.005 * hs), (0.075 * hs, 0.17 * hs, 0.19 * hs), "mage", "head")
    c.sphere("hood_side_R", (-0.155 * hs, hc.y + 0.015 * hs, hc.z - 0.005 * hs), (0.075 * hs, 0.17 * hs, 0.19 * hs), "mage", "head")
    c.cone("hood_peak", (0, hc.y + 0.125 * hs, hc.z + 0.285 * hs), 0.16 * hs, 0.018, 0.34 * hs, "mage", "head", rot=(math.radians(-22), 0.0, 0.0), verts=18 if style["smooth"] else 8)
    c.cone("hood_peak_fold", (0, hc.y + 0.18 * hs, hc.z + 0.235 * hs), 0.105 * hs, 0.022, 0.25 * hs, "mage_dark", "head", rot=(math.radians(-36), 0.28, 0.1), verts=14 if style["smooth"] else 6)
    c.torus("hood_rim", (0, hc.y - 0.085 * hs, hc.z + 0.005 * hs), 0.150 * hs, 0.036 * hs, acc, "head", rot=(math.pi / 2, 0, 0), scale=(1.0, 1.12, 1.0), mseg=26 if style["smooth"] else 8, nseg=6)
    c.torus("hood_rim_dark", (0, hc.y - 0.072 * hs, hc.z + 0.005 * hs), 0.162 * hs, 0.028 * hs, "mage_dark", "head", rot=(math.pi / 2, 0, 0), scale=(1.0, 1.11, 1.0), mseg=24 if style["smooth"] else 8, nseg=6)
    c.sphere("face_void", (0, hc.y - 0.062 * hs, hc.z - 0.004 * hs), (0.112 * hs, 0.105 * hs, 0.152 * hs), "leather_dark", "head")
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"eye_socket_{side}", (sx * 0.046 * hs, hc.y - 0.150 * hs, hc.z + 0.018 * hs), (0.045, 0.028, 0.042), "mage_dark", "head")
        c.sphere(f"eye_{side}", (sx * 0.046 * hs, hc.y - 0.168 * hs, hc.z + 0.016 * hs), (0.028, 0.018, 0.024), "glow_violet", "head")
        c.sphere(f"eye_core_{side}", (sx * 0.046 * hs, hc.y - 0.181 * hs, hc.z + 0.016 * hs), (0.012, 0.012, 0.013), "bone", "head")
        # spectral eyebrows
        c.sphere(f"spectral_brow_{side}", (sx * 0.052 * hs, hc.y - 0.176 * hs, hc.z + 0.060 * hs), (0.046 * hs, 0.02 * hs, 0.012 * hs), acc, "head", rot=(0, 0, sx * 0.25))
    # circlet: gold band with central gem and three rising points
    c.torus("circlet", (0, hc.y - 0.07 * hs, hc.z + 0.148 * hs), 0.156 * hs, 0.019, "gold", "head", rot=(0.28, 0.0, 0.0), scale=(1.0, 1.08, 1.0), mseg=26 if style["smooth"] else 10, nseg=6)
    c.sphere("circlet_gem", (0, hc.y - 0.205 * hs, hc.z + 0.158 * hs), (0.036, 0.028, 0.048), "glow_violet", "head")
    c.box("circlet_crest", (0, hc.y - 0.17 * hs, hc.z + 0.215 * hs), (0.034, 0.028, 0.09), "gold", "head")
    for sx in (1.0, -1.0):
        c.cone(f"circlet_spike_{sx}", (sx * 0.085 * hs, hc.y - 0.165 * hs, hc.z + 0.215 * hs), 0.024, 0.005, 0.085, "gold", "head", rot=(0, sx * 0.35, 0), verts=6)
    # multi-strand pointed beard with gold rings
    beard_root_z = hc.z - 0.095 * hs
    for i, (ox, ln, wd, ang) in enumerate(((0.0, 0.42, 0.09, 0.0), (0.055, 0.32, 0.06, 0.18), (-0.055, 0.32, 0.06, -0.18), (0.028, 0.36, 0.065, 0.09), (-0.028, 0.36, 0.065, -0.09))):
        c.cone(f"beard_strand_{i}", (ox * hs, hc.y - 0.155 * hs - (0.02 if abs(ox) < 0.03 else 0.0), beard_root_z - ln * hs * 0.5), wd * hs, 0.010, ln * hs, "bone" if i != 2 else "priest_dark", "head", rot=(math.radians(174), 0, ang), verts=10 if style["smooth"] else 6)
    c.torus("beard_ring_a", (0.0, hc.y - 0.175 * hs, beard_root_z - 0.20 * hs), 0.05, 0.014, "gold", "head", rot=(math.pi / 2, 0, 0), scale=(0.95, 0.55, 1.0), mseg=16, nseg=6)
    c.torus("beard_ring_b", (0.0, hc.y - 0.18 * hs, beard_root_z - 0.31 * hs), 0.036, 0.011, "gold", "head", rot=(math.pi / 2, 0, 0), scale=(0.9, 0.5, 1.0), mseg=14, nseg=5)
    for sx in (1.0, -1.0):
        c.cone(f"moustache_{sx}", (sx * 0.02 * hs, hc.y - 0.172 * hs, hc.z - 0.072 * hs), 0.025 * hs, 0.007, 0.15 * hs, "bone", "head", rot=(math.radians(160), sx * 0.95, sx * 0.2), verts=7 if style["smooth"] else 5)

    # Staff in the right hand: twisted shaft, ribbed grip, clawed crystal head, halo and charms.
    handR = r["hand_R"]
    stx = handR.x - 0.045
    sty = handR.y - 0.05
    c.cyl("staff_shaft", (stx, sty, 1.05), 0.044, 2.10, "wood_dark", "weapon.R", verts=12 if style["smooth"] else 6)
    # spiral vine/wrapping segments along the shaft
    for i in range(7):
        z = 0.22 + i * 0.295
        c.torus(f"staff_vine_{i}", (stx + 0.012 * math.sin(i * 1.7), sty, z), 0.047, 0.013, "wood" if i % 2 == 0 else "gold", "weapon.R", rot=(0.14 * math.sin(i), 0.16 * math.cos(i), 0), mseg=14, nseg=5)
    for i, gz in enumerate((0.72, 0.78, 0.84, 0.90, 0.96, 1.02)):
        c.torus(f"staff_wrap_{i}", (stx, sty, gz), 0.047, 0.011, "leather_dark" if i % 2 == 0 else "leather", "weapon.R", mseg=16, nseg=5)
    c.cone("staff_ferrule", (stx, sty, 0.035), 0.046, 0.012, 0.09, "gold", "weapon.R", rot=(math.pi, 0, 0), verts=10 if style["smooth"] else 6)
    c.cyl("staff_collar", (stx, sty, 1.98), 0.064, 0.075, "gold", "weapon.R", verts=16 if style["smooth"] else 8)
    c.torus("staff_collar_ring", (stx, sty, 1.94), 0.072, 0.017, acc, "weapon.R", mseg=18 if style["smooth"] else 8, nseg=6)
    # claw prongs cradling the crystal
    for i, a in enumerate((0.2, 1.75, 3.3, 4.85)):
        px = stx + math.cos(a) * 0.115
        py = sty + math.sin(a) * 0.035
        mid = (stx + math.cos(a) * 0.155, sty, 2.16)
        tip = (stx + math.cos(a) * 0.065, sty, 2.37)
        c.cone_between(f"staff_claw_a_{i}", (px, py, 2.01), mid, 0.040, 0.032, "wood", "weapon.R", verts=8 if style["smooth"] else 5)
        c.cone_between(f"staff_claw_b_{i}", mid, tip, 0.032, 0.009, "wood_dark", "weapon.R", verts=8 if style["smooth"] else 5)
        c.sphere(f"staff_claw_gem_{i}", (mid[0], mid[1] - 0.02, mid[2]), (0.018, 0.016, 0.018), "gold", "weapon.R")
    # central crystal + side shards
    c.cone("staff_crystal", (stx, sty, 2.22), 0.085, 0.0, 0.30, "glow_violet", "weapon.R", verts=8 if style["smooth"] else 5)
    c.cone("staff_crystal_l", (stx - 0.065, sty - 0.01, 2.20), 0.05, 0.0, 0.20, "glow_cyan", "weapon.R", rot=(0, -0.35, 0), verts=6)
    c.cone("staff_crystal_r", (stx + 0.06, sty + 0.01, 2.19), 0.045, 0.0, 0.18, "glow_violet", "weapon.R", rot=(0, 0.35, 0), verts=6)
    c.torus("staff_halo", (stx, sty, 2.25), 0.155, 0.022, "gold", "weapon.R", rot=(math.pi / 2, 0, 0), mseg=26 if style["smooth"] else 10, nseg=6)
    c.torus("staff_halo_inner", (stx, sty, 2.25), 0.122, 0.014, acc, "weapon.R", rot=(math.pi / 2, 0, 0.5), mseg=24 if style["smooth"] else 8, nseg=5)
    c.cone_between("staff_charm_cord", (stx + 0.12, sty - 0.02, 2.05), (stx + 0.18, sty - 0.04, 1.80), 0.009, 0.008, "gold", "weapon.R", verts=5)
    c.cone("staff_charm_crystal", (stx + 0.185, sty - 0.044, 1.72), 0.03, 0.0, 0.11, "glow_cyan", "weapon.R", verts=5)
    c.slab("staff_ribbon", (stx + 0.08, sty + 0.01, 1.94), (stx + 0.17, sty + 0.02, 1.72), (0.045, 0.022), (0.03, 0.02), acc, "weapon.R")

    # Floating rune shards with tiny orbit rings, arranged around the shoulders.
    shards = [(0.48, -0.10, 1.94, 0.066, 0.17, "glow_violet", 0.2), (-0.43, -0.08, 1.57, 0.052, 0.14, "mage_accent", -0.3), (0.34, -0.14, 1.25, 0.048, 0.12, "glow_cyan", 0.5), (-0.36, 0.03, 2.26, 0.042, 0.10, "glow_violet", -0.5), (0.55, 0.05, 2.40, 0.038, 0.085, "glow_cyan", 0.2), (-0.55, -0.04, 1.98, 0.04, 0.095, "glow_violet", 0.1)]
    for i, (ox, oy, oz, rr, hh, mat, rotz) in enumerate(shards):
        c.cone(f"rune_shard_{i}", (ox, oy, oz), rr, 0.0, hh, mat, "chest", rot=(0.2 * i, 0.45 * i, rotz), verts=4)
        c.torus(f"rune_orbit_{i}", (ox, oy, oz), rr * 1.55, 0.008, "gold", "chest", rot=(math.radians(68), 0.4 * i, 0.2 * i), mseg=14, nseg=5)
        c.sphere(f"rune_core_{i}", (ox - 0.03, oy - 0.02, oz + 0.055), (0.016, 0.016, 0.018), "glow_holy" if i % 2 == 0 else acc, "chest")

    # Glowing orb hovering above the open left hand, enclosed by two tilted rings.
    handL = r["hand_L"]
    orb = Vector((handL.x + 0.115, handL.y - 0.125, handL.z + 0.21))
    c.sphere("hand_orb", orb, (0.080, 0.080, 0.080), "glow_cyan", "weapon.L")
    c.sphere("hand_orb_core", orb + Vector((-0.02, -0.04, 0.02)), (0.035, 0.035, 0.035), "bone", "weapon.L")
    c.torus("hand_orb_ring", orb, 0.122, 0.016, "gold", "weapon.L", rot=(math.radians(65), 0, 0.4), mseg=24 if style["smooth"] else 8, nseg=6)
    c.torus("hand_orb_ring2", orb, 0.105, 0.012, acc, "weapon.L", rot=(math.radians(65), 0.95, -0.4), mseg=22 if style["smooth"] else 8, nseg=5)
    c.torus("hand_orb_ring3", orb, 0.090, 0.009, "glow_violet", "weapon.L", rot=(math.radians(20), 0.3, 1.2), mseg=20 if style["smooth"] else 8, nseg=5)
    for i, a in enumerate((0.3, 2.4, 4.6)):
        c.sphere(f"orb_mote_{i}", (orb.x + math.cos(a) * 0.15, orb.y - 0.02, orb.z + math.sin(a) * 0.15), (0.017, 0.017, 0.017), "glow_cyan" if i != 1 else acc, "weapon.L")

    c.join_and_bind((0, 0, 0), 1.0)
    return c
# ----------------------------------------------------------------------------
# PRIEST / EXORCIST
# ----------------------------------------------------------------------------

def build_priest(style, mats):
    r = human_rig(style)
    c = Character("priest", style, mats)
    c.set_armature(make_armature("priest", r["bones"]))
    b = style["bulk"] * 1.02
    shw = r["shw"]
    hz = r["hip_z"]
    hs = r["hs"]
    hc = r["head_c"]
    sz = r["shoulder_z"]
    acc = "priest_accent"
    gold = "gold"
    vseg = 18 if style["smooth"] else 8

    # Boots peeking from under the cassock (visible toes, soles and buckles).
    for side, sx in (("L", 1.0), ("R", -1.0)):
        c.sphere(f"shoe_{side}", (sx * 0.135 * b, -0.255 * b, 0.072), (0.088 * b, 0.15 * b, 0.064 * b), "leather_dark", "foot." + side)
        c.box(f"shoe_sole_{side}", (sx * 0.135 * b, -0.24 * b, 0.020), (0.165 * b, 0.30 * b, 0.035), "leather_dark", "foot." + side)
        c.sphere(f"shoe_buckle_{side}", (sx * 0.135 * b, -0.36 * b, 0.09), (0.042, 0.022, 0.036), gold, "foot." + side)
        c.sphere(f"shoe_cap_{side}", (sx * 0.135 * b, -0.36 * b, 0.060), (0.078 * b, 0.062 * b, 0.050 * b), "leather", "foot." + side)

    # Layered vestments: inner alb, outer cassock with front opening, side pleats, embroidered hem.
    c.cone("alb_skirt", (0, 0.008, 0.48), 0.245 * b, 0.425 * b, 0.86, "priest_dark", "pelvis", verts=28 if style["smooth"] else 8)
    c.torus("alb_hem", (0, 0.008, 0.062), 0.420 * b, 0.024, "bone", "pelvis", mseg=30 if style["smooth"] else 10, nseg=6)
    c.torus("cassock_hem", (0, 0.0, 0.115), 0.395 * b, 0.032, "priest", "pelvis", mseg=30 if style["smooth"] else 10, nseg=7)
    c.torus("cassock_hem_trim", (0, 0.0, 0.155), 0.373 * b, 0.020, acc, "pelvis", mseg=30 if style["smooth"] else 10, nseg=6)
    # outer cassock split at the front with two folds and a center panel
    for sx in (1.0, -1.0):
        c.slab(f"cassock_panel_{sx}", (sx * 0.10 * shw * b, -0.135 * b, hz + 0.10), (sx * 0.20 * b, -0.24 * b, 0.10), (0.20 * b, 0.045), (0.265 * b, 0.05), "priest", "pelvis")
        c.slab(f"cassock_panel_fold_{sx}", (sx * 0.21 * b, -0.10 * b, hz + 0.07), (sx * 0.33 * b, -0.14 * b, 0.14), (0.055, 0.03), (0.075, 0.03), "priest_dark", "pelvis")
        c.slab(f"cassock_edge_{sx}", (sx * 0.025 * b, -0.165 * b, hz + 0.06), (sx * 0.065 * b, -0.265 * b, 0.10), (0.03, 0.03), (0.04, 0.03), acc, "pelvis")
        c.slab(f"cassock_side_slit_{sx}", (sx * 0.34 * b, 0.0, 0.22), (sx * 0.395 * b, 0.0, 0.085), (0.035, 0.10), (0.045, 0.13), "priest_dark", "pelvis")
    c.slab("cassock_center", (0, -0.16 * b, hz + 0.05), (0, -0.25 * b, 0.10), (0.115, 0.035), (0.15, 0.04), "priest_dark", "pelvis")
    for i, oz in enumerate((0.62, 0.48, 0.34, 0.20)):
        c.box(f"center_embroidery_{i}", (0, -0.19 * b - (0.03 if oz < 0.45 else 0.0), oz), (0.065, 0.022, 0.024), acc, "pelvis", rot=(0, 0.78 if i % 2 == 0 else 0.0, 0))
        c.box(f"center_embroidery_b_{i}", (0, -0.195 * b - (0.03 if oz < 0.45 else 0.0), oz), (0.024, 0.022, 0.065), acc, "pelvis", rot=(0, 0.0, 0))
    # back train and pleats
    c.slab("cassock_train", (0, 0.14 * b, hz + 0.10), (0, 0.29 * b, 0.10), (0.28 * b, 0.045), (0.52 * b, 0.05), "priest", "pelvis")
    for i, ox in enumerate((-0.15, -0.05, 0.05, 0.15)):
        c.slab(f"train_pleat_{i}", (ox * shw * b, 0.16 * b, hz + 0.04), (ox * 1.8 * b, 0.30 * b, 0.11), (0.052, 0.025), (0.075, 0.026), "priest_dark" if i % 2 == 0 else "priest", "pelvis")
    c.slab("train_trim", (0, 0.302 * b, 0.10), (0, 0.309 * b, 0.065), (0.46 * b, 0.025), (0.52 * b, 0.025), acc, "pelvis")

    # Torso: layered cassock, scapular, stole, cincture and chest sun medallion.
    c.sphere("pelvis", (0, 0, hz - 0.02), (0.20 * shw * b, 0.13 * b, 0.14), "priest_dark", "pelvis")
    c.sphere("waist", (0, 0, hz + 0.16), (0.176 * shw * b, 0.12 * b, 0.18), "priest", "spine")
    c.sphere("chest", (0, -0.005, hz + 0.36), (0.24 * shw * b, 0.15 * b, 0.22), "priest", "chest")
    c.sphere("scapular", (0, -0.055 * b, hz + 0.35), (0.19 * shw * b, 0.115 * b, 0.21), "priest_dark", "chest")
    # stole: two front bands with inner crimson, crosses and fringed ends
    for sx in (1.0, -1.0):
        c.slab(f"stole_{sx}", (sx * 0.088 * shw * b, -0.145 * b, sz + 0.005), (sx * 0.105 * shw * b, -0.25 * b, hz - 0.30), (0.105, 0.035), (0.12, 0.035), acc, "spine")
        c.slab(f"stole_inner_{sx}", (sx * 0.088 * shw * b, -0.167 * b, sz - 0.01), (sx * 0.105 * shw * b, -0.27 * b, hz - 0.30), (0.056, 0.03), (0.068, 0.03), "priest", "spine")
        c.slab(f"stole_trim_{sx}", (sx * 0.088 * shw * b, -0.188 * b, sz - 0.01), (sx * 0.105 * shw * b, -0.292 * b, hz - 0.30), (0.014, 0.026), (0.018, 0.026), gold, "spine")
        for i, tz in enumerate((sz - 0.13, hz + 0.22, hz - 0.02, hz - 0.25)):
            yy = -0.195 * b - (0.055 * b if tz < hz else 0.0) - (0.062 * b if tz < hz - 0.15 else 0.0)
            c.box(f"stole_cross_v_{sx}_{i}", (sx * 0.098 * shw * b, yy, tz), (0.075, 0.022, 0.022), "priest", "chest" if i == 0 else "pelvis")
            c.box(f"stole_cross_h_{sx}_{i}", (sx * 0.098 * shw * b, yy, tz), (0.022, 0.022, 0.075), "priest", "chest" if i == 0 else "pelvis")
        c.box(f"stole_end_{sx}", (sx * 0.105 * shw * b, -0.30 * b, hz - 0.31), (0.13, 0.03, 0.035), gold, "pelvis")
        for j in range(3):
            c.cone(f"stole_fringe_{sx}_{j}", (sx * (0.07 + j * 0.035) * shw * b, -0.30 * b, hz - 0.36), 0.012, 0.006, 0.075, gold, "pelvis", rot=(math.pi, 0, 0), verts=5)
    # rope cincture with braided rings, knot, hanging tails and tassels
    c.torus("cincture", (0, 0, hz + 0.14), 0.193 * shw * b, 0.033, gold, "pelvis", scale=(1.0, 0.78, 1.0), mseg=24, nseg=7)
    c.torus("cincture_rope", (0, 0, hz + 0.14), 0.193 * shw * b, 0.015, "priest", "pelvis", scale=(1.0, 0.78, 1.0), rot=(0.0, 0.0, 0.03), mseg=24, nseg=5)
    c.sphere("cincture_knot", (-0.095 * shw * b, -0.15 * b, hz + 0.12), (0.058, 0.046, 0.058), gold, "pelvis")
    c.sphere("cincture_knot2", (-0.095 * shw * b, -0.15 * b, hz + 0.12), (0.032, 0.035, 0.034), acc, "pelvis")
    c.slab("cincture_tail_a", (-0.105 * shw * b, -0.145 * b, hz + 0.085), (-0.135 * shw * b, -0.185 * b, hz - 0.32), (0.052, 0.03), (0.068, 0.03), acc, "pelvis")
    c.slab("cincture_tail_b", (-0.065 * shw * b, -0.15 * b, hz + 0.09), (-0.085 * shw * b, -0.19 * b, hz - 0.24), (0.045, 0.03), (0.058, 0.03), gold, "pelvis")
    for i, (ox, oz) in enumerate(((-0.135, -0.32), (-0.085, -0.24))):
        c.sphere(f"cincture_tassel_knot_{i}", (ox * shw * b, -0.188 * b, hz + oz - 0.015), (0.034, 0.032, 0.032), gold, "pelvis")
        c.cone(f"cincture_tassel_{i}", (ox * shw * b, -0.188 * b, hz + oz - 0.075), 0.032, 0.014, 0.085, acc if i == 1 else gold, "pelvis", verts=8 if style["smooth"] else 5)
    # rosary beads hanging from the cincture
    for i in range(9):
        a = i * 0.33
        bx = 0.145 * shw * b + math.sin(a) * 0.055 * b
        bz = hz + 0.025 - i * 0.038 - math.sin(a * 0.7) * 0.025
        c.sphere(f"rosary_bead_{i}", (bx, -0.195 * b - math.cos(a) * 0.012, bz), (0.022, 0.020, 0.022), "bone" if i % 3 != 0 else gold, "pelvis")
    c.box("rosary_cross_v", (0.145 * shw * b, -0.20 * b, hz - 0.375), (0.022, 0.022, 0.085), gold, "pelvis")
    c.box("rosary_cross_h", (0.145 * shw * b, -0.20 * b, hz - 0.35), (0.07, 0.022, 0.022), gold, "pelvis")
    # belt pouch / prayer book satchel and holy water flask
    c.sphere("satchel", (-0.205 * shw * b, -0.055, hz + 0.015), (0.085, 0.075, 0.12), "leather_dark", "pelvis")
    c.sphere("satchel_flap", (-0.205 * shw * b, -0.12 * b, hz + 0.07), (0.09, 0.035, 0.055), "leather", "pelvis")
    c.sphere("satchel_clasp", (-0.205 * shw * b, -0.155 * b, hz + 0.04), (0.03, 0.022, 0.03), gold, "pelvis")
    c.sphere("flask_body", (0.215 * shw * b, -0.085, hz + 0.015), (0.05, 0.045, 0.075), "steel", "pelvis")
    c.cyl("flask_neck", (0.215 * shw * b, -0.085, hz + 0.10), 0.024, 0.06, "steel_dark", "pelvis", verts=10 if style["smooth"] else 6)
    c.sphere("flask_stopper", (0.215 * shw * b, -0.085, hz + 0.143), (0.032, 0.03, 0.03), gold, "pelvis")
    c.box("flask_cross_v", (0.215 * shw * b, -0.136 * b, hz + 0.015), (0.02, 0.016, 0.070), gold, "pelvis")
    c.box("flask_cross_h", (0.215 * shw * b, -0.136 * b, hz + 0.03), (0.055, 0.016, 0.02), gold, "pelvis")

    # Visible neck, amice collar and layered cowl rings.
    add_neck(c, r, skin_mat="troll_skin", base_mat="priest", collar_mat="priest_dark", scale=1.0, wrap_rings=2)
    c.torus("amice_collar", (0, -0.015, sz + 0.028), 0.108 * b, 0.036, "bone", "chest", scale=(1.0, 0.86, 1.0), rot=(0.12, 0, 0), mseg=24 if style["smooth"] else 8, nseg=7)
    c.torus("amice_trim", (0, -0.016, sz + 0.058), 0.100 * b, 0.015, acc, "neck", scale=(1.0, 0.86, 1.0), rot=(0.14, 0, 0), mseg=22 if style["smooth"] else 8, nseg=5)

    # Shoulder cape / mantle: layered, pleated, gold-trimmed, with embroidered crosses.
    c.cone("mantle_lower", (0, 0.015, sz - 0.055), 0.455 * b, 0.23 * b, 0.21, "priest_dark", "chest", verts=28 if style["smooth"] else 8)
    c.cone("mantle_upper", (0, 0.008, sz + 0.035), 0.345 * b, 0.215 * b, 0.14, "priest", "chest", verts=26 if style["smooth"] else 8)
    c.torus("mantle_trim", (0, 0.015, sz - 0.155), 0.442 * b, 0.028, gold, "chest", mseg=32 if style["smooth"] else 10, nseg=6)
    c.torus("mantle_trim2", (0, 0.008, sz - 0.015), 0.352 * b, 0.020, acc, "chest", mseg=28 if style["smooth"] else 10, nseg=6)
    for i, ox in enumerate((-0.29, -0.15, 0.15, 0.29)):
        c.slab(f"mantle_fold_{i}", (ox * 0.8 * b, 0.02, sz - 0.02), (ox * 1.28 * b, 0.05, sz - 0.16), (0.05, 0.035), (0.07, 0.03), "priest_dark" if i % 2 == 0 else "priest", "chest")
    c.slab("mantle_front_panel", (0, -0.155 * b, sz - 0.01), (0, -0.24 * b, sz - 0.18), (0.15, 0.035), (0.20, 0.04), "priest", "chest")
    c.slab("mantle_front_trim", (0, -0.177 * b, sz - 0.025), (0, -0.265 * b, sz - 0.18), (0.17, 0.024), (0.22, 0.024), gold, "chest")
    # cross on the mantle front
    c.box("mantle_cross_v", (0, -0.215 * b, sz - 0.075), (0.03, 0.025, 0.085), acc, "chest")
    c.box("mantle_cross_h", (0, -0.215 * b, sz - 0.058), (0.075, 0.025, 0.026), acc, "chest")
    for sx in (1.0, -1.0):
        c.sphere(f"mantle_clasp_{sx}", (sx * 0.18 * shw * b, -0.14 * b, sz + 0.005), (0.045, 0.032, 0.045), gold, "chest")
        c.sphere(f"mantle_clasp_gem_{sx}", (sx * 0.18 * shw * b, -0.168 * b, sz + 0.005), (0.022, 0.02, 0.023), "glow_holy", "chest")
    # pectoral chain (front arc of gold links) + layered sun medallion
    chain_pts = []
    for i in range(9):
        t = i / 8.0
        ang = math.pi * (1.0 - t)
        cx = math.cos(ang) * 0.165 * shw * b
        cy = -0.135 * b - 0.055 * b * math.sin(ang)
        cz = hz + 0.51 - 0.105 * math.sin(ang)
        chain_pts.append(Vector((cx, cy, cz)))
        c.sphere(f"pectoral_link_{i}", (cx, cy, cz), (0.021, 0.018, 0.023), gold, "chest")
    c.sphere("medallion_joint", (0, -0.198 * b, hz + 0.405), (0.035, 0.028, 0.035), gold, "chest")
    add_sun_disc(c, "medallion", (0, -0.212 * b, hz + 0.34), 0.095, gold, "glow_holy", "chest")
    c.torus("medallion_ring", (0, -0.205 * b, hz + 0.34), 0.125, 0.018, acc, "chest", rot=(math.pi / 2, 0, 0), mseg=24 if style["smooth"] else 10, nseg=6)

    # Arms: layered sleeves, elbow folds, flared embroidered cuffs, articulated hands.
    human_arms(c, r, "priest", "priest", "troll_skin", shoulder_mat="priest", shoulder_scale=1.0,
               joint_mat="priest_dark", cuff_mat=gold, glove_mat="troll_skin", finger_mat="troll_skin",
               trim_mat=acc, bracer=False, upper_trim_mat=acc, hand_scale=1.0)
    for side, sx in (("L", 1.0), ("R", -1.0)):
        sh = r[f"sh_{side}"]
        elb = r[f"elb_{side}"]
        hand = r[f"hand_{side}"]
        # bloused upper sleeve with folds and a shoulder seam
        c.sphere(f"sleeve_puff_{side}", vlerp(sh, elb, 0.60) + Vector((sx * 0.008, 0.0, 0.0)), (0.112 * b, 0.108 * b, 0.14 * b), "priest", f"upper_arm.{side}")
        for i, t in enumerate((0.30, 0.46, 0.62, 0.80)):
            c.ring_between(f"sleeve_fold_{side}_{i}", sh, elb, t, (0.103 - i * 0.006) * b, 0.016 * b, acc if i == 1 else "priest_dark", f"upper_arm.{side}", mseg=20, nseg=6)
        c.torus(f"shoulder_seam_{side}", (sh.x, sh.y, sh.z - 0.02), 0.105 * b, 0.021 * b, gold, f"upper_arm.{side}", rot=(0.0, 0.0, 0.0), scale=(1.0, 0.95, 1.0), mseg=20, nseg=6)
        # sleeve cuff: bell shell with inner lining, trim and embroidered cross
        top = vlerp(elb, hand, 0.34)
        bot = vlerp(elb, hand, 0.99) + Vector((0, 0, -0.015))
        c.cone_between(f"cuff_sleeve_{side}", top, bot, 0.080 * b, 0.142 * b, "priest", f"forearm.{side}", verts=18 if style["smooth"] else 8)
        c.cone_between(f"cuff_lining_{side}", vlerp(top, bot, 0.80), bot + Vector((-sx * 0.006, -0.004, 0.01)), 0.112 * b, 0.146 * b, "priest_dark", f"forearm.{side}", verts=18 if style["smooth"] else 8)
        c.ring_between(f"cuff_trim_a_{side}", top, bot, 0.92, 0.146 * b, 0.022 * b, gold, f"forearm.{side}", mseg=22 if style["smooth"] else 8, nseg=6)
        c.ring_between(f"cuff_trim_b_{side}", top, bot, 0.42, 0.104 * b, 0.018 * b, acc, f"forearm.{side}", mseg=20 if style["smooth"] else 8, nseg=6)
        cmid = vlerp(top, bot, 0.62)
        c.box(f"cuff_cross_v_{side}", (cmid.x + sx * 0.03 * b, cmid.y - 0.112 * b, cmid.z), (0.026, 0.024, 0.105), acc, f"forearm.{side}", rot=(0.0, 0.15 * sx, 0.0))
        c.box(f"cuff_cross_h_{side}", (cmid.x + sx * 0.03 * b, cmid.y - 0.115 * b, cmid.z + 0.025), (0.075, 0.024, 0.024), acc, f"forearm.{side}", rot=(0.0, 0.15 * sx, 0.0))
        c.sphere(f"cuff_gem_{side}", (cmid.x + sx * 0.03 * b, cmid.y - 0.132 * b, cmid.z + 0.025), (0.025, 0.02, 0.025), "glow_holy", f"forearm.{side}")

    # Head: stern face, brow, cheekbones, short hair, forked beard, moustache.
    human_head(c, r, skin_mat="troll_skin", eye_mat="eye", eye_size=0.024, hair_mat="priest_dark")
    for sx in (1.0, -1.0):
        c.sphere(f"temple_hair_{sx}", (sx * 0.105 * hs, hc.y + 0.02 * hs, hc.z + 0.085 * hs), (0.050 * hs, 0.105 * hs, 0.085 * hs), "priest_dark", "head")
        c.sphere(f"sideburn_{sx}", (sx * 0.122 * hs, hc.y - 0.035 * hs, hc.z + 0.015 * hs), (0.028 * hs, 0.052 * hs, 0.07 * hs), "priest_dark", "head")
        # frown brow crease and crow's feet
        c.box(f"frown_{sx}", (sx * 0.018 * hs, hc.y - 0.15 * hs, hc.z + 0.078 * hs), (0.010, 0.02, 0.040 * hs), "leather_dark", "head", rot=(0, -sx * 0.22, 0))
        c.box(f"crow_foot_{sx}", (sx * 0.118 * hs, hc.y - 0.09 * hs, hc.z + 0.028 * hs), (0.03 * hs, 0.018, 0.010), "leather_dark", "head", rot=(0, -sx * 0.30, 0))
        c.cone_between(f"moustache_a_{sx}", (sx * 0.018 * hs, hc.y - 0.15 * hs, hc.z - 0.065 * hs), (sx * 0.078 * hs, hc.y - 0.155 * hs, hc.z - 0.085 * hs), 0.024 * hs, 0.016 * hs, "priest_dark", "head", verts=6)
    # grey forked beard with two main strands and a center tip
    for i, (ox, ln, wd, ang) in enumerate(((0.0, 0.28, 0.082, 0.0), (0.05, 0.23, 0.054, 0.20), (-0.05, 0.23, 0.054, -0.20), (0.025, 0.19, 0.044, 0.08), (-0.025, 0.19, 0.044, -0.08))):
        c.cone(f"beard_{i}", (ox * hs, hc.y - 0.115 * hs, hc.z - 0.145 * hs - ln * hs * 0.5), wd * hs, 0.010, ln * hs, "priest_dark" if i != 0 else "bone", "head", rot=(math.radians(172), 0, ang), verts=10 if style["smooth"] else 6)
    c.sphere("beard_tie", (0, hc.y - 0.14 * hs, hc.z - 0.30 * hs), (0.034, 0.03, 0.026), gold, "head")

    # Mitre: layered base band, peaked front/back panels, gold trim, jewels, sun emblem, lappets.
    mz = hc.z + 0.18 * hs
    c.cyl("mitre_base", (0, hc.y, mz + 0.035), 0.152 * hs, 0.085, "priest", "head", verts=24 if style["smooth"] else 8)
    c.torus("mitre_band", (0, hc.y, mz + 0.016), 0.154 * hs, 0.030, gold, "head", mseg=26 if style["smooth"] else 10, nseg=6)
    c.torus("mitre_band2", (0, hc.y, mz + 0.076), 0.150 * hs, 0.018, acc, "head", mseg=24 if style["smooth"] else 8, nseg=5)
    # front/back peaking panels: slabs with pointed tops (a second small slab creates the peak)
    c.slab("mitre_front", (0, hc.y - 0.035 * hs, mz + 0.36 * hs), (0, hc.y - 0.010 * hs, mz + 0.075), (0.050, 0.095), (0.242 * hs, 0.17 * hs), "priest", "head")
    c.slab("mitre_back", (0, hc.y + 0.075 * hs, mz + 0.33 * hs), (0, hc.y + 0.030 * hs, mz + 0.075), (0.044, 0.085), (0.215 * hs, 0.155 * hs), "priest_dark", "head")
    c.slab("mitre_front_trim", (0, hc.y - 0.086 * hs, mz + 0.31 * hs), (0, hc.y - 0.058 * hs, mz + 0.08), (0.036, 0.028), (0.055, 0.028), gold, "head")
    c.box("mitre_strip", (0, hc.y - 0.102 * hs, mz + 0.19 * hs), (0.036, 0.022, 0.20 * hs), gold, "head", rot=(0.06, 0, 0))
    c.box("mitre_cross_v", (0, hc.y - 0.118 * hs, mz + 0.235 * hs), (0.025, 0.018, 0.07), acc, "head", rot=(0.06, 0, 0))
    c.box("mitre_cross_h", (0, hc.y - 0.118 * hs, mz + 0.245 * hs), (0.065, 0.018, 0.022), acc, "head", rot=(0.06, 0, 0))
    add_sun_disc(c, "mitre_sun", (0, hc.y - 0.112 * hs, mz + 0.102 * hs), 0.050, gold, "glow_holy", "head")
    # jewels along the base band and trim of the mitre
    for i, (ox, oz, mat) in enumerate(((0.095, 0.038, acc), (-0.095, 0.038, acc), (0.055, 0.098, "glow_holy"), (-0.055, 0.098, "glow_holy"), (0.0, 0.048, "glow_holy"))):
        c.sphere(f"mitre_jewel_{i}", (ox * hs, hc.y - 0.112 * hs - (0.012 if abs(ox) < 0.07 else 0.0), mz + oz * hs * 1.2), (0.024, 0.02, 0.028), mat, "head")
    # infulae (lappets) hanging from the back of the mitre with crosses and fringe
    for sx in (1.0, -1.0):
        c.slab(f"lappet_{sx}", (sx * 0.085 * hs, hc.y + 0.095 * hs, mz + 0.06), (sx * 0.16 * hs, hc.y + 0.18 * hs, hc.z - 0.26 * hs), (0.072, 0.028), (0.085, 0.028), "priest", "head")
        c.slab(f"lappet_trim_{sx}", (sx * 0.085 * hs, hc.y + 0.112 * hs, mz + 0.045), (sx * 0.16 * hs, hc.y + 0.20 * hs, hc.z - 0.26 * hs), (0.018, 0.024), (0.022, 0.024), acc, "head")
        for j, tz in enumerate((mz - 0.07, hc.z - 0.03, hc.z - 0.17)):
            lx = sx * (0.115 + j * 0.018) * hs
            ly = hc.y + 0.13 * hs + j * 0.022 * hs
            c.box(f"lappet_cross_v_{sx}_{j}", (lx, ly, tz), (0.026, 0.022, 0.075), acc, "head")
            c.box(f"lappet_cross_h_{sx}_{j}", (lx, ly, tz + 0.015), (0.065, 0.022, 0.024), acc, "head")
        for j in range(3):
            c.cone(f"lappet_fringe_{sx}_{j}", (sx * (0.128 + j * 0.018) * hs, hc.y + 0.19 * hs, hc.z - 0.30 * hs), 0.013, 0.006, 0.07, gold, "head", rot=(math.pi, 0, 0), verts=5)

    # Censer on a real chain of alternating links in the left hand: ornate lid, ember, cage bars, finial, smoke.
    handL = r["hand_L"]
    top = Vector((handL.x + 0.085, handL.y - 0.06, handL.z - 0.015))
    bot = Vector((handL.x + 0.155, handL.y - 0.205, handL.z - 0.455))
    c.ring_between("censer_handle_ring", top, bot, 0.01, 0.028, 0.010, gold, "weapon.L", mseg=14, nseg=5)
    links = 7
    for i in range(links):
        a = vlerp(top, bot, i / links)
        b = vlerp(top, bot, (i + 1) / links)
        mid = vlerp(a, b, 0.5)
        c.torus(f"censer_link_{i}", mid, 0.026, 0.009, gold if i % 2 == 0 else "steel_dark", "weapon.L", rot=(math.pi / 2 if i % 2 == 0 else 0.0, math.pi / 2, 0.25), mseg=12, nseg=5)
    # top cap and hanging loop
    c.sphere("censer_cap_top", bot, (0.058, 0.058, 0.052), gold, "weapon.L")
    c.torus("censer_loop_top", (bot.x, bot.y, bot.z + 0.055), 0.035, 0.011, gold, "weapon.L", rot=(math.pi / 2, 0, 0), mseg=14, nseg=5)
    c.cone("censer_lid", (bot.x, bot.y, bot.z - 0.060), 0.085, 0.045, 0.10, acc, "weapon.L", verts=16 if style["smooth"] else 8)
    c.torus("censer_lid_ring", (bot.x, bot.y, bot.z - 0.105), 0.088, 0.017, gold, "weapon.L", mseg=18 if style["smooth"] else 8, nseg=6)
    # glowing ember body
    c.sphere("censer_ember", (bot.x, bot.y, bot.z - 0.165), (0.075, 0.075, 0.082), "ember", "weapon.L")
    # openwork cage: vertical ribs around ember
    for i in range(6):
        a = i * math.pi / 3
        px = bot.x + math.cos(a) * 0.083
        py = bot.y + math.sin(a) * 0.020
        c.cone_between(f"censer_rib_{i}", (px, py, bot.z - 0.105), (bot.x + math.cos(a) * 0.094, bot.y + math.sin(a) * 0.025, bot.z - 0.20), 0.014, 0.011, gold, "weapon.L", verts=6)
        c.cone_between(f"censer_rib_low_{i}", (bot.x + math.cos(a) * 0.094, bot.y + math.sin(a) * 0.025, bot.z - 0.20), (bot.x + math.cos(a) * 0.055, bot.y + math.sin(a) * 0.018, bot.z - 0.265), 0.011, 0.009, gold, "weapon.L", verts=6)
    c.torus("censer_belly_ring", (bot.x, bot.y, bot.z - 0.20), 0.090, 0.016, "steel_dark", "weapon.L", mseg=18 if style["smooth"] else 8, nseg=6)
    c.cone("censer_base", (bot.x, bot.y, bot.z - 0.29), 0.055, 0.020, 0.075, gold, "weapon.L", verts=12 if style["smooth"] else 6)
    c.sphere("censer_finial", (bot.x, bot.y, bot.z - 0.34), (0.032, 0.032, 0.038), "steel_dark", "weapon.L")
    c.cone("censer_drop", (bot.x, bot.y, bot.z - 0.385), 0.022, 0.0, 0.065, "glow_holy", "weapon.L", rot=(math.pi, 0, 0), verts=6)
    # smoke puffs: layered pale spheres rising and curling
    for i, (ox, oy, oz, sc, mat) in enumerate(((0.02, -0.01, -0.145, 0.060, "bone"), (-0.025, -0.02, -0.235, 0.075, "bone"), (0.015, -0.025, -0.325, 0.088, "priest"), (0.065, -0.035, -0.405, 0.072, "bone"), (-0.02, -0.035, -0.47, 0.058, "priest"))):
        c.sphere(f"smoke_{i}", (bot.x + ox, bot.y + oy, bot.z + oz), (sc, sc, sc * 1.15), mat, "weapon.L")
    c.torus("smoke_wisp_1", (bot.x + 0.03, bot.y - 0.03, bot.z - 0.385), 0.052, 0.018, "bone", "weapon.L", rot=(0.3, 0.4, 0.2), mseg=14, nseg=5)

    # Heavy illuminated tome in the right hand: pages, spine bands, corner pieces, clasp, ribbon, sun emblem.
    handR = r["hand_R"]
    book_c = Vector((handR.x - 0.06, handR.y - 0.105, handR.z + 0.115))
    rot = (0.35, -0.12, 0.10)
    c.box("tome_back_cover", (book_c.x, book_c.y + 0.050, book_c.z), (0.32, 0.042, 0.41), "leather_dark", "weapon.R", rot=rot)
    c.box("tome_pages", (book_c.x, book_c.y + 0.010, book_c.z - 0.004), (0.285, 0.060, 0.365), "bone", "weapon.R", rot=rot)
    c.box("tome_page_line_a", (book_c.x, book_c.y - 0.022, book_c.z - 0.10), (0.275, 0.014, 0.035), "priest_dark", "weapon.R", rot=rot)
    c.box("tome_page_line_b", (book_c.x, book_c.y - 0.022, book_c.z - 0.045), (0.278, 0.014, 0.025), "priest_dark", "weapon.R", rot=rot)
    c.box("tome_front_cover", (book_c.x, book_c.y - 0.040, book_c.z), (0.32, 0.045, 0.41), "knight_cloth_dark", "weapon.R", rot=rot)
    c.box("tome_front_plate", (book_c.x, book_c.y - 0.068, book_c.z + 0.015), (0.245, 0.022, 0.31), "priest", "weapon.R", rot=rot)
    c.box("tome_spine", (book_c.x + 0.15, book_c.y - 0.10, book_c.z), (0.060, 0.105, 0.415), "leather_dark", "weapon.R", rot=rot)
    for i, oz in enumerate((-0.145, -0.05, 0.05, 0.145)):
        c.box(f"tome_spine_band_{i}", (book_c.x + 0.155, book_c.y - 0.105, book_c.z + oz), (0.068, 0.112, 0.026), gold, "weapon.R", rot=rot)
    for i, (ox, oz) in enumerate(((-0.145, 0.185), (0.145, 0.185), (-0.145, -0.185), (0.145, -0.185))):
        c.box(f"tome_corner_{i}", (book_c.x + ox, book_c.y - 0.065, book_c.z + oz), (0.062, 0.050, 0.062), gold, "weapon.R", rot=rot)
        c.sphere(f"tome_corner_stud_{i}", (book_c.x + ox * 1.02, book_c.y - 0.095, book_c.z + oz), (0.016, 0.014, 0.016), acc, "weapon.R")
    c.box("tome_clasp", (book_c.x - 0.135, book_c.y - 0.05, book_c.z - 0.02), (0.075, 0.028, 0.17), gold, "weapon.R", rot=rot)
    c.sphere("tome_clasp_stud", (book_c.x - 0.14, book_c.y - 0.07, book_c.z - 0.02), (0.025, 0.020, 0.025), "glow_holy", "weapon.R")
    add_sun_disc(c, "tome_sun", (book_c.x, book_c.y - 0.086, book_c.z + 0.035), 0.072, gold, "glow_holy", "weapon.R")
    c.box("tome_sun_cross_v", (book_c.x, book_c.y - 0.12, book_c.z + 0.035), (0.020, 0.018, 0.13), acc, "weapon.R")
    c.box("tome_sun_cross_h", (book_c.x, book_c.y - 0.12, book_c.z + 0.035), (0.075, 0.018, 0.022), acc, "weapon.R")
    c.slab("tome_ribbon", (book_c.x - 0.03, book_c.y - 0.075, book_c.z - 0.205), (book_c.x - 0.06, book_c.y - 0.08, book_c.z - 0.34), (0.038, 0.016), (0.030, 0.016), acc, "weapon.R")
    c.cone("tome_ribbon_end", (book_c.x - 0.06, book_c.y - 0.08, book_c.z - 0.365), 0.022, 0.006, 0.05, gold, "weapon.R", rot=(math.pi, 0, 0), verts=5)

    c.join_and_bind((0, 0, 0), 1.0)
    return c
# ----------------------------------------------------------------------------
# Scene, bases, labels, lights, camera, export, render
# ----------------------------------------------------------------------------

def make_base(style, mats, key, x, y, floor_z, height=0.14, radius=0.78):
    st = style
    smooth = st["smooth"]
    sides = st["base_sides"]
    col_base = "base"
    col_top = "base_top"
    top_r = radius
    bot_r = radius * (1.06 if st["base_style"] in ("round", "mini") else 1.0)
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides, radius=bot_r, depth=height, location=(x, y, floor_z + height / 2))
    obj = bpy.context.object
    obj.name = f"BASE_{style['id']}_{key}"
    obj.data.materials.append(mats[col_base])
    if smooth:
        for p in obj.data.polygons:
            p.use_smooth = True
    # top inlay
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides, radius=top_r * 0.88, depth=0.035, location=(x, y, floor_z + height + 0.0175))
    top = bpy.context.object
    top.name = f"BASE_TOP_{style['id']}_{key}"
    top.data.materials.append(mats[col_top])
    if smooth:
        for p in top.data.polygons:
            p.use_smooth = True
    # rim
    if st["base_style"] == "mini":
        bpy.ops.mesh.primitive_torus_add(major_radius=top_r * 0.82, minor_radius=0.025, major_segments=32, minor_segments=8, location=(x, y, floor_z + height + 0.036))
        rim = bpy.context.object
        rim.name = f"BASE_RIM_{style['id']}_{key}"
        rim.data.materials.append(mats["gold"])
        for p in rim.data.polygons:
            p.use_smooth = True
    elif st["base_style"] == "oct":
        bpy.ops.mesh.primitive_torus_add(major_radius=top_r * 0.80, minor_radius=0.02, major_segments=8, minor_segments=5, location=(x, y, floor_z + height + 0.036))
        rim = bpy.context.object
        rim.name = f"BASE_RIM_{style['id']}_{key}"
        rim.data.materials.append(mats["gold"])
    elif st["base_style"] == "facet":
        bpy.ops.mesh.primitive_torus_add(major_radius=top_r * 0.82, minor_radius=0.018, major_segments=8, minor_segments=4, location=(x, y, floor_z + height + 0.036), rotation=(0, 0, math.pi / 8))
        rim = bpy.context.object
        rim.name = f"BASE_RIM_{style['id']}_{key}"
        rim.data.materials.append(mats["gold"])
    elif st["base_style"] == "round":
        bpy.ops.mesh.primitive_torus_add(major_radius=top_r * 0.82, minor_radius=0.016, major_segments=32, minor_segments=6, location=(x, y, floor_z + height + 0.036))
        rim = bpy.context.object
        rim.name = f"BASE_RIM_{style['id']}_{key}"
        rim.data.materials.append(mats["gold"])
        for p in rim.data.polygons:
            p.use_smooth = True
    return floor_z + height + (0.035 if st["base_style"] in ("round", "mini", "oct", "facet") else 0.0)


def add_text(style, mats, name, text, loc, size, font, mat_key="label", align="CENTER"):
    cur = bpy.data.curves.new(name, type="FONT")
    cur.body = text
    cur.font = font
    cur.size = size
    cur.align_x = align
    cur.align_y = "CENTER"
    cur.extrude = 0.008
    cur.resolution_u = 4
    obj = bpy.data.objects.new(name, cur)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    obj.rotation_euler = (math.pi / 2, 0, 0)
    cur.materials.append(mats[mat_key])
    return obj


def add_box_static(name, loc, size, mat):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.scale = size
    obj.data.materials.append(mat)
    return obj


def point_light(obj, target):
    d = Vector(target) - obj.location
    obj.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()


def add_area(name, loc, target, energy, color, size, mat=None):
    data = bpy.data.lights.new(name, type="AREA")
    data.energy = energy
    data.color = color
    data.shape = "DISK"
    data.size = size
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    point_light(obj, target)
    return obj


def add_spot(name, loc, target, energy, color, angle_deg, blend=0.5, radius=1.0):
    data = bpy.data.lights.new(name, type="SPOT")
    data.energy = energy
    data.color = color
    data.spot_size = math.radians(angle_deg)
    data.spot_blend = blend
    data.shadow_soft_size = radius
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.location = loc
    point_light(obj, target)
    return obj


def add_sun(name, rotation_deg, energy, color, angle_deg=15.0):
    data = bpy.data.lights.new(name, type="SUN")
    data.energy = energy
    data.color = color
    data.angle = math.radians(angle_deg)
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.rotation_euler = tuple(math.radians(a) for a in rotation_deg)
    return obj


def setup_scene_common(style, mats, samples=24, engine="workbench"):
    sc = bpy.context.scene
    if engine == "cycles":
        sc.render.engine = "CYCLES"
        sc.cycles.device = "CPU"
        sc.cycles.samples = samples
        sc.cycles.use_adaptive_sampling = True
        sc.cycles.adaptive_threshold = 0.08
        sc.cycles.max_bounces = 2
        sc.cycles.diffuse_bounces = 1
        sc.cycles.glossy_bounces = 1
        sc.cycles.transmission_bounces = 0
        sc.cycles.transparent_max_bounces = 1
        try:
            sc.cycles.use_denoising = True
            sc.cycles.denoiser = "OPENIMAGEDENOISE"
        except Exception as e:
            print("denoiser unavailable:", e)
            sc.cycles.use_denoising = False
        try:
            sc.view_settings.view_transform = "AgX"
            sc.view_settings.look = "AgX - Medium High Contrast"
        except Exception as e:
            print("view transform fallback:", e)
        sc.view_settings.exposure = style["exposure"]
    else:
        sc.render.engine = "BLENDER_WORKBENCH"
        wb = WORKBENCH_STYLES[style["id"]]
        sh = sc.display.shading
        sh.light = "STUDIO"
        sh.studio_light = wb["studio"]
        sh.color_type = "MATERIAL"
        sh.show_shadows = wb["shadows"]
        sh.show_cavity = wb["cavity"]
        sh.cavity_type = "BOTH"
        sh.cavity_ridge_factor = wb["cav_ridge"]
        sh.cavity_valley_factor = wb["cav_valley"]
        sh.curvature_ridge_factor = wb["curv_ridge"]
        sh.curvature_valley_factor = wb["curv_valley"]
        sh.show_object_outline = wb["outline"]
        sh.object_outline_color = wb["outline_col"]
        sh.show_specular_highlight = wb["spec"]
        try:
            sh.background_type = "VIEWPORT"
            sh.background_color = srgb(wb["bg"])[:3]
        except Exception as e:
            print("workbench bg fallback:", e)
        try:
            sc.display.render_aa = "16"
        except Exception as e:
            print("workbench AA fallback:", e)
        try:
            sc.view_settings.view_transform = "Standard"
            sc.view_settings.look = "None"
            sc.view_settings.exposure = 0.0
        except Exception as e:
            print("workbench color fallback:", e)

    sc.render.resolution_x = 1600
    sc.render.resolution_y = 900
    sc.render.resolution_percentage = 100
    sc.render.image_settings.file_format = "PNG"
    sc.render.image_settings.color_mode = "RGB"
    sc.render.film_transparent = False

    # World (Cycles)
    world = bpy.data.worlds.new("World")
    world.use_nodes = True
    nt = world.node_tree
    bg = nt.nodes.get("Background")
    if bg is None:
        bg = nt.nodes.new("ShaderNodeBackground")
        out = nt.nodes.get("World Output") or nt.nodes.new("ShaderNodeOutputWorld")
        nt.links.new(bg.outputs[0], out.inputs[0])
    bg.inputs[0].default_value = (0.018, 0.022, 0.032, 1.0)
    bg.inputs[1].default_value = 0.55
    sc.world = world

    # Camera (orthographic front showcase)
    cam_data = bpy.data.cameras.new("Camera")
    cam_data.type = "ORTHO"
    cam_data.ortho_scale = 12.2
    cam = bpy.data.objects.new("Camera", cam_data)
    bpy.context.collection.objects.link(cam)
    cam.location = (0.0, -15.0, 2.95)
    cam.rotation_euler = (math.pi / 2, 0.0, 0.0)
    sc.camera = cam
    return sc


def build_environment(style, mats, font):
    st = style
    # platforms / shelves
    plat_mat = mats["platform"]
    # bottom platform: top z=0, bottom -0.35
    add_box_static("PLATFORM_BOTTOM", (0.0, 0.25, -0.175), (11.9, 2.4, 0.35), plat_mat)
    # top shelf: top z=3.35, bottom 3.00
    add_box_static("PLATFORM_TOP", (0.0, 0.25, 3.175), (11.9, 2.4, 0.35), plat_mat)
    # thin accent strips on front faces
    accent_mat = mats["gold"] if st["base_style"] in ("mini", "oct", "facet") else mats["base_top"]
    add_box_static("STRIP_BOTTOM", (0.0, -0.955, -0.005), (11.9, 0.025, 0.025), accent_mat)
    add_box_static("STRIP_TOP", (0.0, -0.955, 3.345), (11.9, 0.025, 0.025), accent_mat)
    # backdrop wall
    add_box_static("WALL", (0.0, 2.6, 3.0), (18.0, 0.2, 10.0), mats["wall"])
    # floor under bottom platform
    bpy.ops.mesh.primitive_plane_add(size=30, location=(0, 0, -0.351))
    floor = bpy.context.object
    floor.name = "FLOOR"
    floor.data.materials.append(mats["wall"])

    # labels
    slots_positions = {
        TROLL: (-3.65, 3.35, 3.18),
        KNIGHT: (0.0, 3.35, 3.18),
        DUELIST: (3.65, 3.35, 3.18),
        RANGER: (-3.65, 0.0, -0.17),
        MAGE: (0.0, 0.0, -0.17),
        PRIEST: (3.65, 0.0, -0.17),
    }
    for key in SLOTS:
        x, floor_z, label_z = slots_positions[key]
        add_text(st, mats, f"LABEL_{key}", LABELS[key], (x, -0.985, label_z), 0.17 if key != PRIEST else 0.145, font, align="CENTER")
    # title
    add_text(st, mats, "TITLE", st["title"], (-5.72, -0.985, 6.08), 0.235, font, align="LEFT")
    # small style tag line on right top
    tag = "СКЕЛЕТНЫЕ МОДЕЛИ · 6 ПЕРСОНАЖЕЙ · 22 КОСТИ"
    add_text(st, mats, "TAG", tag, (5.72, -0.985, 6.08), 0.135, font, align="RIGHT")
    return slots_positions, (0.0, floor_z)


def build_variant(num, samples=24, do_render=True, res_scale=1.0, engine="workbench"):
    style = STYLES[num]
    t0 = time.time()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    mats = build_materials(style)
    setup_scene_common(style, mats, samples=samples, engine=engine)
    sc.render.resolution_x = int(1600 * res_scale)
    sc.render.resolution_y = int(900 * res_scale)

    font = None
    if os.path.exists(FONT_PATH):
        font = bpy.data.fonts.load(FONT_PATH)
    if font is None:
        font = bpy.data.fonts.get("Bfont Regular") or bpy.data.fonts.load(FONT_PATH if os.path.exists(FONT_PATH) else "")

    slots_positions, _ = build_environment(style, mats, font)

    builders = {TROLL: build_troll, KNIGHT: build_knight, DUELIST: build_duelist, RANGER: build_ranger, MAGE: build_mage, PRIEST: build_priest}
    characters = []
    char_objs = []
    for key in SLOTS:
        x, floor_z, _ = slots_positions[key]
        top_z = make_base(style, mats, key, x, 0.0, floor_z)
        c = builders[key](style, mats)
        # note: builder created armature at origin already; join_and_bind moved armature to 0; set location
        c.arm.location = (x, 0.0, top_z)
        characters.append(c)
        char_objs.append(c.arm)
        char_objs.append(c.mesh_obj)
    print(f"[variant {num}] built characters in {time.time() - t0:.1f}s")

    # Lighting per style (Cycles only; Workbench uses studio lights + cavity/outline).
    if engine == "cycles":
        key_col = style["key_color"]
        fill_col = style["fill_color"]
        rim1 = style["rim1"]
        rim2 = style["rim2"]
        if num == 1:
            add_area("KEY", (-5.5, -9.0, 8.5), (0, 0, 3.0), 2200, key_col, 7.0)
            add_area("FILL", (6.5, -7.5, 4.5), (0, 0, 2.6), 1000, fill_col, 6.0)
            add_area("RIM_L", (-5.0, 2.0, 6.2), (0, 0, 3.4), 900, rim1, 5.0)
            add_area("RIM_R", (5.5, 1.8, 3.2), (0, 0, 2.5), 800, rim2, 5.0)
        elif num == 2:
            add_spot("KEY", (-4.0, -8.0, 8.0), (0, 0, 3.0), 1800, key_col, 55, 0.65, 1.2)
            add_area("FILL", (5.0, -6.5, 3.5), (0, 0, 2.5), 350, fill_col, 5.0)
            add_area("RIM_L", (-5.5, 1.5, 5.5), (0, 0, 3.6), 1600, rim1, 4.0)
            add_area("RIM_R", (5.8, 1.6, 2.8), (0, 0, 2.3), 1500, rim2, 4.0)
            add_spot("TOP", (0.0, 0.5, 9.0), (0, 0, 0.5), 800, (1.0, 0.9, 0.72), 50, 0.7, 1.5)
        elif num == 3:
            add_area("KEY", (-4.5, -8.5, 8.8), (0, 0, 3.0), 2300, key_col, 6.0)
            add_area("FILL", (5.5, -7.5, 4.0), (0, 0, 2.5), 1100, fill_col, 5.5)
            add_area("RIM_L", (5.0, 2.0, 5.8), (0, 0, 3.4), 1400, rim1, 4.0)
            add_area("RIM_R", (-5.5, 2.0, 3.0), (0, 0, 2.4), 1400, rim2, 4.0)
            add_spot("TOP", (0.0, 0.0, 9.5), (0, 0, 0.3), 700, (1.0, 0.85, 0.7), 55, 0.6, 1.5)
        elif num == 4:
            add_area("KEY", (-5.0, -8.5, 8.0), (0, 0, 3.0), 2100, key_col, 5.0)
            add_area("FILL", (6.5, -6.5, 4.0), (0, 0, 2.5), 850, fill_col, 5.0)
            add_spot("RIM_L", (-5.5, -1.0, 6.5), (0, 0, 3.5), 1700, rim1, 48, 0.7, 1.0)
            add_spot("RIM_R", (5.8, -1.2, 3.2), (0, 0, 2.4), 1700, rim2, 48, 0.7, 1.0)
            add_spot("BACK", (0, 1.8, 5.0), (0, 0, 3.2), 900, (0.7, 0.6, 1.0), 60, 0.7, 1.2)
        else:
            # comic: crisp bright key + strong colored rims
            add_area("KEY", (-4.5, -9.0, 8.0), (0, 0, 3.0), 2000, key_col, 5.0)
            add_area("FILL", (6.0, -7.0, 4.5), (0, 0, 2.6), 700, fill_col, 5.0)
            add_spot("RIM_L", (-5.8, -1.5, 6.5), (0, 0, 3.5), 1900, rim1, 50, 0.6, 1.0)
            add_spot("RIM_R", (5.8, -1.5, 3.0), (0, 0, 2.3), 1900, rim2, 50, 0.6, 1.0)
            add_spot("BACK", (0, 2.0, 4.5), (0, 0, 3.0), 700, (0.6, 0.45, 1.0), 65, 0.7, 1.5)

        # comic: Freestyle ink outline
        if style["outline"]:
            sc.render.use_freestyle = True
            vl = bpy.context.view_layer
            vl.use_freestyle = True
            fs = vl.freestyle_settings
            try:
                fs.crease_angle = math.radians(135)
            except Exception:
                pass
            lineset = fs.linesets.new("Ink")
            lineset.select_silhouette = True
            lineset.select_border = True
            lineset.select_crease = True
            lineset.select_contour = True
            lineset.select_external_contour = True
            lineset.select_material_boundary = False
            ls = lineset.linestyle
            ls.color = (0.008, 0.008, 0.012)
            ls.thickness = 2.4
            try:
                ls.thickness_position = "CENTER"
            except Exception:
                pass

    # save + export
    os.makedirs(OUT_DIR, exist_ok=True)
    base_name = f"variant_{num}_{style['id']}"
    blend_path = os.path.join(OUT_DIR, base_name + ".blend")
    glb_path = os.path.join(OUT_DIR, base_name + ".glb")
    png_path = os.path.join(OUT_DIR, base_name + ".png")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    try:
        bpy.ops.object.select_all(action="DESELECT")
        for o in char_objs:
            o.select_set(True)
        bpy.context.view_layer.objects.active = char_objs[0]
        bpy.ops.export_scene.gltf(filepath=glb_path, export_format="GLB", use_selection=True, export_animations=False, export_apply=False)
        print(f"[variant {num}] exported GLB: {glb_path}")
    except Exception as e:
        print(f"[variant {num}] GLB export failed: {e}")
    print(f"[variant {num}] setup done in {time.time() - t0:.1f}s; rendering...")
    if do_render:
        sc.render.filepath = png_path
        t1 = time.time()
        bpy.ops.render.render(write_still=True)
        print(f"[variant {num}] rendered in {time.time() - t1:.1f}s -> {png_path}")
    # save final blend (render settings included)
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    print(f"[variant {num}] total {time.time() - t0:.1f}s")
    return characters


def main():
    args = sys.argv
    if "--" in args:
        args = args[args.index("--") + 1:]
    else:
        args = []
    nums = [int(a) for a in args if a.isdigit()]
    if not nums:
        nums = [1, 2, 3, 4, 5]
    samples = 24
    render = True
    res_scale = 1.0
    engine = "workbench"
    for a in args:
        if a.startswith("samples="):
            samples = int(a.split("=")[1])
        if a == "norender":
            render = False
        if a.startswith("scale="):
            res_scale = float(a.split("=")[1])
        if a.startswith("engine="):
            engine = a.split("=")[1]
    for n in nums:
        build_variant(n, samples=samples, do_render=render, res_scale=res_scale, engine=engine)


if __name__ == "__main__":
    main()
