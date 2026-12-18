"""Translate the repository's literal tables. No Godot runtime or network required."""
from pathlib import Path
import ast, re, json, sys

root = Path(__file__).resolve().parents[1]
src = Path(sys.argv[1]) if len(sys.argv)>1 else root.parent/'game'

def table(file, key):
    text = (src/(file+'.gd')).read_text(encoding='utf-8')
    block = text.split('const '+key+' := {',1)[1].split('\n}',1)[0]
    block = re.sub(r'Vector2i\((-?\d+),\s*(-?\d+)\)', r'{"x":\1,"y":\2}',block)
    return ast.literal_eval('{'+re.sub(r'\b(true|false)\b',lambda m:m[0].title(),block)+'\n}')

base = 'scenarios/r001_apartment/'
rooms = table(base+'rooms','ROOMS')
for key,r in rooms.items():
    r['id']=key
    r['exits']=[dict(e,direction=d) for d,e in r['exits'].items()]
    for e in r['exits']:
        c=e['cell']
        if r['tiles'][c['y']][c['x']]!='D': print('check door',key,e)
data=dict(rooms=list(rooms.values()), enemies=list(table('data/enemies','ALL').values()),
          quests=list(table('data/quests_def','ALL').values()),
          clues=[dict(id=k,text=v) for k,v in table(base+'content','CLUES').items()])
print({k:len(v) for k,v in data.items()})
(root/'Assets/Resources/Apartment.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
