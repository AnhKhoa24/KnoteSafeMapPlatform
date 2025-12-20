import httpx
from app.config import JOINMAP, REQUEST_TIMEOUT, UPDATESTATUS

class MapClient:
    def __init__(self):
        self.client = httpx.AsyncClient(timeout=REQUEST_TIMEOUT)

    async def join_on_map(self, payload: dict):
        return await self.client.post(
            JOINMAP,
            json=payload
        )

    async def close(self):
        await self.client.aclose()

    async def update_status(self, payload: dict):
      return await self.client.post(
            UPDATESTATUS,
            json=payload
      )

    async def close(self):
      await self.client.aclose()