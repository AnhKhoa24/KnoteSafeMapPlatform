from fastapi import FastAPI, UploadFile, File, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from .schemas import DetectResponse, BBox
from .utils import configure_logging, read_image_from_bytes
from .model import load_model, is_loaded, predict_pil, get_device

configure_logging()
app = FastAPI(title="Detection Service", version="1.0.0")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"], allow_credentials=True,
    allow_methods=["*"], allow_headers=["*"],
)

@app.on_event("startup")
def startup_event():
    load_model()

@app.get("/health")
def health():
    return {"status": "ok", "device": get_device(), "loaded": is_loaded()}

@app.post("/detect", response_model=DetectResponse)
async def detect(file: UploadFile = File(...)):
    if not is_loaded():
        raise HTTPException(status_code=503, detail="Model not loaded")

    if file.content_type not in {"image/jpeg", "image/png"}:
        raise HTTPException(status_code=415, detail="Unsupported type")

    img = read_image_from_bytes(await file.read())
    detections, counts, elapsed = predict_pil(img)
    return DetectResponse(
        detections=[BBox(**d) for d in detections],
        counts=counts,
        device=get_device(),
        inference_ms=elapsed
    )
