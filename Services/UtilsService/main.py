from fastapi import FastAPI, HTTPException, status
from Services.Weather import get_weather_by_coords
from Services.GroqLLM import generate_weather_summary
from fastapi.middleware.cors import CORSMiddleware
from Models.Location import Location

app = FastAPI()
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

@app.post("/weather")
async def read_weather(location: Location):
    result = await get_weather_by_coords(location.lat, location.lon)
    if result is None:
        raise HTTPException(status_code=status.HTTP_404_NOT_FOUND, detail="Không lấy được dữ liệu thời tiết.")
    return result

@app.post("/weather-summary")
async def weather_summary(location: Location):
    data = await get_weather_by_coords(location.lat, location.lon)
    if not data:
        return {"error": "Không lấy được dữ liệu thời tiết."}

    summary = generate_weather_summary(data)
    return {
        "location": data.get("name", "Không rõ"),
        "summary": summary,
        "raw": data
    }

# if __name__ == "__main__":
#     import uvicorn
#     uvicorn.run("main:app", host="0.0.0.0", port=8080, reload=True)