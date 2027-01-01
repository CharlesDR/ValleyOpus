"""Which cell of Charles's 2027-01-01 sheet is which Element, per style (matched by picture and position, not only
by label: the sheet repeats or garbles some labels). None = the style has no icon for it; the game keeps the
original placeholder. Cell keys are "band.index" from extract.py's contact sheets."""
import os
ORDER = [l.strip() for l in open(os.path.join(os.path.dirname(__file__), "..", "order.txt")) if l.strip()]
def rows(base, r0, r1, r2, r3, r4, r5, r6, r7):
    """r* = lists of cell indices in bands base..base+7 in ORDER sequence; None = missing."""
    seq=[]
    for k,r in enumerate([r0,r1,r2,r3,r4,r5,r6,r7]):
        seq += [None if i is None else f"{base+k}.{i}" for i in r]
    return seq
T1a=[0,1,2,3,4,5,6,8, 9,10,11,12,13,15,16,17]   # styles 2-4 row 0 (18 cells: Mercurius dup at 7, Sulphur Vivum dup at 14)
S = {
 "stardew": rows(0, [0,1,2,3,4,5,6,8, 9,10,11,12,13,14,15,16], [0,1,2,3,4,5, 6,7,8,9,10,11,14,15], list(range(12)), [0,1,2,3,4], list(range(12)), list(range(6)), list(range(4)), list(range(4))),
 "flat": rows(8, T1a, [0,1,2,3,4,5, 6,7,8,9,11,12,13,15], list(range(12)), [0,1,2,3,4], list(range(12)), list(range(6)), list(range(4)), list(range(4))),
 "painterly": rows(16, T1a, [0,1,2,3,4,5, 6,7,8,9,10,12,13,15], list(range(12)), [0,1,2,3,4], list(range(12)), list(range(6)), list(range(4)), list(range(4))),
}
# Style 4: row 0 has Aether twice (7, 8) and no Mercurius duplicate; no Anima/MercPhil/Tenebrae/Mors row
s4 = [f"24.{i}" for i in [0,1,2,3,4,5,6,8, 9,10,11,12,13,15,16,17]]
s4 += [f"25.{i}" for i in [0,1,2,3,4,5, 6,7,8,9,10,12,13,15]]
s4 += [f"26.{i}" for i in range(12)] + [None, None]          # Anima, MercuriusPhilosophorum missing
s4 += [None, None, "26.12"]                                    # Tenebrae, Mors missing; Perditio
s4 += [f"27.{i}" for i in range(12)] + [f"28.{i}" for i in range(6)]
s4 += [None, "29.1", None, None]                              # Stannum, Plumbum, CaputMortuum, Smaltum
s4 += ["29.0", None, "29.2", "29.3"]                          # PrimaMateria (doubtful), Alkahest missing, Azoth, Lapis
S["bold"]=s4
for k,v in S.items(): assert len(v)==73,(k,len(v))
