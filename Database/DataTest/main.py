from fastapi import FastAPI, HTTPException, Query
from fastapi.responses import FileResponse
import os
import uvicorn
from dotenv import load_dotenv

load_dotenv()

app = FastAPI()

IMAGE_ROOT = os.getenv("Data_SRC")

@app.get("/getanh/")
def get_image(id: str = Query(..., description="ID ảnh, không cần đuôi .jpg")):
    filename = f"{id}.jpg"
    image_path = os.path.join(IMAGE_ROOT, filename)

    if not os.path.exists(image_path):
        fallback_path = os.path.join(IMAGE_ROOT, "no_image.jpg")
        if not os.path.exists(fallback_path):
            raise HTTPException(status_code=404)
        return FileResponse(fallback_path, media_type="image/jpeg")

    return FileResponse(image_path, media_type="image/jpeg")


if __name__ == "__main__":
    uvicorn.run("main:app", host="127.0.0.1", port=9080, reload=True)
