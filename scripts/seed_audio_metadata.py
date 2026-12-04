"""Portable provenance tags for generated MP3s; MPEG audio frames remain unchanged."""

def _syncsafe(value):
    return bytes([(value >> 21) & 127, (value >> 14) & 127, (value >> 7) & 127, value & 127])

def audio_frames(raw):
    if not raw.startswith(b'ID3'):
        return raw
    size = sum((raw[6 + i] & 127) << (21 - i * 7) for i in range(4))
    return raw[10 + size:]

def attributed_mp3(raw, text, author, license_name, license_url, source, engine):
    fields = {
        'TIT2': 'Synthetic speech: ' + text,
        'TPE1': author,
        'TCOP': license_name + ' | ' + license_url + ' | Source: ' + source,
        'TENC': 'RealityLoop offline seed; ' + engine,
        'TXXX': 'source-kind\0synthetic'
    }
    body = b''
    for frame, value in fields.items():
        payload = b'\x01' + value.encode('utf-16')
        body += frame.encode('ascii') + len(payload).to_bytes(4, 'big') + b'\0\0' + payload
    return b'ID3\x03\0\0' + _syncsafe(len(body)) + body + audio_frames(raw)
