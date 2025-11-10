from fastapi import APIRouter
from Models.SchedulerControlRequest import SchedulerControlRequest
from Services.scheduler_control import handle_scheduler_command

router = APIRouter()

@router.post("/scheduler-control")
async def scheduler_control_handler(request: SchedulerControlRequest):
    return await handle_scheduler_command(request)
