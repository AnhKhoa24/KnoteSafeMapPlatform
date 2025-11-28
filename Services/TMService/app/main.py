from fastapi import FastAPI, UploadFile, File, HTTPException
from PIL import Image
import io
import numpy as np
from typing import List
from app.model import TFLiteModel
from app.class_labels import class_labels
from app.preprocess_image import preprocess_image_bytes
import cv2

app = FastAPI(title="TFLite VGG16 Traffic API")

model = TFLiteModel("vgg16_v004.tflite")

@app.post("/predict")
async def predict(file: UploadFile = File(...)):
    image_bytes = await file.read()
    img = preprocess_image_bytes(image_bytes)  
    img_rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
    pil_img = Image.fromarray(img_rgb)
    img = np.expand_dims(img, axis=0)
    pred = model.predict(pil_img)

    class_id = int(np.argmax(pred))
    confidence = float(pred[class_id])

    return {
        "filename": file.filename,
        "prediction": class_labels[class_id],
        "confidence": confidence
    }

@app.post("/predict-folder")
async def predict_multiple(files: List[UploadFile] = File(...)):
    images = []
    filenames = []
    for file in files:
        try:
            image_bytes = await file.read()
            img = preprocess_image_bytes(image_bytes)  
            img_rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
            pil_img = Image.fromarray(img_rgb)
            img_array = np.array(pil_img, dtype=np.float32) / 255.0
            images.append(img_array)
            filenames.append(file.filename)
        except Exception as e:
            print(f"[Warning] Failed to process file {file.filename}: {e}")

    if not images:
        raise HTTPException(status_code=400, detail="No valid images to predict")

    batch_images = np.stack(images, axis=0).astype(np.float32)
    model.interpreter.resize_tensor_input(
      model.input_details[0]['index'],
      batch_images.shape
    )
    model.interpreter.allocate_tensors()
    model.interpreter.set_tensor(model.input_details[0]['index'], batch_images)
    model.interpreter.invoke()
    preds = model.interpreter.get_tensor(model.output_details[0]['index'])
    results = []
    for filename, pred in zip(filenames, preds):
      class_id = int(np.argmax(pred))
      confidence = float(pred[class_id])

      results.append({
         "filename": filename,
         "prediction": class_labels[class_id],
         "confidence": confidence
      })

    return {"results": results}