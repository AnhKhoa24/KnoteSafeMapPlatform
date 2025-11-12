from datetime import datetime
from zoneinfo import ZoneInfo
from Utils.MongoClient import get_collection

async def get_cams_by_maquan(maquan: str):
    cam_collection = get_collection("CamList") 
    cursor = cam_collection.find({"maquan": maquan})
    result = await cursor.to_list(length=None)  
    return result


async def save_predictions(predictions_data: list, cams: list):
    now = datetime.now(ZoneInfo("Asia/Ho_Chi_Minh"))
    result_collection = get_collection("PredictedResult")

    cam_map = { c["camId"]: c for c in cams }
    docs_to_insert = []

    for pred in predictions_data:
        cam_id = pred.get("cam_id")
        cam_info = cam_map.get(cam_id)
        if not cam_info:
            continue
        
        doc = {
            "desc": cam_info.get("desc"),
            "location": {
                "lat": cam_info.get("lat"),
                "lon": cam_info.get("lon"),
            },
            "camId": cam_info.get("camId"),
            "maquan": cam_info.get("maquan"),
            "tenquan": cam_info.get("tenquan"),
            "prediction": pred.get("prediction"),
            "time": now.strftime("%H:%M %d/%m/%Y"),
        }

        docs_to_insert.append(doc)

    if docs_to_insert:
        await result_collection.insert_many(docs_to_insert)
        return docs_to_insert
    else:
        return None


