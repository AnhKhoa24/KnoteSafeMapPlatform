from fastapi import FastAPI, UploadFile, File
from typing import List
from app.services.predictor import Predictor

app = FastAPI(title="ViT 4-class Predictor")

predictor: Predictor | None = None

@app.on_event("startup")
def load_model():
    global predictor
    predictor = Predictor("app/model/vit224_4class.pth")
    print("[SUCCESS]Model loaded")

@app.post("/predict")
async def predict(file: UploadFile = File(...)):
    image_bytes = await file.read()
    result = predictor.predict_image(image_bytes)
    return {
        "filename": file.filename,
        **result
    }

@app.post("/predict-folder")
async def predict_multiple(files: List[UploadFile] = File(...)):
    results = []

    for file in files:
        image_bytes = await file.read()
        result = predictor.predict_image(image_bytes)
        results.append({
            "filename": file.filename,
            **result
        })

    return {
        "total": len(results),
        "results": results
    }
