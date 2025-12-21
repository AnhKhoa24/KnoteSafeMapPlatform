import asyncio
import random
from typing import List
import httpx
from app.clients.map_client import MapClient
from app.config import GETDEMOUSER

class StatusSpammerService:
    def __init__(self):
        self.running = False
        self.client = MapClient()
        self.tasks: List[asyncio.Task] = []
        self.source_api = GETDEMOUSER
        self.auto_stop_task: asyncio.Task | None = None
        self.users_cache: list[dict] = []



    async def _auto_stop(self, duration: int):
      try:
         await asyncio.sleep(duration)
         if self.running:
               print(f"⏱ Auto stopping after {duration}s")
               await self.stop()
      except asyncio.CancelledError:
         pass

    # ======================
    # Fetch users from API
    # ======================
    async def fetch_users(self) -> list[dict]:
        async with httpx.AsyncClient(timeout=10) as client:
            resp = await client.get(self.source_api)
            resp.raise_for_status()
            return resp.json()

    # ======================
    # Spam logic per user
    # ======================
    async def _spam_user(self, user: dict):
        on_status = random.choice([True, False])

        while self.running:
            on_status = not on_status

            payload = {
                "userId": user["userId"],
                "latitude": float(user["latitude"]),
                "longitude": float(user["longitude"]),
                "typeUser": user["typeUser"],
                "onStatus": on_status
            }

            try:
                await self.client.update_status(payload)
            except Exception as e:
                print(f"❌ {user['userId']} error: {e}")

            await asyncio.sleep(random.uniform(0.5, 3.0))

    # ======================
    # Start spam
    # ======================
    async def start(self, duration: int | None = None):
      if self.running:
         return "Already running"

      users = await self.fetch_users()
      if not users:
         return "No users found from API"
      
      self.users_cache = users
      self.running = True

      self.tasks = [
         asyncio.create_task(self._spam_user(user))
         for user in users
      ]

      # nếu có duration thì bật auto-stop
      if duration and duration > 0:
         self.auto_stop_task = asyncio.create_task(
               self._auto_stop(duration)
         )

      return {
         "message": "Started spam",
         "users": len(self.tasks),
         "autoStop": duration
      }


    # ======================
    # Stop spam
    # ======================
    async def stop(self):
      if not self.running:
         return "Not running"

      self.running = False

      if self.users_cache:
         await self._force_off_all_users(self.users_cache)

      for task in self.tasks:
         task.cancel()

      self.tasks.clear()

      if self.auto_stop_task:
         self.auto_stop_task.cancel()
         self.auto_stop_task = None

      return "Stopped spam"

    async def _force_off_all_users(self, users: list[dict]):
      tasks = []

      for user in users:
         payload = {
               "userId": user["userId"],
               "latitude": float(user["latitude"]),
               "longitude": float(user["longitude"]),
               "typeUser": user["typeUser"],
               "onStatus": False
         }
         tasks.append(self.client.update_status(payload))

      # chạy song song cho nhanh
      await asyncio.gather(*tasks, return_exceptions=True)

