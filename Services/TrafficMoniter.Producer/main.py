from fastapi import FastAPI, Request, HTTPException, status
from fastapi.middleware.cors import CORSMiddleware
from dotenv import load_dotenv
from apscheduler.schedulers.background import BackgroundScheduler
from contextlib import asynccontextmanager
from Utils.sendMessge import send_quans_to_kafka
from Utils.Scheduler import setup_scheduler
import os

load_dotenv()
ACCESS_KEY = os.getenv("ACCESS_KEY")
scheduler = BackgroundScheduler()
current_minutes = int(os.getenv("CURRENT_TIME") or 10)

@asynccontextmanager
async def lifespan(app: FastAPI):
    scheduler.start()
    setup_scheduler(scheduler, current_minutes)
    print("[ON] Scheduler starts from lifespan.")
    yield
    scheduler.shutdown()
    print("[OFF] Scheduler has stopped.")

app = FastAPI(lifespan=lifespan)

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


@app.post("/set-interval")
async def set_interval(request: Request):
    data = await request.json()
    key = data.get("access_key")
    enabled = data.get("enabled")
    minutes = data.get("minutes")

    if key != ACCESS_KEY:
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid access key.")

    if not isinstance(enabled, bool):
        raise HTTPException(status_code=400, detail="enabled must be a boolean (true/false).")

    if not enabled:
        scheduler.remove_all_jobs()
        msg = '[OFF] Auto run schedule disabled.'
        print(msg)
        return {"message": msg}

    if not isinstance(minutes, int) or minutes <= 0:
        raise HTTPException(status_code=400, detail="minutes must be a positive integer when enabled is true.")

    setup_scheduler(scheduler, minutes)
    return {"message": f"[ON] Enabled and resets the periodic runtime every {minutes} minutes."}


# if __name__ == "__main__":
#     import uvicorn
#     uvicorn.run("main:app", host="0.0.0.0", port=5090, reload=True)
