from fastapi import FastAPI, HTTPException, status, Query
from fastapi.responses import JSONResponse
from Services.Weather import get_weather_by_coords
from Services.GroqLLM import generate_weather_summary
from fastapi.middleware.cors import CORSMiddleware
from Models.Location import Location
from Services.Mongo import *
from Services.GoogleEarth import get_best_s2_image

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

@app.post("/get-district")
async def get_district(location: Location):
    point = await create_point(location.lat, location.lon)
    result = await find_district(point)

    if result:
        return {
            **result,
            "message": "Điểm thuộc quận"
        }

    return JSONResponse(
        status_code=404,
        content={"message": "Điểm không nằm trong ranh giới quận nào"}
    )

@app.get("/sentinel2")
def sentinel2_endpoint(lat: float = Query(...), lon: float = Query(...)):
    try:
        result = get_best_s2_image(lat, lon)
        return JSONResponse(content=result)
    except Exception as e:
        return JSONResponse(content={"status": "error", "message": str(e)}, status_code=500)

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("main:app", host="0.0.0.0", port=8080, reload=True)