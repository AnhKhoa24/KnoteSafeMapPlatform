from fastapi import FastAPI
from Core.app_config import lifespan
from Routers import scheduler, Joblist, HandSend
from fastapi.middleware.cors import CORSMiddleware

app = FastAPI(lifespan=lifespan)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

app.include_router(scheduler.router)
app.include_router(Joblist.router)
app.include_router(HandSend.router)

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("main:app", host="0.0.0.0", port=5090, reload=True)
