# -*- coding: utf-8 -*-
"""Добавляет тексты модуля в таблицу TextLocalization (Unity Localization) и пишет CSV для озвучки.
Повторный запуск безопасен: уже существующие ключи пропускаются.
Запуск из корня проекта при закрытом Unity:  python3 Docs/PO7/add_texts_to_localization.py
"""
import csv, json, os, re, sys
sys.path.insert(0, os.path.dirname(__file__))
from module1_texts import TEXTS

ROOT = 'Assets/Project/Localization/TextLocalization'
SHARED = f'{ROOT}/TextLocalization Shared Data.asset'
TABLES = {'ru-RU': f'{ROOT}/TextLocalization_ru-RU.asset',
          'kk-KZ': f'{ROOT}/TextLocalization_kk-KZ.asset',
          'en-US': f'{ROOT}/TextLocalization_en-US.asset'}
ID_BASE = 29_000_000_000_000_000  # выше всех ID, сгенерированных Unity в проекте

def q(s):  # YAML double-quoted, как пишет сам Unity (\uXXXX)
    return json.dumps(s, ensure_ascii=True)

shared = open(SHARED, encoding='utf-8').read()
existing_keys = dict((k, int(i)) for i, k in re.findall(r'- m_Id: (\d+)\n    m_Key: (.+)', shared))
used_ids = set(int(i) for i in re.findall(r'm_Id: (\d+)', shared))
next_id = max([ID_BASE] + [i + 1 for i in used_ids if i >= ID_BASE])

new = []
for key, kind, ru, kk, en in TEXTS:
    if key in existing_keys:
        continue
    new.append((next_id, key, {'ru-RU': ru, 'kk-KZ': kk, 'en-US': en}))
    next_id += 1

if new:
    anchor = '  m_Metadata:\n    m_Items: []\n  m_KeyGenerator:'
    assert shared.count(anchor) == 1, 'Shared Data: не найдено место вставки'
    block = ''.join(f'  - m_Id: {i}\n    m_Key: {k}\n    m_Metadata:\n      m_Items: []\n' for i, k, _ in new)
    open(SHARED, 'w', encoding='utf-8').write(shared.replace(anchor, block + anchor))

    for loc, path in TABLES.items():
        t = open(path, encoding='utf-8').read()
        anchor = '\n  references:\n'
        pos = t.rfind(anchor)
        assert pos > 0, f'{path}: не найдено место вставки'
        block = ''.join(f'\n  - m_Id: {i}\n    m_Localized: {q(v[loc])}\n    m_Metadata:\n      m_Items: []' for i, _, v in new)
        open(path, 'w', encoding='utf-8').write(t[:pos] + block + t[pos:])

print(f'Добавлено ключей: {len(new)}, уже было: {len(TEXTS) - len(new)}')

with open('Docs/PO7/module1_voiceover.csv', 'w', encoding='utf-8-sig', newline='') as f:
    w = csv.writer(f)
    w.writerow(['Key', 'Type', 'ru-RU', 'kk-KZ', 'en-US', 'ru-RU_Audio', 'kk-KZ_Audio', 'en-US_Audio'])
    for key, kind, ru, kk, en in TEXTS:
        w.writerow([key, kind, ru, kk, en, '', '', ''])
print('CSV для озвучки: Docs/PO7/module1_voiceover.csv')
