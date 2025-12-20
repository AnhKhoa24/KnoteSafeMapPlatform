import httpx
from app.config import AUTH_REGISTER_URL, REQUEST_TIMEOUT


class AuthClient:
    def __init__(self):
        self.client = httpx.AsyncClient(timeout=REQUEST_TIMEOUT)

    async def register_user(self, payload: dict) -> tuple[int, str | None]:
        response = await self.client.post(
            AUTH_REGISTER_URL,
            json=payload
        )

        user_id = None
        if response.status_code == 200:
            data = response.json()
            user_id = data.get("id")

        return response.status_code, user_id

    async def close(self):
        await self.client.aclose()
