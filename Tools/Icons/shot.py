import sys,asyncio
from playwright.sync_api import sync_playwright
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist'])
    g=b.new_page(viewport={'width':1500,'height':1330}); g.on('console',lambda m:print(m.text[:900])); g.on('pageerror',lambda e:(print('ERR',e,(e.stack or '')[:600],flush=True),__import__('os')._exit(1)))
    g.goto('http://localhost:8123/'+sys.argv[1]); g.wait_for_function("document.title.startsWith('ok')",timeout=400000); print(g.title()); g.screenshot(path=sys.argv[2])
    if len(sys.argv)>3:
        import base64,os
        os.makedirs(sys.argv[3],exist_ok=True)
        for k,v in g.evaluate('window.OUT').items(): open(f'{sys.argv[3]}/{k}.png','wb').write(base64.b64decode(v))
