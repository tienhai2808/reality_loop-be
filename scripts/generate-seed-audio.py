#!/usr/bin/env python3
"""Generate missing audio offline. Preserve released human recordings and their mappings.
Requires Open JTalk + NIT ATR503 M001/NAIST dictionary, eSpeak NG and FFmpeg.
Input comes from tools/ExportSeedCatalog, not from a database or an external TTS API.
"""
import argparse,concurrent.futures,hashlib,json,subprocess,tempfile,unicodedata
from pathlib import Path
from seed_audio_metadata import attributed_mp3
ROOT=Path(__file__).resolve().parents[1]
def run(command,**kwargs):
    result=subprocess.run(command,stdout=subprocess.PIPE,stderr=subprocess.PIPE,check=False,**kwargs)
    if result.returncode:raise RuntimeError(result.stderr.decode('utf-8',errors='replace')[-3000:])
    return result.stdout
def kana(text):return ''.join(chr(ord(c)-0x60) if '\u30a1'<=c<='\u30f6' else c for c in unicodedata.normalize('NFC',text))
def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('catalog',type=Path)
    parser.add_argument('--workers',type=int,default=2)
    parser.add_argument('--dictionary',default='/var/lib/mecab/dic/open-jtalk/naist-jdic')
    parser.add_argument('--voice',default='/usr/share/hts-voice/nitech-jp-atr503-m001/nitech_jp_atr503_m001.htsvoice')
    args=parser.parse_args()
    if args.workers<1 or args.workers>4:parser.error('workers must be 1–4')
    catalog=json.loads(args.catalog.read_text())
    for language,folder in [('ja','Japanese'),('de','German')]:
        path=ROOT/f'src/Infrastructure/Persistence/Seeding/{folder}/Audio/manifest.json'
        manifest=json.loads(path.read_text())
        released=[e for e in manifest['entries'] if e.get('sourceKind','recording')=='recording']
        reading_ids={int(i) for e in released for i in e['readingIds']}
        example_ids={int(i) for e in released for i in e['exampleIds']}
        vocabulary_ids={int(i) for e in released for i in e.get('vocabularyIds',[])}
        groups={}
        def target(text,field,identity):
            text=unicodedata.normalize('NFC',text)
            group=groups.setdefault(text,dict(spokenText=text,readingIds=[],exampleIds=[],vocabularyIds=[]))
            group[field].append(identity)
        for row in catalog['readings']:
            if row['language']==language and row['id'] not in reading_ids:target(kana(row['text']) if language=='ja' else row['text'],'readingIds',row['id'])
        for row in catalog['examples']:
            if row['language']==language and row['id'] not in example_ids:target(row['text'],'exampleIds',row['id'])
        for row in catalog['vocabulary']:
            if row['language']==language and row['id'] not in vocabulary_ids:target(row['reading'] or row['term'],'vocabularyIds',row['id'])
        assets=path.parent/'Assets';assets.mkdir(exist_ok=True)
        def synthesize(group):
            text=group['spokenText']; text_hash=hashlib.sha256(text.encode()).hexdigest()[:16]
            filename='synthetic-'+text_hash+'.mp3'; destination=assets/filename
            if not destination.exists():
                with tempfile.TemporaryDirectory(prefix='realityloop-audio-') as temp:
                    wav=Path(temp)/'speech.wav'; mp3=Path(temp)/'speech.mp3'
                    if language=='ja':
                        run(['open_jtalk','-x',args.dictionary,'-m',args.voice,'-r','0.90','-ow',str(wav)],input=text.encode())
                    else:run(['espeak-ng','-v','de','-s','145','-w',str(wav),'--stdin'],input=text.encode())
                    run(['ffmpeg','-v','error','-y','-i',str(wav),'-map_metadata','-1','-ac','1','-ar','24000','-c:a','libmp3lame','-b:a','64k','-threads','1','-write_xing','0','-fflags','+bitexact','-flags:a','+bitexact','-id3v2_version','3',str(mp3)])
                    # Decode all generated samples and reject silence/truncation before publishing the manifest.
                    pcm=run(['ffmpeg','-v','error','-i',str(mp3),'-f','s16le','-acodec','pcm_s16le','-'])
                    if len(pcm)<2400 or len(pcm)>24000*2*60:raise ValueError('Unexpected duration: '+text)
                    if not any(pcm):raise ValueError('Silent sample: '+text)
                    destination.write_bytes(mp3.read_bytes())
            content=destination.read_bytes(); sha=hashlib.sha256(content).hexdigest()
            if not 128<=len(content)<=1048576:raise ValueError('Invalid audio length')
            entry = dict(**group,fileName=filename,objectKey=f'foundation/{language}/synthetic-{text_hash}-{sha[:16]}.mp3',sha256=sha,bytes=len(content),contentType='audio/mpeg',sourceKind='synthetic',
                sourcePage='https://open-jtalk.sourceforge.net/' if language=='ja' else 'https://github.com/espeak-ng/espeak-ng',
                author='HTS Working Group; Nagoya Institute of Technology; Tokyo Institute of Technology; RealityLoop' if language=='ja' else 'eSpeak NG contributors; RealityLoop',
                license='CC-BY-3.0' if language=='ja' else 'CC0-1.0 (RealityLoop-generated audio; engine GPL-3.0-or-later)',
                licenseUrl='https://creativecommons.org/licenses/by/3.0/' if language=='ja' else 'https://creativecommons.org/publicdomain/zero/1.0/',
                engine='Open JTalk 1.10; Ubuntu package 1.11-5build1; NIT ATR503 M001 1.05; rate 0.90' if language=='ja' else 'eSpeak NG 1.52.0; de; 145 words/minute',
                modifications='Offline speech synthesis from the exact mapped text; mono 24 kHz MP3 at 64 kbit/s. Not a human recording.')
            content=attributed_mp3(content,entry['spokenText'],entry['author'],entry['license'],entry['licenseUrl'],entry['sourcePage'],entry['engine'])
            destination.write_bytes(content)
            sha=hashlib.sha256(content).hexdigest()
            entry.update(sha256=sha,bytes=len(content),objectKey=f'foundation/{language}/synthetic-{text_hash}-{sha[:16]}.mp3',
                modifications='Offline synthesis from exact mapped text; mono 24 kHz MP3 at 64 kbit/s; attribution and synthetic-source ID3 tags added without changing MPEG frames. Not a human recording.')
            return entry
        generated=[]
        with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as pool:
            for index,entry in enumerate(pool.map(synthesize,sorted(groups.values(),key=lambda g:g['spokenText'])),1):
                generated.append(entry)
                if index%100==0:print(language,index,'/',len(groups),flush=True)
        manifest['bundle']='realityloop-'+language+'-complete-audio-v3'
        manifest['entries']=released+sorted(generated,key=lambda e:e['fileName'])
        manifest['expectedRecordings']=len(manifest['entries'])
        temporary=path.with_suffix('.json.tmp');temporary.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');temporary.replace(path)
        print(language,'complete:',len(released),'human recordings,',len(generated),'synthetic files,',sum(e['bytes'] for e in manifest['entries']),'bytes',flush=True)
if __name__=='__main__':main()
