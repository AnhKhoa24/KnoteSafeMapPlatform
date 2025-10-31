import os
import httpx
from dotenv import load_dotenv

load_dotenv()
OPENWEATHERMAP_API_KEY = os.getenv("OPENWEATHERMAP_API_KEY")

async def get_weather_by_coords(lat: float, lon: float):
    url = f"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={OPENWEATHERMAP_API_KEY}&units=metric&lang=vi"
    async with httpx.AsyncClient() as client:
        res = await client.get(url)
        if res.status_code == 200:
            return res.json()
    return None
