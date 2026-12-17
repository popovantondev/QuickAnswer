# Quick Answer: download the optional LOCAL models (work without internet, on this PC).
# Nothing is installed: portable llama.cpp + model files go to companion\local\ next to this script.
# Every file is checked by SHA-256; a wrong file is deleted.
#   powershell -ExecutionPolicy Bypass -File get-local-models.ps1
param([string[]]$Models = @('qwen'))
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot 'local'

# llama.cpp (MIT, ggml-org) - Vulkan build: uses any GPU incl. Intel/AMD integrated, falls back to CPU.
$llama = @{ url='https://github.com/ggml-org/llama.cpp/releases/download/b13412/llama-b13412-bin-win-vulkan-x64.zip';
            sha='20351ab621622250a772884bd3d160818126b6066f291d1e34183f85267868cc' }
# Model (Apache-2.0): main GGUF + vision projector (mmproj) so screenshots work.
# Gemma 4 E4B was tried and dropped: 90-170 s per answer on a laptop CPU, no better than Qwen.
$catalog = @{
  qwen = @(
    @{ url='https://huggingface.co/Qwen/Qwen3-VL-4B-Instruct-GGUF/resolve/main/Qwen3VL-4B-Instruct-Q4_K_M.gguf';
       sha='66358cb18bb6b3b1b6675aa412c7a88ef01d228f481184d13668e5201c730a0a' },
    @{ url='https://huggingface.co/Qwen/Qwen3-VL-4B-Instruct-GGUF/resolve/main/mmproj-Qwen3VL-4B-Instruct-Q8_0.gguf';
       sha='30ba2c7dd3127a4561b6cba9d13d0f711c91bdb38742e2f56d73c8cb596bd06d' })
}

function Get-Checked([string]$url, [string]$sha, [string]$dest) {
  if ((Test-Path $dest) -and ((Get-FileHash $dest -Algorithm SHA256).Hash.ToLower() -eq $sha)) {
    Write-Host "  already here: $(Split-Path $dest -Leaf)"; return }
  New-Item -ItemType Directory -Force (Split-Path $dest) | Out-Null
  Write-Host "  downloading: $(Split-Path $dest -Leaf)"
  & curl.exe -L --fail --retry 3 -C - -o "$dest.part" $url
  if ($LASTEXITCODE -ne 0) { throw "Download failed: $url" }
  if ((Get-FileHash "$dest.part" -Algorithm SHA256).Hash.ToLower() -ne $sha) {
    Remove-Item "$dest.part"; throw "Checksum mismatch, file deleted: $url" }
  Move-Item "$dest.part" $dest -Force
}

Write-Host 'llama.cpp (runner):'
if (-not (Test-Path (Join-Path $root 'bin\llama-server.exe'))) {
  $zip = Join-Path $root '_dl\llama.zip'
  Get-Checked $llama.url $llama.sha $zip
  Expand-Archive $zip (Join-Path $root 'bin') -Force
  Remove-Item $zip
} else { Write-Host '  already here' }

foreach ($m in $Models) {
  if (-not $catalog.ContainsKey($m)) { throw "Unknown model '$m' (use: qwen)" }
  Write-Host "Model ${m}:"
  foreach ($f in $catalog[$m]) { Get-Checked $f.url $f.sha (Join-Path $root "models\$m\$(Split-Path $f.url -Leaf)") }
}
Write-Host "Done. Files: $root  - restart the bridge, then pick 'Local' in Quick Answer."
