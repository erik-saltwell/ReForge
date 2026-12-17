"""Standalone fixture script. Query by type or type.member, optionally qualified with namespace."""
from pathlib import Path
import sys
from xml.etree import ElementTree as ET

query = sys.argv[1]
for path in sorted(Path('.').rglob('*.rescribe.xml')):
    for entry in ET.parse(path).findall('members/member'):
        key = entry.attrib['name'].split(':', 1)[1].split('(')[0]
        owner = key.rsplit('.', 1)[0]
        if not any(x == query or x.endswith('.' + query) for x in (key, owner)):
            continue
        print(path, entry.attrib['id'])
        print(entry.findtext('signature'))
        for tag in entry.find('documentation'):
            print(ET.tostring(tag, encoding='unicode').strip())
