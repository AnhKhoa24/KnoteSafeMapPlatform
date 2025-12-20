import asyncio
from app.clients.map_client import MapClient
from app.services.geo_utils import random_point_nearby
from app.config import CONCURRENCY


class MapJoinerService:
    def __init__(self):
        self.client = MapClient()
        self.semaphore = asyncio.Semaphore(CONCURRENCY)

    async def join_user(self, user_id: str, base_lat: float, base_lng: float, radius_km: float):
        lat, lng = random_point_nearby(
            base_lat,
            base_lng,
            radius_km
        )

        payload = {
            "userId": user_id,
            "latitude": lat,
            "longitude": lng
        }

        async with self.semaphore:
            response = await self.client.join_on_map(payload)

        return {
            "userId": user_id,
            "status": response.status_code
        }

    async def join_many(self,user_ids: list[str],base_lat: float,base_lng: float,radius_km: float):
      tasks = [
         self.join_user(uid, base_lat, base_lng, radius_km)
         for uid in user_ids
      ]
      return await asyncio.gather(*tasks)


    async def close(self):
        await self.client.close()
