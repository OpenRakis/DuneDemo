import json
with open(r'logs\captures\escsync2_oracle.jsonl', 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0:
            continue
        j = json.loads(line[i:])
        if 200 <= j['t'] <= 280 and j['uniq'] > 100:
            print(j['t'], j['uniq'])