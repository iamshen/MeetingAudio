"""Install optional local speech models beside Meeting.exe."""
from pathlib import Path
from urllib.request import urlopen
import os, io, zipfile
import torch
import torchaudio
from huggingface_hub import snapshot_download

os.chdir(Path(__file__).resolve().parent)
revision = "dc75ef90620157bc73cd2950614c79b4eba3ee01"
with urlopen(f"https://codeload.github.com/OpenMOSS/MOSS-TTS-Nano/zip/{revision}", timeout=180) as stream:
    archive = zipfile.ZipFile(io.BytesIO(stream.read()))
for name in ("infer_onnx.py", "onnx_tts_runtime.py", "ort_cpu_runtime.py",
             "text_normalization_pipeline.py", "tts_robust_normalizer_single_script.py",
             "moss_tts_nano/defaults.py", "LICENSE"):
    target = Path("mossrun") / name
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(archive.read(f"MOSS-TTS-Nano-{revision}/{name}"))

for repo in ("Qwen/Qwen3-TTS-12Hz-0.6B-Base", "OpenMOSS-Team/MOSS-TTS-Nano-100M-ONNX",
             "OpenMOSS-Team/MOSS-Audio-Tokenizer-Nano-ONNX"):
    dest = "qwen" if repo.startswith("Qwen/") else "ms/" + repo.split("/")[1]
    snapshot_download(repo, local_dir=dest, max_workers=3)
torch.hub.set_dir(os.path.abspath("hub"))
torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS.get_model()
