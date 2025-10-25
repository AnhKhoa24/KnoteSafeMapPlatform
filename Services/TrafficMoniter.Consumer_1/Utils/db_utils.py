import os
from pymongo import MongoClient
from dotenv import load_dotenv
from datetime import datetime
from zoneinfo import ZoneInfo
from Utils.callgRPC import send_notification

load_dotenv()

MONGO_URI = os.getenv("MONGO_URI")
DB_NAME = os.getenv("MONGO_DB")
COLLECTION_NAME = os.getenv("MONGO_COLLECTION")
MONGO_COLLECTION_RESULT = os.getenv("MONGO_COLLECTION_RESULT")

client = MongoClient(MONGO_URI)
cam_collection = client[DB_NAME][COLLECTION_NAME]
result_collection = client[DB_NAME][MONGO_COLLECTION_RESULT] 

def get_cams_by_maquan(maquan: str):
    return list(cam_collection.find({"maquan": maquan}))

def save_predictions(cam_ids: list, predictions: list):
    now = datetime.now(ZoneInfo("Asia/Ho_Chi_Minh"))
    records = []
    for cam_id, pred in zip(cam_ids, predictions):
        doc = {
            "camId": cam_id,
            "prediction": pred,
            "timestamp": now
        }
        records.append(doc)

    if records:
        result = result_collection.insert_many(records)
        print(f"{len(result.inserted_ids)} saved successfully.")
    else:
        print("There are no results to save.")

def save_predictions_filter(cam_ids: list, predictions: list, cams: list):
    now = datetime.now(ZoneInfo("Asia/Ho_Chi_Minh"))
    records = []

    for cam_id, pred in zip(cam_ids, predictions):
        if pred != "crowded":
            continue
        matching_cam = next((cam for cam in cams if cam.get("camId") == cam_id), None)
        if not matching_cam:
            continue
        doc = matching_cam.copy()
        doc.pop("_id", None) 
        doc["prediction"] = "crowded"
        doc["timestamp"] = now.isoformat()  

        records.append(doc)
        
    if records:
        result = result_collection.insert_many(records)
        print(f"{len(result.inserted_ids)} crowded results saved successfully.")

        maquan = records[0].get("maquan", "unknown")
        tenquan = records[0].get("tenquan", "khu vực chưa rõ")
        duong_list = [cam.get("desc", "") for cam in records if cam.get("desc")]
        duong_str = ", ".join(duong_list)

        title = "Thông báo"
        content = f"Đã kẹt xe ở {tenquan} tại các đường: {duong_str}"

        send_notification(
                group_code=maquan,
                title=title,
                content=content
         )
    else:
        print("No crowded results to save.")
