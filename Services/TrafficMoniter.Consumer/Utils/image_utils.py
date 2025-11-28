import httpx
from Utils.MongoClient import get_collection

async def GetImgURL():
    schedules = get_collection("AdminParameters")
    doc = await schedules.find_one({"code": "getImg_consumer"})
    if not doc:
        return None
    active_env = next((e for e in doc["env"] if e.get("active")), None)
    return active_env["value"] if active_env else None


async def download_image_byId(imgId: str, url_origin: str):
    url = f"{url_origin}{imgId}"
    try:
        async with httpx.AsyncClient(timeout=10) as client:
            resp = await client.get(url)
            resp.raise_for_status()
            return resp.content
    except Exception as e:
        print(f"Lỗi tải ảnh: {url} - {e}")
        return None

# download_image_to_memory("http://localhost:3000/map-api/Proxy/camera?id=662b7ce71afb9c00172dc676")
