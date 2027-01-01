# Cutting the Element icon styles

One-off tools that cut Charles's 2027-01-01 four-style sheet (a scaled picture with labels) into the 16x16 sheets
one folder up. Run from this folder with the sheet saved as `sheet.png` somewhere outside the repo:

    python3 -I grid.py SHEET /tmp/grid.json
    FORCEH='[[7,3,0.4],[15,3,0.4],[20,11,0.4],[23,3,0.4],[29,3,-0.5]]' python3 -I extract.py SHEET /tmp/grid.json /tmp/ex '[[0,1],[7,0],[8,7],[17,1]]' '{"3,1":9,"11,1":9,"19,1":9}'
    python3 -I cut.py SHEET /tmp/ex/cells.json ..

`grid.py` finds the cell rows and columns; `extract.py` finds each icon above its label and writes contact sheets
(`/tmp/ex/bandNN.png`) to check by eye; the extra arguments split four cells the grid merged, treat the Terra Viva
and Lapis Philosophorum cells as icon-left, and lift the cut above two-line labels. `mapping.py` says which cell is
which Element in each style; `cut.py` shrinks each icon to 16x16 (hard alpha, specks removed) and writes
`<style>.png`: 73 icons in `order.txt` order, 16 per row, transparent where a style has none.
A new sheet with a different layout needs a new `mapping.py`.
