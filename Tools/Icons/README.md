# 3D icons
`icon3d.html` draws the icons with three.js from the KayKit and Quaternius models; `shot.py icon3d.html out.png <folder>` renders it from a local web server on port 8123 and saves each icon. The models are not in this repo.

`paths.html` draws the two paths of each skill (silver frame, names `p_<skill>_a` and `p_<skill>_b`). Mage and Warlock so far.

`newcomers.py <build folder> <out folder>` paints everything for the Druid, the Monk, the Engineer and the Bard (skills, fusions, paths, talents, items). It takes the brushes of `misc.html` and `gear.html` and the shapes of `../Models/bake_heroes.html`; the pictures themselves are described in `newcomers.js` and `newcomers_gear.js`.
