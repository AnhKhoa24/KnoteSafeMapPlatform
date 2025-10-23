from fastapi import FastAPI, File, UploadFile
from fastapi.responses import JSONResponse
from typing import List
from PIL import Image
import torch
from torchvision import transforms, models
import io
import uvicorn

app = FastAPI(title="Traffic Density Classifier API")

class_names = ["crowded", "normal", "solitary"]

model = models.resnet18(pretrained=False)
model.fc = torch.nn.Linear(model.fc.in_features, 3)
model.load_state_dict(torch.load("model_traffic_classifier.pt", map_location=torch.device('cpu')))
model.eval()

transform = transforms.Compose([
    transforms.Resize((224, 224)),
    transforms.ToTensor(),
    transforms.Normalize(mean=[0.5]*3, std=[0.5]*3)
])


def predict_image(image_bytes):
    image = Image.open(io.BytesIO(image_bytes)).convert("RGB")
    input_tensor = transform(image).unsqueeze(0)
    with torch.no_grad():
        output = model(input_tensor)
        _, predicted = torch.max(output, 1)
        label = class_names[predicted.item()]
    return label


@app.post("/predict")
async def predict(file: UploadFile = File(...)):
    try:
        image_bytes = await file.read()
        label = predict_image(image_bytes)
        return JSONResponse(content={"filename": file.filename, "prediction": label})
    except Exception as e:
        return JSONResponse(status_code=500, content={"error": str(e)})


@app.post("/predict-folder")
async def predict_multiple(files: List[UploadFile] = File(...)):
    results = []
    for file in files:
        try:
            image_bytes = await file.read()
            label = predict_image(image_bytes)
            results.append({"filename": file.filename, "prediction": label})
        except Exception as e:
            results.append({"filename": file.filename, "error": str(e)})
    return JSONResponse(content={"results": results})


if __name__ == "__main__":
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)
