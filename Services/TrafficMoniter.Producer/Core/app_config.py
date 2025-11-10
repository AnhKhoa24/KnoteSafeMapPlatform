# core/app_config.py
from fastapi import FastAPI
from contextlib import asynccontextmanager
from apscheduler.schedulers.asyncio import AsyncIOScheduler
from Utils.Scheduler import load_jobs_from_db

scheduler = AsyncIOScheduler()
scheduler_active = {"running": False}

@asynccontextmanager
async def lifespan(app: FastAPI):
    if not scheduler.running:
        scheduler.start()
        scheduler_active["running"] = True
        await load_jobs_from_db(scheduler)
        print("[ON] Scheduler started with DB jobs.")
    yield
    scheduler.shutdown()
    scheduler_active["running"] = False
    print("[OFF] Scheduler stopped.")
