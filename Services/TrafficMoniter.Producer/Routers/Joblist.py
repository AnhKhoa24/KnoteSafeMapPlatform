from fastapi import APIRouter
from Utils.GetSchedule import GetSchedule

router = APIRouter()

@router.get("/list-jobs")
async def list_jobs():
    return await GetSchedule()
