from fastapi import FastAPI, Query
from app.models.seed_models import SeedUserRequest, SpamReq
from app.services.user_seeder import UserSeederService
from app.services.status_spammer import StatusSpammerService


app = FastAPI(title="Seeder API (Internal Demo)")
seeder_service = UserSeederService()
spammer = StatusSpammerService()

@app.get("/health", tags=["health"])
async def health_check():
    return {
        "status": "ok",
        "service": "rescue-map-api"
    }

@app.post("/seed/users")
async def seed_users(req: SeedUserRequest):
    return await seeder_service.seed_users(req)


@app.on_event("shutdown")
async def shutdown():
    await seeder_service.close()

@app.post("/spam/status/start")
async def start_spam(req: SpamReq):
    return await spammer.start(req.duration)


@app.post("/spam/status/stop")
async def stop_spam():
    return await spammer.stop()
