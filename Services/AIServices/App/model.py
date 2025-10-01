import os, logging
import torch
from ultralytics import YOLO
from .utils import Timer

logger = logging.getLogger(__name__)

MODEL_PATH = os.getenv("MODEL_PATH", "/App/Models/yolov8m.pt")
IMG_SIZE = int(os.getenv("IMG_SIZE", "640"))
DEVICE_PREF = os.getenv("DEVICE", "auto").lower()

_model = None
_device = "cpu"
_names = []

def resolve_device():
    global _device
    if DEVICE_PREF == "cpu":
        _device = "cpu"
    elif DEVICE_PREF == "cuda":
        _device = "cuda" if torch.cuda.is_available() else "cpu"
    else:
        _device = "cuda" if torch.cuda.is_available() else "cpu"
    return _device

def load_model():
    global _model, _names
    path = MODEL_PATH if os.path.exists(MODEL_PATH) else "yolov8m.pt"
    logger.info(f"Loading model from {path}")
    _model = YOLO(path)
    resolve_device()
    _names = list(_model.names.values()) if isinstance(_model.names, dict) else _model.names
    return _model

def is_loaded() -> bool:
    return _model is not None

def get_device() -> str:
    return _device

def get_names():
    return _names

def predict_pil(img):
    if not is_loaded():
        raise RuntimeError("Model not loaded")
    dev = get_device()
    with Timer() as t:
        results = _model.predict(img, imgsz=IMG_SIZE, device=dev, verbose=False)
    r0 = results[0]
    detections = []
    counts = {}
    for box in r0.boxes:
        cls_id = int(box.cls[0])
        name = _names[cls_id]
        conf = float(box.conf[0])
        xmin, ymin, xmax, ymax = map(int, box.xyxy[0].tolist())
        detections.append({
            "class_name": name,
            "confidence": conf,
            "xmin": xmin,
            "ymin": ymin,
            "xmax": xmax,
            "ymax": ymax
        })
        counts[name] = counts.get(name, 0) + 1
    return detections, counts, t.elapsed_ms
