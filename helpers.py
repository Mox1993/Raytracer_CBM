import json, math, random
def v(*a): return [round(x,3) for x in a]
def fmt(scene, header):
    cam = json.dumps(scene["camera"])
    lines = ["{"] + ["  // "+h for h in header]
    lines.append('  "camera": {')
    items = list(scene["camera"].items())
    for i,(k,val) in enumerate(items):
        lines.append(f'    "{k}": {json.dumps(val)}' + ("," if i<len(items)-1 else ""))
    lines.append("  },")
    lines.append('  "materials": {')
    mats = list(scene["materials"].items())
    w = max(len(k) for k,_ in mats)+3
    for i,(k,m) in enumerate(mats):
        c = m.pop("_c", None)
        s = f'    {(chr(34)+k+chr(34)+":").ljust(w)} {json.dumps(m)}' + ("," if i<len(mats)-1 else "")
        if c: s += "  // "+c
        lines.append(s)
    lines.append("  },")
    lines.append('  "objects": [')
    objs = scene["objects"]
    for i,o in enumerate(objs):
        if isinstance(o,str):
            lines.append("    // "+o); continue
        rest = [x for x in objs[i+1:] if not isinstance(x,str)]
        lines.append("    "+json.dumps(o)+("," if rest else ""))
    lines.append("  ]")
    lines.append("}")
    return "\n".join(lines)+"\n"
def S(c,r,m): return {"type":"sphere","center":v(*c),"radius":r,"material":m}

