import sys, json, os, numpy as np
from PIL import Image, ImageDraw
src = Image.open(sys.argv[1]).convert('RGB'); A = np.asarray(src).astype(int)
grid = json.load(open(sys.argv[2])); outdir = sys.argv[3]; os.makedirs(outdir, exist_ok=True)
SPLIT = set(tuple(x) for x in json.loads(sys.argv[4])) if len(sys.argv)>4 else set()
cells=[]
OVR={tuple(map(int,k.split(','))):v for k,v in json.loads(sys.argv[5]).items()} if len(sys.argv)>5 else {}
for b,band in enumerate(grid):
    y0,y1 = band["y"]; i=0
    for (x0,x1) in band["cells"]:
        if (b,i) in SPLIT:
            m=(x0+x1)//2; parts=[(x0,m),(m,x1)]
        else: parts=[(x0,x1)]
        for p in parts:
            cells.append((b,len([c for c in cells if c[0]==b]),p[0],p[1],y0,y1))
        i+=1
LT={}
TXT=(A.min(axis=2)>120)&((A.max(axis=2)-A.min(axis=2))<40)
for (b,i,x0,x1,y0,y1) in cells:
    pass
bandtop={}
for b,band in enumerate(grid):
    y0,y1=band["y"]; xs0=band["cells"][0][0]; xs1=band["cells"][-1][1]
    prof=TXT[y0:y1, xs0:xs1].sum(axis=1)
    r=len(prof)-1
    while r>0 and prof[r]<6: r-=1
    while r>1 and (prof[r-1]>=3 or prof[r-2]>=3): r-=1
    bandtop[b]=y0+r
    print("band",b,"label top",r,"of",y1-y0)
for (b,i,x0,x1,y0,y1) in cells: LT[(x0,y0)]=bandtop[b] - (OVR.get((b,i),0))
import os as _o
FH=json.loads(_o.environ.get('FORCEH','[]'))
FORCEH={(c[2],c[4]):f[2] for c in cells for f in FH if [c[0],c[1]]==f[:2]}
def comps(m):
    from collections import deque
    H,W=m.shape; lab=np.zeros((H,W),int); out=[]; n=0
    for y in range(H):
        for x in range(W):
            if m[y,x] and not lab[y,x]:
                n+=1; q=deque([(y,x)]); lab[y,x]=n; pts=[]
                while q:
                    cy,cx=q.popleft(); pts.append((cy,cx))
                    for dy in (-1,0,1):
                        for dx in (-1,0,1):
                            ny,nx=cy+dy,cx+dx
                            if 0<=ny<H and 0<=nx<W and m[ny,nx] and not lab[ny,nx]:
                                lab[ny,nx]=n; q.append((ny,nx))
                ys=[p[0] for p in pts]; xs=[p[1] for p in pts]
                out.append([len(pts),min(xs),min(ys),max(xs)+1,max(ys)+1])
    return out
def icon_box(x0,x1,y0,y1):
    c = A[y0:y1, x0:x1]
    border = np.concatenate([c[1,:],c[-2,:],c[:,1],c[:,-2]])
    bgc = np.median(border,axis=0)
    fg = np.abs(c-bgc).sum(axis=2) > 36
    fg[:2,:]=fg[-2:,:]=False; fg[:,:2]=fg[:,-2:]=False
    w=x1-x0; h=y1-y0
    if (x0,y0) in FORCEH or (w > 90 and TXT[y0:y1, x0:x0+int(w*0.3)].sum() < 3):
        top=0; f=FORCEH.get((x0,y0),1.0); sub=fg[:, :int(w*abs(f))]
        if f<0: sub=sub[:LT[(x0,y0)]-y0-1]
    else:
        top=2; sub=fg[2:max(LT[(x0,y0)]-y0-1,3)]
    cs=sorted(comps(sub),reverse=True)
    n,bx0,by0,bx1,by1=cs[0]
    changed=True
    while changed:
        changed=False
        for cc in cs[1:]:
            if cc[0]>=3 and cc[1]<=bx1+3 and cc[3]>=bx0-3 and cc[2]<=by1+3 and cc[4]>=by0-3 and not (cc[1]>=bx0 and cc[3]<=bx1 and cc[2]>=by0 and cc[4]<=by1):
                bx0,by0,bx1,by1=min(bx0,cc[1]),min(by0,cc[2]),max(bx1,cc[3]),max(by1,cc[4]); changed=True
    return (x0+bx0, y0+top+by0, x0+bx1, y0+top+by1), bgc
res=[]
for (b,i,x0,x1,y0,y1) in cells:
    try: box,bgc = icon_box(x0,x1,y0,y1)
    except Exception as ex: box,bgc=None,None
    res.append({"band":b,"i":i,"cell":[x0,y0,x1,y1],"icon":[int(v) for v in box] if box else None,"bg":[float(v) for v in bgc] if bgc is not None else None})
json.dump(res,open(os.path.join(outdir,'cells.json'),'w'))
# contact sheet per band range: cell crop x3 with index label
S=3
for b in sorted(set(r["band"] for r in res)):
    rs=[r for r in res if r["band"]==b]
    W=sum((r["cell"][2]-r["cell"][0])*S+6 for r in rs); H=(max(r["cell"][3]-r["cell"][1] for r in rs))*S+16
    sheet=Image.new('RGB',(W,H),(60,0,60)); d=ImageDraw.Draw(sheet); x=0
    for r in rs:
        x0,y0,x1,y1=r["cell"]; crop=src.crop((x0,y0,x1,y1))
        if r["icon"]:
            dd=ImageDraw.Draw(crop); a,bq,c,e=r["icon"]; dd.rectangle((a-x0-1,bq-y0-1,c-x0,e-y0),outline=(0,255,0))
        sheet.paste(crop.resize(((x1-x0)*S,(y1-y0)*S),Image.NEAREST),(x,16)); d.text((x+2,2),f"{b}.{r['i']}",fill=(255,255,0)); x+=(x1-x0)*S+6
    sheet.save(os.path.join(outdir,f'band{b:02d}.png'))
print(len(res))
