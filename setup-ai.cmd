@echo off
cd /d "%~dp0"
if not exist engine\Scripts\python.exe (
 py -3.13 -m venv engine || goto fail
)
set "PY=engine\Scripts\python.exe"
%PY% -m pip install torch==2.8.0 torchaudio==2.8.0 qwen-tts==0.1.1 transformers==4.57.3 numpy==2.2.6 onnxruntime==1.24.4 sentencepiece==0.2.3 scipy soundfile huggingface-hub || goto fail
%PY% setup.py || goto fail
echo AI components ready.
pause
exit /b 0
:fail
echo Installation failed. Check Python 3.13, free disk space and network.
pause
exit /b 1
