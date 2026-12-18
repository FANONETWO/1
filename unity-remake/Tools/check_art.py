"""Rebuild in isolation. Verify exact resource inventory and file contents."""
from pathlib import Path
from tempfile import TemporaryDirectory
import shutil, subprocess, sys, hashlib
base=Path(__file__).resolve().parents[1]
def inventory(root):
    return {p.relative_to(root).as_posix():hashlib.sha256(p.read_bytes()).hexdigest()
            for p in root.rglob('*') if p.suffix.lower() in {'.png','.jpeg','.jpg','.psd','.tga','.webp'}}
with TemporaryDirectory() as path:
    local=Path(path)/'Tools'
    local.mkdir()
    (local.parent/'Assets/Resources').mkdir(parents=True)
    shutil.copy(base/'Assets/Resources/Apartment.json',local.parent/'Assets/Resources')
    for f in ['artkit','night','front','figures','ledger','interiors','terminal']:
        target=local/(f+'.py')
        shutil.copyfile(base/'Tools'/target.name,target)
        if f!='artkit': subprocess.run([sys.executable,'-B',str(target)],check=True)
    expected=inventory(local.parent/'Assets')
    actual=inventory(base/'Assets')
    bad=sorted(k for k in expected.keys() | actual.keys() if expected.get(k)!=actual.get(k))
    if bad: raise SystemExit('Check art: '+str(bad))
    print('PASS',len(actual),'textures reproduced from geometry')


