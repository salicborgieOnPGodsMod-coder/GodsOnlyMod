#!/usr/bin/env python3
"""Generate a seamless, 120-second D Phrygian theme and its WAV stems."""

from pathlib import Path

import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfiltfilt

SAMPLE_RATE = 44_100
BPM = 72
BEAT_SECONDS = 60.0 / BPM
BARS = 36
DURATION = BARS * 4 * BEAT_SECONDS
SAMPLE_COUNT = int(round(SAMPLE_RATE * DURATION))
ROOT = Path(__file__).resolve().parents[2]
MUSIC_DIR = ROOT / "Sounds" / "Music"
STEMS_DIR = ROOT / "Assets" / "Music" / "Stems"


def midi_hz(note: int) -> float:
    return 440.0 * 2.0 ** ((note - 69) / 12.0)


def loop_oscillator(frequency: float, phase: float = 0.0) -> np.ndarray:
    """Use an integer number of cycles so sustained tones meet at the loop seam."""
    cycles = round(frequency * DURATION)
    t = np.arange(SAMPLE_COUNT, dtype=np.float64) / SAMPLE_RATE
    return np.sin((2.0 * np.pi * cycles / DURATION) * t + phase).astype(np.float32)


def adsr(length: int, note_seconds: float, attack: float, decay: float,
         sustain: float, release: float) -> np.ndarray:
    t = np.arange(length, dtype=np.float32) / SAMPLE_RATE
    env = np.ones(length, dtype=np.float32)
    attack_end = max(1, int(attack * SAMPLE_RATE))
    decay_end = max(attack_end + 1, int((attack + decay) * SAMPLE_RATE))
    note_end = min(length, max(decay_end, int(note_seconds * SAMPLE_RATE)))
    release_end = min(length, note_end + max(1, int(release * SAMPLE_RATE)))

    env[:attack_end] = np.linspace(0.0, 1.0, attack_end, endpoint=False)
    if decay_end > attack_end:
        env[attack_end:decay_end] = np.linspace(1.0, sustain, decay_end - attack_end, endpoint=False)
    env[decay_end:note_end] = sustain
    if release_end > note_end:
        env[note_end:release_end] = np.linspace(sustain, 0.0, release_end - note_end, endpoint=True)
    env[release_end:] = 0.0
    return env


def add_note(buffer: np.ndarray, start_beats: float, duration_beats: float,
             midi_note: int, gain: float, pan: float, voice: str,
             release: float = 1.0) -> None:
    start = int(round(start_beats * BEAT_SECONDS * SAMPLE_RATE)) % SAMPLE_COUNT
    note_seconds = duration_beats * BEAT_SECONDS
    length = min(SAMPLE_COUNT, int((note_seconds + release) * SAMPLE_RATE))
    if length <= 0:
        return

    t = np.arange(length, dtype=np.float32) / SAMPLE_RATE
    frequency = midi_hz(midi_note)
    if voice == "bell":
        partials = ((1.0, 1.0), (2.01, 0.34), (3.92, 0.14), (6.1, 0.045))
        sound = sum(weight * np.sin(2.0 * np.pi * frequency * ratio * t)
                    for ratio, weight in partials)
        env = adsr(length, note_seconds, 0.025, 1.3, 0.10, release)
    elif voice == "cello":
        sound = (np.sin(2.0 * np.pi * frequency * t)
                 + 0.25 * np.sin(2.0 * np.pi * frequency * 2.0 * t)
                 + 0.07 * np.sin(2.0 * np.pi * frequency * 3.0 * t))
        vibrato = 1.0 + 0.002 * np.sin(2.0 * np.pi * 4.7 * t)
        sound *= vibrato
        env = adsr(length, note_seconds, 0.24, 0.6, 0.62, release)
    elif voice == "metal":
        sound = (np.sin(2.0 * np.pi * frequency * t)
                 + 0.48 * np.sin(2.0 * np.pi * frequency * 2.73 * t)
                 + 0.22 * np.sin(2.0 * np.pi * frequency * 4.16 * t))
        env = adsr(length, note_seconds, 0.04, 0.8, 0.08, release)
    else:
        raise ValueError(f"Unknown voice: {voice}")

    sound = (sound * env * gain).astype(np.float32)
    indices = (start + np.arange(length)) % SAMPLE_COUNT
    left = np.sqrt((1.0 - pan) * 0.5)
    right = np.sqrt((1.0 + pan) * 0.5)
    buffer[indices, 0] += sound * left
    buffer[indices, 1] += sound * right


def make_drone() -> np.ndarray:
    result = np.zeros((SAMPLE_COUNT, 2), dtype=np.float32)
    base_frequencies = (midi_hz(26), midi_hz(33), midi_hz(38))  # D1, A1, D2
    mod_t = np.arange(SAMPLE_COUNT, dtype=np.float64) / SAMPLE_RATE
    lfo = 0.5 + 0.5 * np.sin(2.0 * np.pi * 7.0 * mod_t / DURATION)

    for index, frequency in enumerate(base_frequencies):
        left = loop_oscillator(frequency * 0.999, phase=0.2 * index)
        right = loop_oscillator(frequency * 1.001, phase=0.2 * index + 0.35)
        level = (0.25 if index < 2 else 0.12) * (0.82 + 0.18 * lfo)
        result[:, 0] += left * level
        result[:, 1] += right * level
    return result


def make_stems() -> dict[str, np.ndarray]:
    drone = make_drone()
    lead = np.zeros((SAMPLE_COUNT, 2), dtype=np.float32)
    texture = np.zeros((SAMPLE_COUNT, 2), dtype=np.float32)
    counter = np.zeros((SAMPLE_COUNT, 2), dtype=np.float32)

    # D Phrygian: D, Eb, F, G, A, Bb, C. The eight-bar phrase repeats with small changes.
    melody = [
        [(1.0, 1.1, 74), (3.0, 0.8, 72)],
        [(0.5, 1.4, 70)],
        [(1.5, 0.9, 69), (3.0, 1.0, 65)],
        [(0.5, 1.8, 63)],
        [(1.0, 1.0, 67), (3.0, 0.9, 65)],
        [(0.5, 1.5, 62)],
        [(1.0, 1.0, 65), (2.8, 1.1, 69)],
        [(0.5, 2.0, 62)],
    ]
    bass_notes = (50, 46, 48, 45, 50, 51, 48, 45)  # D3, Bb2, C3, A2, D3, Eb3, C3, A2

    for bar in range(BARS):
        bar_start = bar * 4.0
        phrase_bar = bar % len(melody)
        for beat, duration, note in melody[phrase_bar]:
            adjusted = note - (12 if bar in (15, 23) and beat > 2.0 else 0)
            pan = -0.32 if (bar + phrase_bar) % 2 == 0 else 0.32
            add_note(lead, bar_start + beat, duration, adjusted, 0.105, pan, "bell", release=2.2)

        counter_note = bass_notes[bar % len(bass_notes)]
        add_note(counter, bar_start + 0.1, 3.25, counter_note, 0.12,
                 -0.18 if bar % 2 == 0 else 0.18, "cello", release=0.55)

        if bar % 2 == 1:
            add_note(texture, bar_start + 2.75, 0.45, 86 if bar % 4 else 87,
                     0.025, 0.55 if bar % 4 else -0.55, "metal", release=2.4)
        if bar % 4 == 3:
            add_note(texture, bar_start + 3.1, 0.22, 38, 0.035, 0.0, "cello", release=0.65)

    return {"SubDrone": drone, "HauntingLead": lead,
            "TensionTexture": texture, "CounterMelody": counter}


def lowpass_periodic(audio: np.ndarray, cutoff_hz: float) -> np.ndarray:
    sos = butter(4, cutoff_hz, btype="lowpass", fs=SAMPLE_RATE, output="sos")
    pad = min(SAMPLE_RATE * 2, SAMPLE_COUNT - 1)
    filtered = np.empty_like(audio)
    for channel in range(2):
        source = audio[:, channel]
        wrapped = np.concatenate((source[-pad:], source, source[:pad]))
        smooth = sosfiltfilt(sos, wrapped, padtype=None)
        filtered[:, channel] = smooth[pad:pad + SAMPLE_COUNT]
    return filtered


def add_reverb(audio: np.ndarray, wet: float) -> np.ndarray:
    dry = audio.copy()
    result = dry * (1.0 - wet)
    taps = ((0.17, 0.20), (0.31, 0.13), (0.53, 0.085), (0.79, 0.05))
    for channel in range(2):
        for delay_seconds, amount in taps:
            delay = int(delay_seconds * SAMPLE_RATE)
            result[:, channel] += np.roll(dry[:, channel], delay) * (wet * amount)
    return result


def close_loop_seam(audio: np.ndarray) -> np.ndarray:
    """Ease the final 80 ms to the exact opening sample to prevent a loop click."""
    result = audio.copy()
    count = int(0.08 * SAMPLE_RATE)
    amount = 0.5 - 0.5 * np.cos(np.linspace(0.0, np.pi, count, dtype=np.float32))
    opening = result[0].copy()
    result[-count:] = result[-count:] * (1.0 - amount[:, None]) + opening * amount[:, None]
    return result


def write_wav(path: Path, audio: np.ndarray) -> None:
    peak = float(np.max(np.abs(audio)))
    if peak > 0.0:
        audio = audio * min(1.0, 0.89 / peak)
    sf.write(path, audio, SAMPLE_RATE, format="WAV", subtype="PCM_16")


def main() -> None:
    MUSIC_DIR.mkdir(parents=True, exist_ok=True)
    STEMS_DIR.mkdir(parents=True, exist_ok=True)
    stems = make_stems()
    cutoffs = {"SubDrone": 520.0, "HauntingLead": 5600.0,
               "TensionTexture": 3200.0, "CounterMelody": 1800.0}
    wet_levels = {"SubDrone": 0.10, "HauntingLead": 0.30,
                  "TensionTexture": 0.32, "CounterMelody": 0.20}

    processed: dict[str, np.ndarray] = {}
    for name, audio in stems.items():
        audio = lowpass_periodic(audio, cutoffs[name])
        audio = add_reverb(audio, wet_levels[name])
        audio = close_loop_seam(audio)
        processed[name] = audio
        write_wav(STEMS_DIR / f"{name}.wav", audio)

    mix = (processed["SubDrone"] * 0.88
           + processed["HauntingLead"] * 1.00
           + processed["TensionTexture"] * 0.72
           + processed["CounterMelody"] * 0.90)
    # Gentle soft-knee saturation followed by a true -1.5 dB peak ceiling.
    mix = np.tanh(mix * 1.12) / 1.12
    peak = float(np.max(np.abs(mix)))
    ceiling = 10.0 ** (-1.5 / 20.0)
    if peak > 0.0:
        mix *= ceiling / peak
    mix = close_loop_seam(mix)

    output = MUSIC_DIR / "VoidforgedTriarchy.ogg"
    sf.write(output, mix, SAMPLE_RATE, format="OGG", subtype="VORBIS")
    info = sf.info(output)
    if (info.format != "OGG" or info.subtype != "VORBIS"
            or info.samplerate != SAMPLE_RATE or info.channels != 2
            or info.frames != SAMPLE_COUNT):
        raise RuntimeError(f"Unexpected OGG output properties: {info}")
    with sf.SoundFile(output) as check:
        check.read(frames= min(check.frames, SAMPLE_RATE), dtype="float32")

    print(f"Created {output}")
    print(f"Validated: {info.format}/{info.subtype}, {info.samplerate} Hz, "
          f"{info.channels} channels, {info.frames} frames, {DURATION:.1f} seconds")
    print(f"WAV stems: {STEMS_DIR}")
    print("Note: Vorbis is a lossy codec, so Ogg has no fixed PCM bit depth; WAV stems are 16-bit PCM.")


if __name__ == "__main__":
    main()
