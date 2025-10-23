from fastapi import FastAPI, HTTPException, Query
from fastapi.responses import FileResponse
import os
import uvicorn
from dotenv import load_dotenv

load_dotenv()

app = FastAPI()

IMAGE_ROOT = os.getenv("Data_SRC")

@app.get("/getanh/")
def get_image(id: str = Query(..., description="Tên file ảnh .jpg")):
    image_path = os.path.join(IMAGE_ROOT, id)
    if not os.path.exists(image_path):
        raise HTTPException(status_code=404, detail=f"Không tìm thấy ảnh '{id}'")
    return FileResponse(image_path, media_type="image/jpeg")
if __name__ == "__main__":
    uvicorn.run("main:app", host="127.0.0.1", port=9080, reload=True)
