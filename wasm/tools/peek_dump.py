import json
d = r'A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89'
for name in ('spice86dumpExecutionFlow.json', 'spice86dumpCfgBlocks.json', 'spice86dumpCfgPartitions.json'):
    with open(d + '\\' + name) as f:
        r = json.load(f)
    print('==', name, type(r).__name__)
    if isinstance(r, dict):
        print('  keys:', list(r.keys())[:15])
        for k, v in list(r.items())[:3]:
            print(f'   {k}: {str(v)[:200]}')
    elif isinstance(r, list):
        print('  len:', len(r))
        for item in r[:3]:
            print('   ', str(item)[:250])