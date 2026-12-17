import math, random, sys, os, json
from helpers import v, fmt, S
FPS=24
W=int(os.environ.get("W",1280)); SPP=int(os.environ.get("SPP",100))
OUT=sys.argv[1]; F0=int(sys.argv[2]); F1=int(sys.argv[3])
H=1.6
# Name, Abstand, Radius, Startwinkel (Grad)
planets = [("merkur",2.4,0.22,70),("venus",3.3,0.38,250),("mitte",4.5,0.42,300),
           ("mars",5.6,0.32,115),("rechts",7.2,0.9,220),("saturn",9.2,0.65,135),("neptun",11,0.5,195)]
# Tempo: Erde schafft 1/4 Umlauf in 10 s, die anderen nach Kepler: omega ~ d^-1.5
OMEGA_ERDE = 2*math.pi*0.25/10
def omega(d): return OMEGA_ERDE*(4.5/d)**1.5
MOND_OMEGA = 2*math.pi/4.0   # Mond: 1 Runde in 4 s
def mats():
    return {
 "sonne":  {"type":"diffuseLight","emit":[14,9,3.5]},
 "boden":  {"type":"metal","albedo":[0.08,0.08,0.12],"fuzz":0.0},
 "merkur": {"type":"metal","albedo":[0.7,0.7,0.7],"fuzz":0.4},
 "venus":  {"type":"lambertian","albedo":[0.9,0.7,0.4]},
 "mitte":  {"type":"lambertian","albedo":[0.1,0.35,0.85]},
 "mond":   {"type":"dielectric","refractionIndex":1.5},
 "mars":   {"type":"lambertian","albedo":[0.8,0.25,0.1]},
 "rechts": {"type":"metal","albedo":[0.85,0.65,0.3],"fuzz":0.15},
 "saturn": {"type":"lambertian","albedo":[0.9,0.8,0.55]},
 "ring":   {"type":"dielectric","refractionIndex":1.5},
 "neptun": {"type":"metal","albedo":[0.3,0.8,0.9],"fuzz":0.05},
 "stern":  {"type":"diffuseLight","emit":[3,3,3.5]}}
def frame(f):
    t=f/FPS
    cam = {"aspectRatio":1.7777778,"imageWidth":W,"samplesPerPixel":SPP,"maxDepth":50,
       "vfov":55,"lookFrom":[0,5,10.5],"lookAt":[0,0.6,-2],"vUp":[0,1,0],
       "defocusAngle":0,"focusDist":15,"skyColor":[0.1,0.1,0.3],"skyStrength":0.0}
    objs=[{"type":"plane","point":[0,0,0],"normal":[0,1,0],"material":"boden"}, S((0,1.6,0),1.4,"sonne")]
    for name,d,r,deg in planets:
        a=math.radians(deg)+omega(d)*t
        c=(d*math.sin(a),H,d*math.cos(a)); objs.append(S(c,r,name))
        if name=="mitte":
            m=MOND_OMEGA*t
            objs.append(S((c[0]+0.75*math.cos(m),H+0.3*math.sin(m*0.5+1),c[2]+0.75*math.sin(m)),0.13,"mond"))
        if name=="saturn": sat=c
    for k in range(40):
        tt=2*math.pi*k/40; R=1.15; tilt=math.radians(22)
        x=R*math.cos(tt); z=R*math.sin(tt); y=z*math.sin(tilt); z=z*math.cos(tilt)
        objs.append(S((sat[0]+x,sat[1]+y,sat[2]+z),0.07,"ring"))
    random.seed(7)
    for k in range(30):
        th=random.uniform(-1.4,1.4); y=random.uniform(4,25)
        objs.append(S((60*math.sin(th),y,-60*math.cos(th)+random.uniform(-10,10)),round(random.uniform(0.08,0.25),2),"stern"))
    return fmt({"camera":cam,"materials":mats(),"objects":objs},
               [f"Sonnensystem-Animation, Bild {f}, t = {t:.3f} s bei {FPS} fps"])
os.makedirs(OUT,exist_ok=True)
for f in range(F0,F1):
    open(f"{OUT}/frame_{f:03d}.json","w",newline="\n").write(frame(f))
