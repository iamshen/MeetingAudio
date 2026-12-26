import os,sys,subprocess
from pathlib import Path
src,out,sep=sys.argv[1:]
out=Path(out)
log=open(out/'run.log','w',encoding='utf8',buffering=1)
sys.stdout=sys.stderr=log
os.environ.update(HF_HUB_OFFLINE='1',TRANSFORMERS_OFFLINE='1',OMP_NUM_THREADS='6',MKL_NUM_THREADS='6',PYTHONUTF8='1')
import numpy as np,torch,soundfile as sf,torchaudio
from scipy.signal import resample_poly
import math,gc
lab=Path(sys.executable).parents[2]
torch.set_num_threads(6)
torch.hub.set_dir(os.path.abspath('hub'))
def rate(x,s,t=24000):
 g=math.gcd(s,t)
 return resample_poly(x,t//g,s//g,axis=0)
def save(n,x):
 x=np.squeeze(x)
 assert np.isfinite(x).all() and np.max(abs(x))>.0001
 sf.write(out/n,x*.89/np.max(abs(x)),24000)
with sf.SoundFile(src) as f:
 s=f.samplerate
 x=f.read(12*s,dtype='float32',always_2d=True)
if sep=='1':
 print('separating')
 m=torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS.get_model().eval()
 z=torch.from_numpy(rate(x,s,44100).T.copy())[:2].expand(2,-1)
 with torch.inference_mode():
  x=m(z[None])[0,m.sources.index('vocals')].mean(0).numpy()
 s=44100
 del m
else:x=x.mean(1)
save('01-reference.wav',rate(x,s))
def moss(ref,name):
 subprocess.run([sys.executable,lab/'mossrun/infer_onnx.py','--model-dir',lab/'ms/MOSS-TTS-Nano-100M-ONNX','--prompt-audio-path',out/ref,'--text-file',out/'text.txt','--output-audio-path',out/name,'--cpu-threads','6','--disable-normalize-tts-text','--disable-wetext-processing','--seed','178','--max-new-frames','650'],stdout=log,stderr=log,check=True)
moss('01-reference.wav','03-MOSS-original.wav')
print('Qwen')
from qwen_tts import Qwen3TTSModel
q=Qwen3TTSModel.from_pretrained('qwen',device_map='cpu',dtype=torch.float32,attn_implementation='sdpa',local_files_only=True)
a,s=q.generate_voice_clone(text=(out/'text.txt').read_text(encoding='utf-8-sig'),language='Chinese',ref_audio=str(out/'01-reference.wav'),x_vector_only_mode=True,max_new_tokens=650)
save('02-Qwen.wav',rate(a[0],s))
del q
gc.collect()
moss('02-Qwen.wav','04-MOSS-Qwen.wav')
parts=[]
for p in sorted(out.glob('0*.wav')):
 x,s=sf.read(p,always_2d=True)
 x=rate(x.mean(1),s)
 parts.extend([x/max(.001,np.max(abs(x))),np.zeros(24000)])
save('all.wav',np.concatenate(parts))
print('done')
