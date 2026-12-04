FROM ubuntu:26.04@sha256:2431ef40ba297198424288808116592542a461063c4abe97e2bbe048582b8d49

# Maintenance image only. None of these tools is required by the deployed API.
RUN apt-get update && DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends \
    open-jtalk=1.11-5build1 \
    open-jtalk-mecab-naist-jdic=1.11-5build1 \
    hts-voice-nitech-jp-atr503-m001=1.05-8build1 \
    espeak-ng=1.52.0+dfsg-5build1 \
    ffmpeg=7:8.0.1-3ubuntu2 \
    python3 && rm -rf /var/lib/apt/lists/*

WORKDIR /work
