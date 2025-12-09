import numpy as np
import matplotlib.pyplot as plt
import matplotlib.colors as mcolors
import glob
import os

N = 1000
folder = "output_frames"
files = sorted(glob.glob(os.path.join(folder, "*.bin")))

if not files:
    print("No hay archivos .bin. Ejecuta primero el código C#.")
    exit()

cmap = mcolors.ListedColormap(['#00ff00', '#ff0000', '#0000ff', '#000000'])
bounds = [0, 1, 2, 3, 4]
norm = mcolors.BoundaryNorm(bounds, cmap.N)

print(f"Procesando {len(files)} cuadros...")

for i, filename in enumerate(files):
    data = np.fromfile(filename, dtype=np.uint8).reshape(N, N)
    
    plt.figure(figsize=(8, 8))
    plt.imshow(data, cmap=cmap, norm=norm, interpolation='nearest')
    plt.title(f"Simulacion SIR - Dia {filename[-7:-4]}")
    plt.axis('off')
    
    plt.savefig(f"{folder}/frame_{i:03d}.png", dpi=100, bbox_inches='tight')
    plt.close()
    print(f"Generado frame {i+1}/{len(files)}")

print("Generación de imágenes completa. Puedes usar ffmpeg para el video:")
print("ffmpeg -framerate 10 -i output_frames/frame_%03d.png -c:v libx264 -pix_fmt yuv420p brote_sir.mp4")