import io, os
import httpx
from typing import List
from dotenv import load_dotenv
load_dotenv()

PREDICT_API = os.getenv("PREDICT_API")
BATCH_SIZE = int(os.getenv("BATCH_SIZE") or 40)
API_TIMEOUT =  int(os.getenv("API_TIMEOUT") or 30)

async def predict_multiple_images(images: List[bytes], filenames: List[str]):
    files = [("files", (name, io.BytesIO(content), "image/jpeg"))
             for name, content in zip(filenames, images)]
        
    try:
        async with httpx.AsyncClient(timeout=API_TIMEOUT) as client:
            response = await client.post(PREDICT_API, files=files)
            result_json = response.json()

        predictions_data = [
            {
                "cam_id": os.path.splitext(item.get("filename", ""))[0],
                "prediction": item.get("prediction", "error" if "error" in item else "unknown")
            }
            for item in result_json.get("results", [])
        ]

        crowded_predictions = [row for row in predictions_data if row.get("prediction") == "ratdong"]
        return crowded_predictions

    except Exception as e:
        print(f"Prediction API Error: {e}")
        return []

async def predict_mutiple_batch(images: List[bytes], filenames: List[str]):
    images = list(images)
    filenames = list(filenames)
    print(f"Total images: {len(images)}")
    all_results = []
    for i in range(0, len(images), BATCH_SIZE):
      batch_images = images[i : i + BATCH_SIZE]
      batch_filenames = filenames[i : i + BATCH_SIZE]

      print(f"Predicting batch {i//BATCH_SIZE + 1} "
            f"({len(batch_images)} images)...")

      batch_result = await predict_multiple_images(batch_images, batch_filenames)
      all_results.extend(batch_result)

    return all_results