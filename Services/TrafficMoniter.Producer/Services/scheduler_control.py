from fastapi import HTTPException
from starlette.status import HTTP_400_BAD_REQUEST, HTTP_401_UNAUTHORIZED
from Utils.Scheduler import load_jobs_from_db
from Core.app_config import scheduler, scheduler_active
from Models.SchedulerControlRequest import SchedulerControlRequest
from Utils.LogCustom import log_action
import os

ACCESS_KEY = os.getenv("ACCESS_KEY")

async def handle_scheduler_command(request: SchedulerControlRequest):

    if request.adminkey != ACCESS_KEY:
        raise HTTPException(status_code=HTTP_401_UNAUTHORIZED, detail="Invalid access key.")

    request.command = request.command.upper()
    if request.command not in ["ON", "OFF", "RELOAD"]:
        raise HTTPException(status_code=HTTP_400_BAD_REQUEST, detail="request.command must be ON, OFF, or RELOAD")

    if request.command == "ON":
        if not scheduler.running:
            scheduler.start()
            scheduler_active["running"] = True
            await load_jobs_from_db(scheduler)

            log_action("ON", "Scheduler started", "Jobs loaded from DB")
            return {"message": "[ON] Scheduler started and jobs loaded from DB"}
        
        log_action("ON", "Scheduler already running", "No action")
        return {"message": "[ON] Scheduler is already running"}

    if request.command == "OFF":
        scheduler.remove_all_jobs()
        scheduler.shutdown()
        scheduler_active["running"] = False

        log_action("OFF", "Scheduler stopped", "All jobs removed")
        return {"message": "[OFF] Scheduler stopped and all jobs removed"}

    if request.command == "RELOAD":
        if not scheduler.running:
            scheduler.start()
            scheduler_active["running"] = True
            log_action("RELOAD", "Scheduler started", "Auto-started before reload")

        scheduler.remove_all_jobs()
        await load_jobs_from_db(scheduler)
        
        log_action("RELOAD", "Jobs reloaded", "Loaded & rescheduled")
        return {"message": "[RELOAD] Jobs reloaded from DB and rescheduled"}
