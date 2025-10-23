from fastapi import FastAPI, File, UploadFile
from ultralytics import YOLO
from PIL import Image
import io
import uvicorn

app = FastAPI(title="Traffic Accident Classifier API")

model = YOLO("weights/best.pt")

@app.post("/predict/")
async def predict_image(file: UploadFile = File(...)):
    img_bytes = await file.read()
    img = Image.open(io.BytesIO(img_bytes)).convert("RGB")
    results = model(img)
    pred_name = results[0].names[results[0].probs.top1]
    prob = float(results[0].probs.top1conf)
    return {"filename": file.filename, "prediction": pred_name, "confidence": round(prob, 3)}


@app.post("/predict-multiple/")
async def predict_multiple(files: list[UploadFile] = File(...)):
    predictions = []
    for file in files:
        img_bytes = await file.read()
        img = Image.open(io.BytesIO(img_bytes)).convert("RGB")

        results = model(img)
        pred_name = results[0].names[results[0].probs.top1]
        prob = float(results[0].probs.top1conf)

        predictions.append({
            "filename": file.filename,
            "prediction": pred_name,
            "confidence": round(prob, 3)
        })
    return {"results": predictions}

@app.get("/")
def home():
    return {"message": "🚦 Traffic Accident Classifier API is running!"}


if __name__ == "__main__":
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)
