"""Glow pass: bright pixels are blurred and screened back on. usage: post_bloom.py in.png out.png [threshold] [radius] [strength]"""
import sys
from PIL import Image, ImageChops, ImageFilter, ImageEnhance
src, dst = sys.argv[1], sys.argv[2]
thr = int(sys.argv[3]) if len(sys.argv) > 3 else 200
rad = float(sys.argv[4]) if len(sys.argv) > 4 else 16
k = float(sys.argv[5]) if len(sys.argv) > 5 else 0.9
im = Image.open(src).convert("RGB")
mx = Image.eval(im.convert("HSV").split()[2], lambda v: 255 if v >= thr else 0)
bright = Image.composite(im, Image.new("RGB", im.size, 0), mx)
glow = ImageEnhance.Brightness(bright.filter(ImageFilter.GaussianBlur(rad))).enhance(k)
ImageChops.screen(im, glow).save(dst)
