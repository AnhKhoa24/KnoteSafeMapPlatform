import asyncio
from app.clients.auth_client import AuthClient
from app.config import CONCURRENCY
from app.models.seed_models import SeedUserRequest, SeedResult
from app.services.map_joiner import MapJoinerService


class UserSeederService:
    def __init__(self):
        self.auth_client = AuthClient()
        self.map_joiner = MapJoinerService()
        self.semaphore = asyncio.Semaphore(CONCURRENCY)

    async def _create_single_user(self, index: int, req: SeedUserRequest) -> SeedResult:
        payload = {
            "firstName": f"{req.prefix} {index}",
            "lastName": "khoatech.com",
            "email": f"{req.prefix}{index}@khoatech.com",
            "userName": f"{req.prefix}{index}",
            "password": req.password
        }

        async with self.semaphore:
            status, user_id = await self.auth_client.register_user(payload)

        return SeedResult(
            index=index,
            status=status,
            user_id=user_id
        )

    async def seed_users(self, req: SeedUserRequest):
        # 1️⃣ tạo user
        tasks = [
            self._create_single_user(i, req)
            for i in range(1, req.count + 1)
        ]

        results = await asyncio.gather(*tasks)

        # 2️⃣ lọc user tạo thành công
        success_users = [
            r.user_id for r in results
            if r.status == 200 and r.user_id
        ]

        # 3️⃣ join map cho user hợp lệ
        join_results = []
        if success_users:
            join_results = await self.map_joiner.join_many(success_users, req.join.base_lat, req.join.base_lng, req.join.radius_km)

        return {
            "requested": req.count,
            "created": len(success_users),
            "joined_map": len(join_results),
            "results": results,
            "map_results": join_results
        }

    async def close(self):
        await self.auth_client.close()
        await self.map_joiner.close()
