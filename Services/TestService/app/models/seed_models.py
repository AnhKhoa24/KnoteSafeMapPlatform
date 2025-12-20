from pydantic import BaseModel, Field

class JoinMap(BaseModel):
    base_lat: float = 10.77113
    base_lng: float = 106.64462
    radius_km: float = 10

class SeedUserRequest(BaseModel):
    count: int = Field(100, ge=1, le=10000)
    prefix: str = "rescuer"
    password: str = "123456"
    join: JoinMap


class SeedResult(BaseModel):
    index: int
    status: int


class SeedResult(BaseModel):
    index: int
    status: int
    user_id: str | None = None

class SpamReq(BaseModel):
    duration: int | None = None