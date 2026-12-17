"""Bounded Ollama loop for read-only retrieval. Only the current fixture is reachable."""
import hashlib, json, re, shlex, subprocess, sys, time
from pathlib import Path
from urllib.request import Request, urlopen

HERE = Path(__file__).resolve().parent
P = json.loads((HERE/'protocol.json').read_text())
URL = 'http://127.0.0.1:11434/api/'
digest = '7cdf5a0187d5c58cc5d369b255592f7841d1c4696d45a8c8a9489440385b22f6'
def api(path, body=None):
    request = Request(URL+path, None if body is None else json.dumps(body).encode(), {'Content-Type':'application/json'})
    with urlopen(request,timeout=150) as resp:
        return json.load(resp)

def tool(name, desc, args, required):
    return dict(type="function",function=dict(name=name,description=desc,
        parameters=dict(type="object",properties={k:dict(type=v) for k,v in args.items()},required=required)))
tools = [
    tool('list_files','List all files in the repository recursively.',{},[]),
    tool('search','Find a case-insensitive literal string in every file. Returns matching lines with paths and numbers.',dict(query="string"),['query']),
    tool('read_file','Read a repository file by relative path. Optional inclusive start_line and end_line, numbered from 1.',dict(path='string',start_line='integer',end_line='integer'),['path']),
    tool('run_command','Invoke a read-only repository command, if provided by this project. General shell access is disabled.',dict(command='string'),['command'])
]

def invoke(name, args, files, root):
    if name=='list_files':
        return '\n'.join(files)
    if name=='search':
        q=args['query'].lower()
        return '\n'.join(f'{p}:{i}:{line}' for p,content in files.items() for i,line in enumerate(content.splitlines(),1)
                         if q in line.lower()) or 'No matches.'
    if name=='read_file':
        key=args['path'].removeprefix('./')
        if key not in files: return 'File not found.'
        lines=files[key].splitlines()
        start=max(int(args.get('start_line',1)),1)
        end=int(args.get('end_line',len(lines)))
        return '\n'.join(f'{i}: {line}' for i,line in enumerate(lines,1) if start<=i<=end) or 'No lines.'
    if name=='run_command':
        parts=shlex.split(args['command'])
        if ('lookup.py' in files and len(parts)==3 and parts[0] in ('python3','python') and parts[1].removeprefix('./')=='lookup.py'
            and re.fullmatch(r'[a-zA-Z_][a-zA-Z_0-9.]{0,128}',parts[2])):
            return subprocess.check_output([sys.executable, '-IB', 'lookup.py',parts[2]], cwd=root, text=True, timeout=5).rstrip() or 'No matches.'
        return 'Unavailable repository command.'
    return 'Unknown tool.'

def session(idx,case,task,seed):
    root=HERE/'fixtures'/case
    files={p.relative_to(root).as_posix():p.read_text() for p in sorted(root.rglob('*')) if p.is_file() and not p.is_symlink()}
    guide=files.get('AGENTS.md','')
    assert bool(guide)==(case[0] in 'DE')
    messages=[dict(role='system',content=P['system']+('\n\nRepository instructions from AGENTS.md\n'+guide if guide else '')),
              dict(role='user',content=P['prompts'][task])]
    key=f'{idx:02}-{case}-{task}'
    outfile=HERE/'traces'/(key+'.json')
    rec=dict(session=key,seed=seed,model=P['model'],digest=digest,ollama=version,
             guide_chars=len(guide), system_sha256=hashlib.sha256(messages[0]['content'].encode()).hexdigest(),
             protocol_sha256=hashlib.sha256((HERE/'protocol.json').read_bytes()).hexdigest(),
             prompt_tokens=[],actions=[],answer=None)
    print(key,'starting',flush=True)
    for turn in range(P['max_rounds']):
        result=api('chat',dict(model=P['model'],options=dict(P['options'],seed=seed),stream=False,
                               messages=messages,tools=tools))
        rec['prompt_tokens'].append(result.get('prompt_eval_count'))
        msg=result['message']
        if not msg.get('tool_calls'):
            rec['answer']=msg.get('content','')
            break
        messages.append(dict(role='assistant',content='',tool_calls=msg['tool_calls']))
        for call in msg['tool_calls']:
            fn=call['function']
            args=fn['arguments']
            try:
                response=invoke(fn['name'],args,files,root)
            except (KeyError,TypeError,ValueError,AttributeError):
                response='Invalid tool arguments.'
            rec['actions'].append(dict(turn=turn+1,tool=fn['name'],arguments=args,output=response))
            messages.append(dict(role='tool',tool_name=fn['name'],content=response))
        if max([t for t in rec['prompt_tokens'] if t] or [0])>12500:
            break
    if rec['answer'] is None:
        rec['stop']='turn or input budget reached'
    with outfile.open('x') as f: json.dump(rec,f,indent=2,ensure_ascii=False)
    print(key,len(rec['actions']),'actions',len(rec['answer'] or ''),'answer chars',flush=True)

version=api('version')['version']
assert any(m['name']==P['model'] and m['digest']==digest for m in api('tags')['models'])
(HERE/'traces').mkdir(exist_ok=True)
idx=0
start=time.monotonic()
for block,order in enumerate(P['order']):
    for case in order:
        if block >= 4: case += "p"  # Follow-up blocks use parallel placement.
        idx+=1
        task=('split','discount')[block%2]
        seed=P['seeds'][(block//2)%2]
        if time.monotonic()-start>10500: raise SystemExit('time limit')
        if list((HERE/'traces').glob(f'{idx:02}-*.json')): continue
        session(idx,case,task,seed)
