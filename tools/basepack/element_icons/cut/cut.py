"""Cut each style's icons to 16x16 RGBA, write per-style 73-icon sheets (doc 03a order, 16 per row) + a preview."""
import sys, json, os, numpy as np
sys.path.insert(0, os.path.dirname(__file__))
from PIL import Image, ImageDraw
import mapping
src = Image.open(sys.argv[1]).convert('RGB'); A=np.asarray(src).astype(int)
cells = {f"{c['band']}.{c['i']}": c for c in json.load(open(sys.argv[2]))}
out = sys.argv[3]; os.makedirs(out, exist_ok=True)
def cut(key):
    c = cells[key]; x0,y0,x1,y1 = c["icon"]; bg=np.array(c["bg"])
    x0-=1;y0-=1;x1+=1;y1+=1
    crop = A[y0:y1, x0:x1]
    d = np.abs(crop-bg).sum(axis=2)
    alpha = np.clip((d-22)*255/30, 0, 255)
    h,w = alpha.shape; side=max(h,w)
    rgba = np.zeros((side,side,4)); oy=(side-h)//2; ox=(side-w)//2
    rgba[oy:oy+h, ox:ox+w, :3] = crop*(alpha[...,None]/255); rgba[oy:oy+h, ox:ox+w, 3]=alpha
    im = Image.fromarray(rgba.astype('uint8'),'RGBA')
    n = 16 if side > 16 else side
    # premultiplied downscale then un-premultiply
    small = np.asarray(im.resize((n,n), Image.BOX)).astype(float)
    a = small[...,3:4]; rgb = np.where(a>0, small[...,:3]*255/np.maximum(a,1), 0)
    a = np.where(a>=110, 255, 0)
    # drop specks: opaque pixels with fewer than 2 opaque 8-neighbours
    m = a[...,0] > 0; p = np.pad(m,1)
    nb = sum(p[1+dy:1+dy+m.shape[0], 1+dx:1+dx+m.shape[1]] for dy in (-1,0,1) for dx in (-1,0,1) if dy or dx)
    a[(m & (nb < 2))] = 0
    res = np.concatenate([np.clip(rgb,0,255), a], axis=2).astype('uint8')
    tile = Image.new('RGBA',(16,16),(0,0,0,0)); t=Image.fromarray(res,'RGBA')
    tile.paste(t,((16-n)//2,(16-n)//2))
    return tile
prev = Image.new('RGBA',(len(mapping.S)*(16*5+10)+150, 73*0+10),(0,0,0,0))
report={}
for s,seq in mapping.S.items():
    sheet=Image.new('RGBA',(16*16,16*5),(0,0,0,0)); got=[]
    for idx,key in enumerate(seq):
        if key is None: continue
        sheet.paste(cut(key),((idx%16)*16,(idx//16)*16)); got.append(mapping.ORDER[idx])
    sheet.save(os.path.join(out,f"{s}.png"))
    report[s]=[e for e in mapping.ORDER if e not in got]
print(report)
