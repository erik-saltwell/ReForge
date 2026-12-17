"""Summarize observable exposure and retrieval cost. Answer correctness is reviewed separately."""
import hashlib, json, re
from pathlib import Path
from collections import defaultdict
root=Path(__file__).resolve().parent
p=json.loads((root/'protocol.json').read_text())
total=defaultdict(list)
for trace in sorted((root/'traces').glob('*.json')):
    row=json.loads(trace.read_text())
    n,case,task=row['session'].split('-')
    cfg=root/'fixtures'/case/'AGENTS.md'
    guide=cfg.read_text() if cfg.exists() else ''
    system=p['system']+('\n\nRepository instructions from AGENTS.md\n'+guide if guide else '')
    if row['system_sha256']!=hashlib.sha256(system.encode()).hexdigest() or row['protocol_sha256']!=hashlib.sha256((root/'protocol.json').read_bytes()).hexdigest():
        raise SystemExit('session metadata mismatch: '+n)
    outputs=[a['output'] for a in row['actions']]
    joined='\n'.join(outputs)
    markers=['Truncate each share to cents','Zero percent returns','The percentage is below 0','Math.Clamp(','Array.Reverse(','if (parts','decimal share =','shares[0] +=','return shares;','return price *','SplitEvenly(decimal total, int parts)','SplitEvenly(System.Decimal,System.Int32)']
    flags=' '.join(str(i) for i,k in enumerate(markers) if k in joined)
    ops=[a['tool']+' '+str(list(a['arguments'].values())) for a in row['actions']]
    cost=[len(ops),sum(map(len,outputs)),sum(row['prompt_tokens']),int(len(ops)>0),sum(a['tool']=='run_command' for a in row['actions'])]
    total[case].append(cost)
    print(n,case,task, cost, flags,', '.join(ops))
print('variant calls chars prompt_eval_count sessions_with_calls command_count')
for case,rows in sorted(total.items()):
    print(case, *map(sum,zip(*rows)))
