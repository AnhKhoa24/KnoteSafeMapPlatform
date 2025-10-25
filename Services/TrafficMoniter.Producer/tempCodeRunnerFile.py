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
current_minutes = os.getenv("CURRENT_TIME")

@asynccontextmanager
async def lifespan(app: FastAPI):
    scheduler.start()
    setup_scheduler(current_minutes)
    print("[ON] Scheduler starts from lifespan.")
    yield
    scheduler.shutdown()
    print("[OFF] Scheduler has stopped.")