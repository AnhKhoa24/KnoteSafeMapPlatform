import requests
from typing import List
import io
import os
from dotenv import load_dotenv
from Utils.db_utils import save_predictions,save_predictions_filter

load_dotenv()

PREDICT_API = os.getenv("PREDICT_API")

def predict_multiple_images(images: List[bytes], filenames: List[str],cams: List[dict]):
    files = [("files", (name, io.BytesIO(content), "image/jpeg"))
             for name, content in zip(filenames, images)]
    try:
        response = requests.post(PREDICT_API, files=files, timeout=10)
        result_json = response.json()

        preds = []
        cam_ids = []

        for item in result_json.get("results", []):
            filename = item.get("filename", "")
            cam_id = filename.replace(".jpg", "")
            prediction = item.get("prediction", "error" if "error" in item else "unknown")

            preds.append(prediction)
            cam_ids.append(cam_id)

      #   save_predictions(cam_ids, preds)
        save_predictions_filter(cam_ids, preds, cams)

        return result_json
    except Exception as e:
        print(f"Prediction API Send Error: {e}")
        return {"error": str(e)}
