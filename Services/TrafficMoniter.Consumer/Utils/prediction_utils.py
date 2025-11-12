import io, os
import httpx
from typing import List
from dotenv import load_dotenv
load_dotenv()

PREDICT_API = os.getenv("PREDICT_API")

async def predict_multiple_images(images: List[bytes], filenames: List[str]):
    files = [("files", (name, io.BytesIO(content), "image/jpeg"))
             for name, content in zip(filenames, images)]
    
    try:
        async with httpx.AsyncClient(timeout=10) as client:
            response = await client.post(PREDICT_API, files=files)
            result_json = response.json()

        predictions_data = [
            {
                "cam_id": os.path.splitext(item.get("filename", ""))[0],
                "prediction": item.get("prediction", "error" if "error" in item else "unknown")
            }
            for item in result_json.get("results", [])
        ]

        crowded_predictions = [row for row in predictions_data if row.get("prediction") == "crowded"]
        return crowded_predictions

    except Exception as e:
        print(f"Prediction API Error: {e}")
        return []
