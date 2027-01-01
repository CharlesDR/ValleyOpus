import sys, json, numpy as np
from PIL import Image
im = np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(int)
page = np.array([16,14,28])
bg = (np.abs(im - page).sum(axis=2) < 12)
H,W=bg.shape
prof = bg[:,12:16].mean(axis=1)
bands=[];y=0
while y<H:
    if prof[y]<0.3:
        s=y
        while y<H and prof[y]<0.3: y+=1
        if y-s>18: bands.append((s,y))
    y+=1
out=[]
for s,e in bands:
    colfrac = bg[s+2:e-2].mean(axis=0)
    cells=[];x=0
    while x<W:
        if colfrac[x]<0.5:
            a=x
            while x<W and colfrac[x]<0.5: x+=1
            if x-a>25: cells.append((a,x))
        x+=1
    out.append({"y":[s,e],"cells":cells})
    print(s,e,e-s,len(cells),[(a,b-a) for a,b in cells])
json.dump(out,open(sys.argv[2],'w'))
