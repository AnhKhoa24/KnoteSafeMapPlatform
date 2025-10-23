from fastapi import FastAPI, Request, HTTPException, status
from fastapi.middleware.cors import CORSMiddleware
from dotenv import load_dotenv
import os

from sendMessge import send_quans_to_kafka

load_dotenv()
ACCESS_KEY = os.getenv("ACCESS_KEY")

app = FastAPI()

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

@app.post("/send-quans")
async def trigger_producer(request: Request):
    data = await request.json()
    key = data.get("access_key")

    if key != ACCESS_KEY:
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid access key.")

    count = send_quans_to_kafka()
    return {"message": f"Đã gửi thành công {count} message tới Kafka topic."}

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("main:app", host="0.0.0.0", port=8000, reload=True)
