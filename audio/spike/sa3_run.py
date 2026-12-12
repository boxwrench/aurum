"""Throwaway spike: generate Foundry sound candidates with Stable Audio 3 Small-SFX.

Needs a ComfyUI server (see run_sa3.sh). Submits one graph per prompt and seed,
waits for each, then converts the FLAC output to 48 kHz WAV beside the synth set.

usage: python sa3_run.py <server_url> <comfy_output_dir> <out_dir> [prompts.json]
A prompts file maps name -> {"text", "seconds", "seeds"} and replaces the round-1 set.
"""
import json, os, subprocess, sys, time, urllib.request

# Dense sound-design prompts in the style the SA3 blueprint's SFX rewriter produces.
PROMPTS = {
    "footfall": ("A single extremely heavy armored footstep, a one-tonne steel and brass robot boot slamming onto wet "
                 "riveted steel deck plating, deep sub-bass thud, short metallic plate ring, small water splash, "
                 "armor plates rattling after the impact, close perspective. Length: 2 seconds", 2.5),
    "march": ("Slow measured footsteps of a giant armored steel knight walking on wet metal plating inside a vast "
              "echoing industrial cathedral, each step a deep heavy thud with clanking armor, long reverberant tail, "
              "rain in the background. Length: 10 seconds", 10),
    "armour_shift": ("Heavy brass and steel armor plates shifting and grinding against each other, slow metallic "
                     "scrape and two dull clanks, close perspective, dry room. Length: 2 seconds", 2.5),
    "draw_grind": ("A massive mechanical arm unlocking and rotating, low servo motor whine rising, ratcheting steel "
                   "gears, heavy hydraulic hiss, ends with a deep locking clunk, large reverberant hall. "
                   "Length: 4 seconds", 4.5),
    "reactor_pulse": ("A single deep slow sub-bass energy pulse from a sealed armored reactor core, low resonant "
                      "throb swelling and fading, felt more than heard, dark and restrained sci-fi. "
                      "Length: 3 seconds", 3),
    "relay_answer": ("An enormous dormant machine relay answering a signal, one deep resonant metallic boom "
                     "reverberating through a vast empty steel hall, low hum swelling underneath, distant and "
                     "solemn. Length: 6 seconds", 6),
    "rain_steel": ("Heavy rain pouring onto steel plates and metal pipes in a large industrial courtyard at night, "
                   "dense droplets pinging on metal, water dripping and splashing off ledges, realistic ambience. "
                   "Length: 12 seconds", 12),
    "keep_ambience": ("Vast dark abandoned industrial fortress interior during a rainstorm, distant rain roaring "
                      "through a broken roof, low ventilation drone, deep reverberant room tone, an occasional "
                      "distant metal creak. Length: 15 seconds", 15),
    "steam_vent": ("A steam vent breathing slowly in an industrial hall, pressurized hiss rising and falling, "
                   "low rumble underneath, medium distance. Length: 8 seconds", 8),
    "lamp_buzz": ("An old industrial lamp humming with electrical buzz, steady mains hum and faint crackle, close "
                  "perspective. Length: 6 seconds", 6),
    "pipe_ticks": ("Metal pipes ticking and creaking as they cool in a large empty hall, sparse small metallic pings "
                   "and low groans, reverberant. Length: 8 seconds", 8),
}
SEEDS = [77, 1977]


def graph(text, seconds, seed, prefix):
    return {
        "1": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": "stable_audio_3_small_sfx.safetensors"}},
        "2": {"class_type": "CLIPLoader", "inputs": {"clip_name": "t5gemma_b_b_ul2.safetensors", "type": "stable_audio", "device": "default"}},
        "3": {"class_type": "CLIPTextEncode", "inputs": {"text": text, "clip": ["2", 0]}},
        "4": {"class_type": "CLIPTextEncode", "inputs": {"text": "", "clip": ["2", 0]}},
        "5": {"class_type": "EmptyLatentAudio", "inputs": {"seconds": seconds, "batch_size": 1}},
        # Blueprint settings for the distilled (non-base) SA3 checkpoints.
        "6": {"class_type": "KSampler", "inputs": {"model": ["1", 0], "seed": seed, "steps": 8, "cfg": 1.0,
                                                   "sampler_name": "lcm", "scheduler": "simple",
                                                   "positive": ["3", 0], "negative": ["4", 0],
                                                   "latent_image": ["5", 0], "denoise": 1.0}},
        "7": {"class_type": "VAEDecodeAudio", "inputs": {"samples": ["6", 0], "vae": ["1", 2]}},
        "8": {"class_type": "SaveAudio", "inputs": {"audio": ["7", 0], "filename_prefix": prefix}},
    }


def call(url, path, body=None):
    req = urllib.request.Request(url + path, data=json.dumps(body).encode() if body else None,
                                 headers={"Content-Type": "application/json"})
    with urllib.request.urlopen(req, timeout=60) as r:
        return json.load(r)


def main(url, comfy_out, out, prompts=None):
    os.makedirs(out, exist_ok=True)
    jobs = {k: (t, s, SEEDS) for k, (t, s) in PROMPTS.items()}
    if prompts:
        jobs = {k: (v["text"], v["seconds"], v["seeds"]) for k, v in json.load(open(prompts)).items()}
    for name, (text, seconds, seeds) in jobs.items():
        for seed in seeds:
            prefix = f"aurum_sfx/{os.path.basename(out)}/{name}_s{seed}"
            t0 = time.time()
            pid = call(url, "/prompt", {"prompt": graph(text, seconds, seed, prefix)})["prompt_id"]
            while True:
                h = call(url, f"/history/{pid}")
                if pid in h:
                    break
                time.sleep(1)
            status = h[pid].get("status", {})
            files = [a for o in h[pid]["outputs"].values() for a in o.get("audio", [])]
            if status.get("status_str") != "success" or not files:
                print(f"FAIL {name} seed {seed}: {json.dumps(status)[:400]}", flush=True)
                continue
            f = files[0]
            src = os.path.join(comfy_out, f.get("subfolder", ""), f["filename"])
            dst = os.path.join(out, f"{name}_s{seed}.wav")
            subprocess.run(["ffmpeg", "-loglevel", "error", "-y", "-i", src, "-ar", "48000", "-c:a", "pcm_s16le", dst], check=True)
            print(f"OK {name} seed {seed} {time.time() - t0:.1f}s -> {dst}", flush=True)


if __name__ == "__main__":
    main(*sys.argv[1:5])
