# Synthetic Chess Data Generator

> _Enjoy generating — may your synthetic boards be diverse and your datasets plentiful!_

This repository contains a small Unity project that can automatically produce large amounts of synthetic chessboard images along with corresponding metadata. It was developed as part of the **Deep Learning for Computer Vision** course at Goethe University Frankfurt. The goal is to provide training data for tasks such as board detection or automated FEN (Forsyth–Edwards Notation) prediction.

## ✨ Highlights

- **Extensive Randomization**: Camera angles (elevation 30-85°, azimuth 0-360°), lighting direction and color temperature, 4 board themes, post-processing effects (film grain, vignette) for naturally diverse images
- **Piece Variation**: Random piece counts (5-32 per board), position jitter (±0.1 square size), and rotation (0-360°) create organic-looking configurations
- **Complete Metadata**: Every snapshot includes FEN notation and precise board corner coordinates for perspective correction and board detection training
- **Modular Architecture**: Separate components (`BoardGenerator`, `EnvRandomizer`, `SnapshotManager`) make it easy to extend or customize the generation pipeline
- **High-Quality Output**: 1024×1024 resolution renders with 2K PBR textures and customizable JPEG quality

## Usage

Open the **Main** scene in the `Assets/Scenes/` folder. You'll find a `DatasetGenerator` component in the Hierarchy with three Inspector buttons:

1. **Generate Dataset** — Runs the complete pipeline for the specified number of iterations. Each iteration generates a random board configuration, renders it from a random camera angle with random lighting, and saves the snapshot with metadata to the `Snapshots/` folder.

2. **Shuffle Board (Debug)** — Tests a single randomization cycle without capturing. Use this to preview how the environment, board, and pieces are randomized before running a full generation.

3. **Clear Snapshots Folder** — Removes all files from the `Snapshots/` directory with a confirmation dialog. Useful when starting a fresh dataset.

Set the **Iterations** field in the Inspector to control how many boards to generate (default: 1000). Each snapshot is rendered at 1024×1024 resolution and saved with a UUID filename alongside the `metadata.json` file.

### Example: Unity Output

The tool renders boards from random camera angles, lighting conditions, and piece configurations. Example outputs are shown below, and every snapshot is accompanied by a `metadata.json` file that stores the board FEN string and the image coordinates of the four board corners.

<p>
<img src="images/example1.jpg" alt="Example 1" width="24%" />
<img src="images/example2.jpg" alt="Example 2" width="24%" />
<img src="images/example3.jpg" alt="Example 3" width="24%" />
<img src="images/example4.jpg" alt="Example 4" width="24%" />
</p>

An entry from `metadata.json` looks like this:

```json
{
  "0c630fc4-0c3a-491c-8842-3e311b8c792d.jpg": {
    "fen": "r5k1/ppqn1ppp/2np4/8/1P6/P1N1PN2/4BPPP/R2Q1RK1",
    "corners": [
      [12.5, 34.8],
      [1008.2, 27.1],
      [1012.6, 1013.3],
      [16.4, 1009.7]
    ]
  }
}
```

### Example: Processing with Python

Once you have generated a set of snapshots, processing the images from Python is straightforward. The following example loads the metadata file and iterates over each image and its associated data:

```python
import json
from pathlib import Path
from PIL import Image

snap_dir = Path("/path/to/ChessDataGen/Snapshots")

# Load the metadata.
with open(snap_dir / "metadata.json") as f:
    meta = json.load(f)

# Iterate over all snapshots and their metadata.
for file_name, data in meta.items():

    # Load the image.
    img_path = snap_dir / file_name
    img = Image.open(img_path)

    # Extract the corners and FEN string.
    fen = data["fen"]
    corners = data["corners"]

    # Process the image and metadata as needed.
```

You can then feed the image and metadata into your training pipeline or apply further processing such as perspective warping, board detection, or piece segmentation. The `fen` string is also useful for generating ground-truth labels.

## Installation

Make sure to use Unity 6.3 LTS (6000.3.3f1) or later to ensure compatibility with the included packages and features. The project is set up with the necessary components and references, so you should be able to run it without additional configuration. Follow the below steps to get started:

1. **Open the Project**: Load this Unity project in Unity Editor.
2. **Main Scene Configuration**: Open `Assets/Scenes/Main.scene`. Verify that the Hierarchy contains these components (they should already be set up):
   - A `BoardGenerator` component with corner anchors assigned
   - An `EnvRandomizer` component linked to board materials and post-processing
   - A `SnapshotManager` component with camera and corner references
   - A `DatasetGenerator` component that orchestrates the pipeline
3. **Inspector References** (normally pre-configured):
   - `DatasetGenerator` must reference the `BoardGenerator`, `EnvRandomizer`, and `SnapshotManager` components
   - `EnvRandomizer` requires references to board, white piece, and black piece materials
   - `SnapshotManager` requires the camera and 4 corner Transform anchors positioned at the board corners
4. **Piece Prefabs**: Automatically loaded from `Assets/Resources/` — 12 prefabs total (6 white pieces, 6 black pieces). Ensure this folder and all prefabs are intact.
5. **Generate Data**: In the Main scene, select the `DatasetGenerator` object and click the **Generate Dataset** button in the Inspector to start producing snapshots.

Output is saved to `Snapshots/` (in the project root) alongside `metadata.json`.

## License

This project is released under the MIT License. See [LICENSE](LICENSE) for details.
