from fastapi import APIRouter, HTTPException, status
from Utils.PushMessage import send_quans_to_kafka
from Models.HandSendRequest import HandSendRequest
import os

router = APIRouter()
ACCESS_KEY = os.getenv("ACCESS_KEY")

@router.post("/hand-send")
async def trigger_producer(data: HandSendRequest):
    key = data.access_key
    if key != ACCESS_KEY:
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid access key.")
    properties_dict = data.properties.model_dump()
    count = await send_quans_to_kafka(properties_dict)
    return {"message": f"Đã gửi thành công {count} message tới Kafka topic."}
